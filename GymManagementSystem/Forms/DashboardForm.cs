using System;
using System.Globalization;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    public class DashboardForm : ShellForm
    {
        private readonly StatCard _cardTotal;
        private readonly StatCard _cardActive;
        private readonly StatCard _cardExpired;
        private readonly StatCard _cardRevenue;
        private readonly DataGridView _grid = new DataGridView();

        public DashboardForm() : base(AppPage.Dashboard, "Dashboard")
        {
            FlowLayoutPanel actions;
            string today = DateTime.Now.ToString("dddd, dd MMMM yyyy", CultureInfo.InvariantCulture);
            Panel header = CreateHeader("Welcome back, " + AuthService.CurrentUser,
                today + "   \u2022   Here is what is happening at your gym today.", out actions);

            _cardTotal = new StatCard("Total Members", "\u263B", Theme.Info, false);
            _cardActive = new StatCard("Active Members", "\u2714", Theme.Success, false);
            _cardExpired = new StatCard("Expired Memberships", "\u26A0", Theme.Primary, false);
            _cardRevenue = new StatCard("Total Revenue", "$", Theme.Warning, false);

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Absolute, 160),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(BuildStatRow(), 0, 1);
            root.Controls.Add(BuildBottomRow(), 0, 2);
            Content.Controls.Add(root);

            // Statistics refresh automatically whenever the data changes.
            DataStore.Instance.Changed += OnDataChanged;
            FormClosed += (s, e) => DataStore.Instance.Changed -= OnDataChanged;
            Shown += (s, e) => _grid.ClearSelection();

            RefreshData();
        }

        private Control BuildStatRow()
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.Margin = Padding.Empty;
            row.BackColor = Theme.Background;
            row.RowCount = 1;
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            row.ColumnCount = 4;
            for (int i = 0; i < 4; i++) row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            StatCard[] cards = { _cardTotal, _cardActive, _cardExpired, _cardRevenue };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Dock = DockStyle.Fill;
                cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 16, 18);
                row.Controls.Add(cards[i], i, 0);
            }
            return row;
        }

        private Control BuildBottomRow()
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.Margin = Padding.Empty;
            row.BackColor = Theme.Background;
            row.RowCount = 1;
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            row.ColumnCount = 2;
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));

            // ---- recent members
            Ui.StyleGrid(_grid);
            Ui.AddColumn(_grid, "ID", 10);
            Ui.AddColumn(_grid, "Full Name", 30);
            Ui.AddColumn(_grid, "Membership", 20);
            Ui.AddColumn(_grid, "Join Date", 22);
            Ui.AddColumn(_grid, "Status", 18);
            Ui.ColorStatusColumn(_grid, 4);

            RoundedPanel recentCard = new RoundedPanel();
            recentCard.Dock = DockStyle.Fill;
            recentCard.Margin = new Padding(0, 0, 16, 0);
            recentCard.Padding = new Padding(20, 16, 20, 14);
            Label recentTitle = Ui.CreateLabel("Recent Members", Theme.Heading, Theme.TextPrimary);
            recentTitle.AutoSize = false;
            recentTitle.Dock = DockStyle.Top;
            recentTitle.Height = 40;
            recentCard.Controls.Add(_grid);
            recentCard.Controls.Add(recentTitle);

            // ---- quick actions
            RoundedPanel quickCard = new RoundedPanel();
            quickCard.Dock = DockStyle.Fill;
            quickCard.Margin = Padding.Empty;
            quickCard.Padding = new Padding(20, 16, 20, 8);
            Label quickTitle = Ui.CreateLabel("Quick Actions", Theme.Heading, Theme.TextPrimary);
            quickTitle.AutoSize = false;
            quickTitle.Dock = DockStyle.Top;
            quickTitle.Height = 40;

            TableLayoutPanel buttons = new TableLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Card;
            buttons.ColumnCount = 1;
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            buttons.RowCount = 5;
            for (int i = 0; i < 5; i++) buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            AddQuick(buttons, 0, "+  Add New Member", ButtonKind.Primary, (s, e) => MemberDialog.ShowAdd(this));
            AddQuick(buttons, 1, "Record Payment", ButtonKind.Secondary, (s, e) => PaymentDialog.ShowAdd(this));
            AddQuick(buttons, 2, "Manage Members", ButtonKind.Secondary, (s, e) => Navigator.Go(AppPage.Members));
            AddQuick(buttons, 3, "Membership Plans", ButtonKind.Secondary, (s, e) => Navigator.Go(AppPage.Plans));
            AddQuick(buttons, 4, "Payments", ButtonKind.Secondary, (s, e) => Navigator.Go(AppPage.Payments));

            quickCard.Controls.Add(buttons);
            quickCard.Controls.Add(quickTitle);

            row.Controls.Add(recentCard, 0, 0);
            row.Controls.Add(quickCard, 1, 0);
            return row;
        }

        private static void AddQuick(TableLayoutPanel table, int row, string text, ButtonKind kind, EventHandler onClick)
        {
            RoundButton button = new RoundButton();
            button.Text = text;
            button.Kind = kind;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 0, 0, 10);
            button.Click += onClick;
            table.Controls.Add(button, 0, row);
        }

        private void OnDataChanged(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void RefreshData()
        {
            DataStore data = DataStore.Instance;

            _cardTotal.Value = data.TotalMembers.ToString(CultureInfo.InvariantCulture);
            _cardTotal.SubText = "Registered members";

            _cardActive.Value = data.ActiveMembers.ToString(CultureInfo.InvariantCulture);
            int percent = data.TotalMembers == 0 ? 0 : (int)Math.Round(100.0 * data.ActiveMembers / data.TotalMembers);
            _cardActive.SubText = percent + "% of all members";

            _cardExpired.Value = data.ExpiredMembers.ToString(CultureInfo.InvariantCulture);
            _cardExpired.SubText = "Need a renewal";

            _cardRevenue.Value = Ui.Money(data.TotalRevenue);
            _cardRevenue.SubText = "From paid payments";

            _grid.Rows.Clear();
            foreach (Member m in data.RecentMembers(6))
            {
                int index = _grid.Rows.Add(m.Id.ToString(CultureInfo.InvariantCulture), m.FullName,
                    m.MembershipType, Ui.Date(m.JoinDate), m.Status);
                _grid.Rows[index].Tag = m.Id;
            }
            _grid.ClearSelection();
        }
    }
}
