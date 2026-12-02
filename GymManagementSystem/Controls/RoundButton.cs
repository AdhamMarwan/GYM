using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    public enum ButtonKind
    {
        Primary,
        Secondary,
        Danger
    }

    /// <summary>Flat, rounded, custom painted button with hover / pressed states.</summary>
    public class RoundButton : Button
    {
        private bool _hover;
        private bool _down;
        private ButtonKind _kind = ButtonKind.Primary;

        public int Radius { get; set; } = 10;

        public ButtonKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        public RoundButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.BodyBold;
            ForeColor = Theme.TextPrimary;
            BackColor = Theme.Background;
            Size = new Size(120, 42);
        }

        protected override bool ShowFocusCues { get { return false; } }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _down = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        private Color NormalColor()
        {
            switch (_kind)
            {
                case ButtonKind.Primary: return Theme.Primary;
                case ButtonKind.Danger: return Theme.DangerBg;
                default: return Theme.Input;
            }
        }

        private Color HoverColor()
        {
            switch (_kind)
            {
                case ButtonKind.Primary: return Theme.PrimaryHover;
                case ButtonKind.Danger: return Theme.DangerHover;
                default: return Theme.SecondaryHover;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Background);

            Color fill;
            if (!Enabled) fill = Theme.CardAlt;
            else if (_down) fill = ControlPaint.Dark(HoverColor(), 0.1f);
            else if (_hover) fill = HoverColor();
            else fill = NormalColor();

            if (Width > 2 && Height > 2)
            {
                using (GraphicsPath path = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                    if (_kind == ButtonKind.Secondary && Enabled)
                    {
                        using (Pen pen = new Pen(Theme.Border))
                            g.DrawPath(pen, path);
                    }
                }
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle,
                Enabled ? ForeColor : Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }
}
