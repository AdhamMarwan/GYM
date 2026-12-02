using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>
    /// Base class for the four main pages (Dashboard, Members, Plans, Payments).
    /// It provides the fixed sidebar and the content area so every page has the same layout.
    /// </summary>
    public abstract class ShellForm : Form
    {
        private static readonly Font BrandFont = new Font("Segoe UI", 14F, FontStyle.Bold);

        private readonly AppPage _page;
        private readonly Panel _sidebar = new Panel();

        /// <summary>The area to the right of the sidebar. Derived pages add their layout here.</summary>
        protected readonly Panel Content = new Panel();

        protected ShellForm(AppPage page, string title)
        {
            _page = page;

            Text = "IronPulse Gym  |  " + title;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Background;
            ForeColor = Theme.TextPrimary;
            ClientSize = new Size(1200, 680);
            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;

            BuildSidebar();

            Content.Dock = DockStyle.Fill;
            Content.Padding = new Padding(28, 24, 28, 24);
            Content.BackColor = Theme.Background;

            // The control added last is docked first, so the sidebar claims its strip
            // before the Fill-docked content area takes the remaining space.
            Controls.Add(Content);
            Controls.Add(_sidebar);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // On small / highly scaled screens make sure the window fits on the desktop.
            if (WindowState != FormWindowState.Normal) return;
            Rectangle area = Screen.FromControl(this).WorkingArea;
            if (Width > area.Width) Width = area.Width;
            if (Height > area.Height) Height = area.Height;
            if (Bottom > area.Bottom || Right > area.Right || Left < area.Left || Top < area.Top)
                Location = new Point(Math.Max(area.Left, Math.Min(Left, area.Right - Width)),
                                     Math.Max(area.Top, Math.Min(Top, area.Bottom - Height)));
        }

        // ------------------------------------------------------------------ sidebar
        private void BuildSidebar()
        {
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 250;
            _sidebar.BackColor = Theme.Sidebar;
            _sidebar.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, _sidebar.Width - 1, 0, _sidebar.Width - 1, _sidebar.Height);
            };

            LogoBadge logo = new LogoBadge();
            logo.Location = new Point(24, 28);
            logo.Size = new Size(46, 46);

            Label brand = Ui.CreateLabel("IRONPULSE", BrandFont, Theme.TextPrimary);
            brand.Location = new Point(82, 28);
            Label tagline = Ui.CreateLabel("GYM MANAGER", Theme.SmallBold, Theme.Muted);
            tagline.Location = new Point(84, 54);

            _sidebar.Controls.Add(logo);
            _sidebar.Controls.Add(brand);
            _sidebar.Controls.Add(tagline);

            AddNav("Dashboard", "\u25A6", AppPage.Dashboard, 120);
            AddNav("Members", "\u263B", AppPage.Members, 176);
            AddNav("Membership Plans", "\u2605", AppPage.Plans, 232);
            AddNav("Payments", "$", AppPage.Payments, 288);

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 132;
            bottom.BackColor = Theme.Sidebar;

            Label signedIn = Ui.CreateLabel("Signed in as", Theme.Small, Theme.Muted);
            signedIn.Location = new Point(26, 6);
            Label user = Ui.CreateLabel(AuthService.CurrentUser, Theme.BodyBold, Theme.TextPrimary);
            user.Location = new Point(26, 26);

            NavButton logout = new NavButton();
            logout.Text = "Logout";
            logout.Glyph = "\u21A9";
            logout.Location = new Point(16, 64);
            logout.Click += (s, e) =>
            {
                if (Ui.Confirm(this, "Are you sure you want to log out?", "Logout"))
                    Navigator.Go(AppPage.Login);
            };

            bottom.Controls.Add(signedIn);
            bottom.Controls.Add(user);
            bottom.Controls.Add(logout);
            _sidebar.Controls.Add(bottom);
        }

        private void AddNav(string text, string glyph, AppPage target, int y)
        {
            NavButton button = new NavButton();
            button.Text = text;
            button.Glyph = glyph;
            button.Active = (target == _page);
            button.Location = new Point(16, y);
            button.Click += (s, e) =>
            {
                if (target != _page) Navigator.Go(target);
            };
            _sidebar.Controls.Add(button);
        }

        // ------------------------------------------------------------------ layout helpers
        protected TableLayoutPanel CreateLayout(params RowStyle[] rows)
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.BackColor = Theme.Background;
            table.Margin = Padding.Empty;
            table.ColumnCount = 1;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            table.RowCount = rows.Length;
            foreach (RowStyle row in rows) table.RowStyles.Add(row);
            return table;
        }

        protected Panel CreateHeader(string title, string subtitle, out FlowLayoutPanel actions)
        {
            Label subtitleLabel;
            return CreateHeader(title, subtitle, out actions, out subtitleLabel);
        }

        protected Panel CreateHeader(string title, string subtitle, out FlowLayoutPanel actions, out Label subtitleLabel)
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Theme.Background;
            header.Margin = Padding.Empty;

            Label titleLabel = Ui.CreateLabel(title, Theme.Title, Theme.TextPrimary);
            titleLabel.Location = new Point(0, 0);

            subtitleLabel = Ui.CreateLabel(subtitle, Theme.Body, Theme.Muted);
            subtitleLabel.Location = new Point(3, 46);

            actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Right;
            actions.AutoSize = true;
            actions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            actions.WrapContents = false;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.BackColor = Theme.Background;
            actions.Padding = new Padding(0, 6, 0, 0);

            header.Controls.Add(actions);
            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            return header;
        }

        /// <summary>A rounded card that holds a grid (with a little padding around it).</summary>
        protected RoundedPanel CreateGridCard(DataGridView grid)
        {
            RoundedPanel card = new RoundedPanel();
            card.Dock = DockStyle.Fill;
            card.Margin = Padding.Empty;
            card.Padding = new Padding(10);
            card.Controls.Add(grid);
            return card;
        }

        protected RoundButton CreateButton(string text, ButtonKind kind, int width)
        {
            RoundButton button = new RoundButton();
            button.Text = text;
            button.Kind = kind;
            button.Size = new Size(width, 46);
            button.Margin = new Padding(10, 0, 0, 0);
            return button;
        }
    }
}
