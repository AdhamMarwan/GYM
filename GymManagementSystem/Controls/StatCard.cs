using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    /// <summary>Statistic card: icon bubble + caption, a big value and an optional sub text.</summary>
    public class StatCard : RoundedPanel
    {
        private readonly Label _caption = new Label();
        private readonly Label _value = new Label();
        private readonly Label _sub = new Label();
        private readonly string _glyph;
        private readonly Color _accent;
        private readonly Rectangle _bubble;

        public string Value
        {
            get { return _value.Text; }
            set { _value.Text = value; }
        }

        public string SubText
        {
            get { return _sub.Text; }
            set { _sub.Text = value; }
        }

        public StatCard(string caption, string glyph, Color accent, bool compact)
        {
            _glyph = glyph;
            _accent = accent;
            Radius = 16;

            int bubbleSize = compact ? 36 : 40;
            int bubbleY = compact ? 14 : 18;
            _bubble = new Rectangle(20, bubbleY, bubbleSize, bubbleSize);

            _caption.Text = caption;
            _caption.AutoSize = true;
            _caption.Font = Theme.Small;
            _caption.ForeColor = Theme.Muted;
            _caption.BackColor = Color.Transparent;
            _caption.Location = new Point(_bubble.Right + 12, bubbleY + (bubbleSize - 20) / 2);

            _value.AutoSize = true;
            _value.Font = Theme.BigNumber;
            _value.ForeColor = Theme.TextPrimary;
            _value.BackColor = Color.Transparent;
            _value.Location = new Point(16, _bubble.Bottom + 6);
            _value.Text = "0";

            _sub.AutoSize = true;
            _sub.Font = Theme.Small;
            _sub.ForeColor = Theme.Muted;
            _sub.BackColor = Color.Transparent;
            _sub.Location = new Point(20, _bubble.Bottom + 52);
            _sub.Visible = !compact;

            Controls.Add(_caption);
            Controls.Add(_value);
            Controls.Add(_sub);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = Ui.RoundedRect(_bubble, 11))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(45, _accent)))
                g.FillPath(brush, path);

            TextRenderer.DrawText(g, _glyph, Theme.Symbol, _bubble, _accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
