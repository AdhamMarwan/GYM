using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    public class PaymentsForm : ShellForm
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _search;
        private readonly Label _subtitle;
        private readonly StatCard _cardCollected;
        private readonly StatCard _cardPending;
        private readonly StatCard _cardCount;

        public PaymentsForm() : base(AppPage.Payments, "Payments")
        {
            FlowLayoutPanel actions;
            Panel header = CreateHeader("Payments Management", "", out actions, out _subtitle);

            RoundButton add = CreateButton("+  Add Payment", ButtonKind.Primary, 160);
            RoundButton delete = CreateButton("Delete", ButtonKind.Danger, 100);
            add.Click += (s, e) => { if (PaymentDialog.ShowAdd(this)) LoadGrid(); };
            delete.Click += (s, e) => DeleteSelected();
            actions.Controls.Add(add);
            actions.Controls.Add(delete);

            // ---- summary cards
            _cardCollected = new StatCard("Total Collected Revenue", "$", Theme.Success, true);
            _cardPending = new StatCard("Pending Payments", "\u25F7", Theme.Warning, true);
            _cardCount = new StatCard("Total Transactions", "\u2630", Theme.Info, true);

            TableLayoutPanel summary = new TableLayoutPanel();
            summary.Dock = DockStyle.Fill;
            summary.Margin = Padding.Empty;
            summary.BackColor = Theme.Background;
            summary.RowCount = 1;
            summary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            summary.ColumnCount = 3;
            for (int i = 0; i < 3; i++) summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            StatCard[] cards = { _cardCollected, _cardPending, _cardCount };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Dock = DockStyle.Fill;
                cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 16, 14);
                summary.Controls.Add(cards[i], i, 0);
            }

            // ---- search toolbar
            FlowLayoutPanel toolbar = new FlowLayoutPanel();
            toolbar.Dock = DockStyle.Fill;
            toolbar.Margin = Padding.Empty;
            toolbar.BackColor = Theme.Background;
            toolbar.WrapContents = false;
            toolbar.Padding = new Padding(0, 6, 0, 0);

            RoundedPanel searchBox = Ui.CreateInput(out _search, "Search by ID, member, method or status...", 340);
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
            Ui.AddColumn(_grid, "Payment ID", 12);
            Ui.AddColumn(_grid, "Member Name", 24);
            Ui.AddColumn(_grid, "Amount", 14);
            Ui.AddColumn(_grid, "Payment Date", 16);
            Ui.AddColumn(_grid, "Method", 16);
            Ui.AddColumn(_grid, "Status", 12);
            Ui.ColorStatusColumn(_grid, 5);

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Absolute, 122),
                new RowStyle(SizeType.Absolute, 64),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(summary, 0, 1);
            root.Controls.Add(toolbar, 0, 2);
            root.Controls.Add(CreateGridCard(_grid), 0, 3);
            Content.Controls.Add(root);

            Shown += (s, e) => _grid.ClearSelection();
            LoadGrid();
        }

        private static string PaymentCode(Payment p)
        {
            return "PAY-" + p.Id.ToString(CultureInfo.InvariantCulture);
        }

        private void LoadGrid()
        {
            DataStore data = DataStore.Instance;
            string query = _search.Text.Trim();

            var list = data.Payments
                .Where(p => query.Length == 0 || (PaymentCode(p) + " " + p.MemberName + " " + p.Method + " " + p.Status + " " +
                                                  p.Amount.ToString("0.##", CultureInfo.InvariantCulture) + " " + Ui.Date(p.PaymentDate))
                                                 .IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderByDescending(p => p.PaymentDate)
                .ThenByDescending(p => p.Id)
                .ToList();

            _grid.Rows.Clear();
            foreach (Payment p in list)
            {
                int index = _grid.Rows.Add(PaymentCode(p), p.MemberName, Ui.Money(p.Amount),
                    Ui.Date(p.PaymentDate), p.Method, p.Status);
                _grid.Rows[index].Tag = p.Id;
            }
            _grid.ClearSelection();

            _cardCollected.Value = Ui.Money(data.TotalRevenue);
            _cardPending.Value = Ui.Money(data.PendingAmount);
            _cardCount.Value = data.Payments.Count.ToString(CultureInfo.InvariantCulture);

            _subtitle.Text = query.Length == 0
                ? data.Payments.Count + " payment records"
                : "Showing " + list.Count + " of " + data.Payments.Count + " payment records";
        }

        private void DeleteSelected()
        {
            int id = Ui.SelectedTag(_grid);
            Payment payment = DataStore.Instance.Payments.FirstOrDefault(p => p.Id == id);
            if (payment == null)
            {
                Ui.Warn(this, "Please select a payment from the table to delete.", "No Payment Selected");
                return;
            }

            bool yes = Ui.Confirm(this,
                "Are you sure you want to delete payment " + PaymentCode(payment) + " (" + Ui.Money(payment.Amount) +
                " from " + payment.MemberName + ")?\n\nThis cannot be undone.",
                "Delete Payment");
            if (!yes) return;

            DataStore.Instance.DeletePayment(payment.Id);
            LoadGrid();
            Ui.Info(this, "Payment deleted successfully.", "Payment Deleted");
        }
    }
}
