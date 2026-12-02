using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    /// <summary>A membership plan displayed as an attractive card with Edit / Delete buttons.</summary>
    public class PlanCard : RoundedPanel
    {
        private readonly bool _popular;
        private readonly Color _accent;

        public PlanCard(MembershipPlan plan, int memberCount, bool popular, Color accent,
                        Action<MembershipPlan> onEdit, Action<MembershipPlan> onDelete)
        {
            _popular = popular;
            _accent = accent;
            Size = new Size(300, 410);
            Radius = 18;

            Label name = new Label
            {
                Text = plan.Name,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(24, 28),
                Size = new Size(134, 34),
                AutoEllipsis = true
            };

            Label price = new Label
            {
                Text = Ui.Money(plan.Price),
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Theme.Primary,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(22, 76),
                Size = new Size(260, 52),
                AutoEllipsis = true
            };

            Label duration = new Label
            {
                Text = "for " + plan.DurationText,
                Font = Theme.Body,
                ForeColor = Theme.Muted,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(26, 130),
                Size = new Size(250, 24)
            };

            Label description = new Label
            {
                Text = plan.Description,
                Font = Theme.Body,
                ForeColor = Color.FromArgb(205, 210, 224),
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(26, 182),
                Size = new Size(250, 100)
            };

            Label members = new Label
            {
                Text = memberCount == 1 ? "1 member enrolled" : memberCount + " members enrolled",
                Font = Theme.SmallBold,
                ForeColor = Theme.Muted,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(26, 300),
                Size = new Size(250, 22)
            };

            RoundButton edit = new RoundButton
            {
                Text = "Edit",
                Kind = ButtonKind.Secondary,
                Location = new Point(24, 346),
                Size = new Size(120, 42)
            };
            RoundButton delete = new RoundButton
            {
                Text = "Delete",
                Kind = ButtonKind.Danger,
                Location = new Point(156, 346),
                Size = new Size(120, 42)
            };
            edit.Click += (s, e) => onEdit(plan);
            delete.Click += (s, e) => onDelete(plan);

            Controls.Add(name);
            Controls.Add(price);
            Controls.Add(duration);
            Controls.Add(description);
            Controls.Add(members);
            Controls.Add(edit);
            Controls.Add(delete);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // accent bar at the top of the card
            using (SolidBrush bar = new SolidBrush(_accent))
                g.FillRectangle(bar, 24, 0, 56, 4);

            // divider
            using (Pen line = new Pen(Theme.Border))
                g.DrawLine(line, 24, 168, Width - 25, 168);

            if (_popular)
            {
                Rectangle pill = new Rectangle(Width - 24 - 112, 32, 112, 26);
                using (GraphicsPath path = Ui.RoundedRect(pill, 13))
                using (SolidBrush brush = new SolidBrush(Theme.Primary))
                    g.FillPath(brush, path);
                TextRenderer.DrawText(g, "MOST POPULAR", Theme.SmallBold, pill, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }
    }
}
