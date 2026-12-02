using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    /// <summary>
    /// A date picker that matches the dark theme (the standard DateTimePicker cannot be
    /// re-coloured). Clicking opens a drop-down calendar.
    /// </summary>
    public class DarkDatePicker : Control
    {
        private DateTime _value = DateTime.Today;
        private bool _hover;

        public event EventHandler ValueChanged;

        public DateTime Value
        {
            get { return _value; }
            set
            {
                DateTime v = value.Date;
                if (_value == v) return;
                _value = v;
                Invalidate();
                EventHandler handler = ValueChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        public DarkDatePicker()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Font = Theme.InputFont;
            BackColor = Theme.Input;
            ForeColor = Theme.TextPrimary;
            Size = new Size(200, 29);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button == MouseButtons.Left) ShowCalendar();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.F4 || e.KeyCode == Keys.Down)
            {
                e.Handled = true;
                ShowCalendar();
            }
        }

        private void ShowCalendar()
        {
            MonthCalendar calendar = new MonthCalendar();
            calendar.MaxSelectionCount = 1;
            calendar.BackColor = Theme.Card;
            calendar.ForeColor = Theme.TextPrimary;
            calendar.TitleBackColor = Theme.Primary;
            calendar.TitleForeColor = Color.White;
            calendar.TrailingForeColor = Theme.Muted;
            calendar.SetDate(_value);

            ToolStripDropDown drop = new ToolStripDropDown();
            drop.Padding = Padding.Empty;
            drop.BackColor = Theme.Card;

            ToolStripControlHost host = new ToolStripControlHost(calendar);
            host.Margin = Padding.Empty;
            host.Padding = Padding.Empty;
            host.AutoSize = true;
            drop.Items.Add(host);

            calendar.DateSelected += (s, e) =>
            {
                Value = e.Start;
                drop.Close();
            };

            drop.Show(this, new Point(0, Height + 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Background);
            if (Width < 4 || Height < 4) return;

            Color border = (_hover || Focused) ? Theme.Primary : Theme.Border;
            using (GraphicsPath path = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 5))
            using (SolidBrush fill = new SolidBrush(BackColor))
            using (Pen pen = new Pen(border))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            string text = _value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
            TextRenderer.DrawText(g, text, Font, new Rectangle(10, 0, Width - 40, Height), ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "\u25BE", Theme.Symbol, new Rectangle(Width - 30, 0, 24, Height), Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
