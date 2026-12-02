using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox _txtUser;
        private readonly TextBox _txtPass;
        private readonly Label _lblToggle;
        private readonly Panel _right = new Panel();
        private readonly Panel _box = new Panel();

        public LoginForm()
        {
            Text = "IronPulse Fitness  |  Login";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Background;
            ForeColor = Theme.TextPrimary;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1000, 620);

            // ---------------------------------------------------------- brand panel (left)
            GradientPanel left = new GradientPanel();
            left.Dock = DockStyle.Left;
            left.Width = 430;

            LogoBadge logo = new LogoBadge();
            logo.Inverted = true;
            logo.Size = new Size(72, 72);
            logo.Location = new Point(48, 64);

            Label name = Ui.CreateLabel("IRONPULSE", new Font("Segoe UI", 30F, FontStyle.Bold), Color.White);
            name.Location = new Point(42, 150);
            Label club = Ui.CreateLabel("FITNESS CLUB", new Font("Segoe UI", 12F, FontStyle.Bold), ColorTranslator.FromHtml("#FFD3D6"));
            club.Location = new Point(48, 208);

            Label blurb = Ui.CreateLabel("Manage members, memberships and payments from one powerful dashboard.",
                new Font("Segoe UI", 12F), ColorTranslator.FromHtml("#FFE6E8"));
            blurb.AutoSize = false;
            blurb.Size = new Size(320, 70);
            blurb.Location = new Point(48, 262);

            left.Controls.Add(logo);
            left.Controls.Add(name);
            left.Controls.Add(club);
            left.Controls.Add(blurb);

            string[] features = { "Member management", "Flexible membership plans", "Payments & revenue tracking" };
            for (int i = 0; i < features.Length; i++)
            {
                Label bullet = Ui.CreateLabel("\u2022   " + features[i], new Font("Segoe UI", 11F), Color.White);
                bullet.Location = new Point(48, 372 + i * 36);
                left.Controls.Add(bullet);
            }

            Label footer = Ui.CreateLabel("\u00A9 2026 IronPulse Fitness", Theme.Small, ColorTranslator.FromHtml("#FFD3D6"));
            footer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            footer.Location = new Point(48, 575);
            left.Controls.Add(footer);

            // ---------------------------------------------------------- login form (right)
            _right.Dock = DockStyle.Fill;
            _right.BackColor = Theme.Background;

            _box.Size = new Size(380, 400);
            _box.BackColor = Theme.Background;

            Label title = Ui.CreateLabel("Welcome Back", new Font("Segoe UI", 26F, FontStyle.Bold), Theme.TextPrimary);
            title.Location = new Point(0, 0);
            Label subtitle = Ui.CreateLabel("Sign in to access your gym dashboard", Theme.Body, Theme.Muted);
            subtitle.Location = new Point(3, 56);

            Label userCaption = Ui.CreateLabel("USERNAME", Theme.SmallBold, Theme.Muted);
            userCaption.Location = new Point(2, 112);
            RoundedPanel userInput = Ui.CreateInput(out _txtUser, "Enter your username", 380);
            userInput.Location = new Point(0, 134);

            Label passCaption = Ui.CreateLabel("PASSWORD", Theme.SmallBold, Theme.Muted);
            passCaption.Location = new Point(2, 198);
            RoundedPanel passInput = Ui.CreateInput(out _txtPass, "Enter your password", 380);
            passInput.Location = new Point(0, 220);
            passInput.Padding = new Padding(14, 13, 70, 0);
            _txtPass.UseSystemPasswordChar = true;

            _lblToggle = new Label();
            _lblToggle.Text = "SHOW";
            _lblToggle.Font = Theme.SmallBold;
            _lblToggle.ForeColor = Theme.Muted;
            _lblToggle.BackColor = Color.Transparent;
            _lblToggle.Cursor = Cursors.Hand;
            _lblToggle.TextAlign = ContentAlignment.MiddleCenter;
            _lblToggle.Size = new Size(60, 44);
            _lblToggle.Location = new Point(380 - 66, 1);
            _lblToggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _lblToggle.Click += (s, e) => TogglePassword();
            _lblToggle.MouseEnter += (s, e) => _lblToggle.ForeColor = Theme.TextPrimary;
            _lblToggle.MouseLeave += (s, e) => _lblToggle.ForeColor = Theme.Muted;
            passInput.Controls.Add(_lblToggle);
            _lblToggle.BringToFront();

            RoundButton login = new RoundButton();
            login.Text = "LOGIN";
            login.Kind = ButtonKind.Primary;
            login.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            login.Size = new Size(380, 50);
            login.Location = new Point(0, 298);
            login.Click += (s, e) => DoLogin();

            Label hint = Ui.CreateLabel("Default credentials:   admin  /  1234", Theme.Small, Theme.Muted);
            hint.AutoSize = false;
            hint.TextAlign = ContentAlignment.MiddleCenter;
            hint.Size = new Size(380, 24);
            hint.Location = new Point(0, 366);

            _box.Controls.Add(title);
            _box.Controls.Add(subtitle);
            _box.Controls.Add(userCaption);
            _box.Controls.Add(userInput);
            _box.Controls.Add(passCaption);
            _box.Controls.Add(passInput);
            _box.Controls.Add(login);
            _box.Controls.Add(hint);

            _right.Controls.Add(_box);
            _right.Resize += (s, e) => CenterBox();

            // Added first => docked last (Fill takes what the left panel leaves).
            Controls.Add(_right);
            Controls.Add(left);

            AcceptButton = login;
            Shown += (s, e) => { CenterBox(); _txtUser.Focus(); };
        }

        private void CenterBox()
        {
            _box.Location = new Point(Math.Max(0, (_right.Width - _box.Width) / 2),
                                      Math.Max(0, (_right.Height - _box.Height) / 2));
        }

        private void TogglePassword()
        {
            _txtPass.UseSystemPasswordChar = !_txtPass.UseSystemPasswordChar;
            _lblToggle.Text = _txtPass.UseSystemPasswordChar ? "SHOW" : "HIDE";
            _txtPass.Focus();
        }

        private void DoLogin()
        {
            string user = _txtUser.Text.Trim();
            string pass = _txtPass.Text;

            if (user.Length == 0)
            {
                Ui.Warn(this, "Please enter your username.", "Login");
                _txtUser.Focus();
                return;
            }
            if (pass.Length == 0)
            {
                Ui.Warn(this, "Please enter your password.", "Login");
                _txtPass.Focus();
                return;
            }
            if (!AuthService.Login(user, pass))
            {
                Ui.Error(this, "Invalid username or password.\nPlease try again.", "Login Failed");
                _txtPass.Clear();
                _txtPass.Focus();
                return;
            }

            Navigator.Go(AppPage.Dashboard);
        }
    }
}
