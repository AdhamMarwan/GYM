using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    /// <summary>Sidebar navigation button with an icon glyph and an "active page" state.</summary>
    public class NavButton : Button
    {
        private bool _hover;
        private bool _active;

        public string Glyph { get; set; } = "";

        public bool Active
        {
            get { return _active; }
            set { _active = value; Invalidate(); }
        }

        public NavButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.BodyBold;
            BackColor = Theme.Sidebar;
            Size = new Size(218, 46);
        }

        protected override bool ShowFocusCues { get { return false; } }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Sidebar);

            if ((_active || _hover) && Width > 2 && Height > 2)
            {
                using (GraphicsPath path = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 12))
                using (SolidBrush brush = new SolidBrush(_active ? Theme.Primary : Theme.NavHover))
                    g.FillPath(brush, path);
            }

            Color textColor = (_active || _hover) ? Theme.TextPrimary : Theme.Muted;
            TextRenderer.DrawText(g, Glyph, Theme.Symbol, new Rectangle(14, 0, 30, Height), textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(52, 0, Width - 60, Height), textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
    }
}
