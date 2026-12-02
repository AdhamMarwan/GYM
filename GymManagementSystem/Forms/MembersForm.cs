using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    public class MembersForm : ShellForm
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _search;
        private readonly Label _subtitle;

        public MembersForm() : base(AppPage.Members, "Members")
        {
            FlowLayoutPanel actions;
            Panel header = CreateHeader("Members Management", "", out actions, out _subtitle);

            RoundButton add = CreateButton("+  Add Member", ButtonKind.Primary, 150);
            RoundButton edit = CreateButton("Edit", ButtonKind.Secondary, 90);
            RoundButton delete = CreateButton("Delete", ButtonKind.Danger, 100);
            add.Click += (s, e) => { if (MemberDialog.ShowAdd(this)) LoadGrid(); };
            edit.Click += (s, e) => EditSelected();
            delete.Click += (s, e) => DeleteSelected();
            actions.Controls.Add(add);
            actions.Controls.Add(edit);
            actions.Controls.Add(delete);

            // ---- search toolbar
            FlowLayoutPanel toolbar = new FlowLayoutPanel();
            toolbar.Dock = DockStyle.Fill;
            toolbar.Margin = Padding.Empty;
            toolbar.BackColor = Theme.Background;
            toolbar.WrapContents = false;
            toolbar.Padding = new Padding(0, 6, 0, 0);

            RoundedPanel searchBox = Ui.CreateInput(out _search, "Search by name or ID...", 300);
            searchBox.Margin = new Padding(0, 0, 10, 0);
            RoundButton searchButton = CreateButton("Search", ButtonKind.Secondary, 96);
            RoundButton resetButton = CreateButton("Reset", ButtonKind.Secondary, 86);
            searchButton.Margin = new Padding(0, 0, 8, 0);
            resetButton.Margin = new Padding(0);
            toolbar.Controls.Add(searchBox);
            toolbar.Controls.Add(searchButton);
            toolbar.Controls.Add(resetButton);

            _search.TextChanged += (s, e) => LoadGrid();
            _search.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { LoadGrid(); e.SuppressKeyPress = true; }
            };
            searchButton.Click += (s, e) => { LoadGrid(); _search.Focus(); };
            resetButton.Click += (s, e) => { _search.Clear(); _search.Focus(); };

            // ---- grid
            Ui.StyleGrid(_grid);
            Ui.AddColumn(_grid, "ID", 7);
            Ui.AddColumn(_grid, "Full Name", 18);
            Ui.AddColumn(_grid, "Phone Number", 16);
            Ui.AddColumn(_grid, "Age", 6);
            Ui.AddColumn(_grid, "Gender", 8);
            Ui.AddColumn(_grid, "Membership", 12);
            Ui.AddColumn(_grid, "Join Date", 12);
            Ui.AddColumn(_grid, "Expiry Date", 12);
            Ui.AddColumn(_grid, "Status", 10);
            Ui.ColorStatusColumn(_grid, 8);
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Absolute, 64),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(toolbar, 0, 1);
            root.Controls.Add(CreateGridCard(_grid), 0, 2);
            Content.Controls.Add(root);

            Shown += (s, e) => _grid.ClearSelection();
            LoadGrid();
        }

        private void LoadGrid()
        {
            DataStore data = DataStore.Instance;
            string query = _search.Text.Trim();

            var list = data.Members
                .Where(m => query.Length == 0
                            || m.FullName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                            || m.Id.ToString(CultureInfo.InvariantCulture).Contains(query))
                .OrderBy(m => m.Id)
                .ToList();

            _grid.Rows.Clear();
            foreach (Member m in list)
            {
                int index = _grid.Rows.Add(
                    m.Id.ToString(CultureInfo.InvariantCulture), m.FullName, m.Phone,
                    m.Age.ToString(CultureInfo.InvariantCulture), m.Gender, m.MembershipType,
                    Ui.Date(m.JoinDate), Ui.Date(m.ExpiryDate), m.Status);
                _grid.Rows[index].Tag = m.Id;
            }
            _grid.ClearSelection();

            _subtitle.Text = query.Length == 0
                ? data.Members.Count + " members registered"
                : "Showing " + list.Count + " of " + data.Members.Count + " members";
        }

        private Member SelectedMember(string actionText)
        {
            int id = Ui.SelectedTag(_grid);
            Member member = id < 0 ? null : DataStore.Instance.GetMember(id);
            if (member == null)
                Ui.Warn(this, "Please select a member from the table to " + actionText + ".", "No Member Selected");
            return member;
        }

        private void EditSelected()
        {
            Member member = SelectedMember("edit");
            if (member == null) return;

            using (MemberDialog dialog = new MemberDialog(member.Clone()))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                DataStore.Instance.UpdateMember(dialog.Result);
                LoadGrid();
                Ui.Info(this, "Member \"" + dialog.Result.FullName + "\" was updated successfully.", "Member Updated");
            }
        }

        private void DeleteSelected()
        {
            Member member = SelectedMember("delete");
            if (member == null) return;

            bool yes = Ui.Confirm(this,
                "Are you sure you want to delete \"" + member.FullName + "\" (ID " + member.Id + ")?\n\n" +
                "This cannot be undone. Existing payment records are kept.",
                "Delete Member");
            if (!yes) return;

            DataStore.Instance.DeleteMember(member.Id);
            LoadGrid();
            Ui.Info(this, "Member deleted successfully.", "Member Deleted");
        }
    }
}
