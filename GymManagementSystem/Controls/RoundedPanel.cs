using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    /// <summary>A panel with rounded corners, used for every "card" in the application.</summary>
    public class RoundedPanel : Panel
    {
        public int Radius { get; set; } = 16;
        public Color OuterColor { get; set; } = Theme.Background;
        public Color BorderColor { get; set; } = Theme.Border;
        public bool ShowBorder { get; set; } = true;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Theme.Card;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(OuterColor);
            if (Width < 3 || Height < 3) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (SolidBrush fill = new SolidBrush(BackColor))
            {
                g.FillPath(fill, path);
                if (ShowBorder)
                {
                    using (Pen pen = new Pen(BorderColor))
                        g.DrawPath(pen, path);
                }
            }
        }
    }
}
