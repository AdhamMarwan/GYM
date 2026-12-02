using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    /// <summary>Brand panel used on the login screen (red gradient with soft decorative circles).</summary>
    public class GradientPanel : Panel
    {
        public Color ColorTop { get; set; } = Theme.Primary;
        public Color ColorBottom { get; set; } = ColorTranslator.FromHtml("#7E1F29");

        public GradientPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (Width < 2 || Height < 2) return;

            using (LinearGradientBrush brush = new LinearGradientBrush(ClientRectangle, ColorTop, ColorBottom, 65f))
                g.FillRectangle(brush, ClientRectangle);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush soft = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
            {
                g.FillEllipse(soft, Width - 230, -90, 330, 330);
                g.FillEllipse(soft, -120, Height - 230, 340, 340);
            }
        }
    }
}
