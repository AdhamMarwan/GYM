using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Controls
{
    /// <summary>Logo placeholder: a rounded square with a dumbbell drawn in code.</summary>
    public class LogoBadge : Control
    {
        public bool Inverted { get; set; }

        public LogoBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(44, 44);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Width < 8 || Height < 8) return;

            Color back = Inverted ? Color.White : Theme.Primary;
            Color fore = Inverted ? Theme.Primary : Color.White;

            using (GraphicsPath path = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Width / 4))
            using (SolidBrush bg = new SolidBrush(back))
                g.FillPath(bg, path);

            float w = Width, h = Height, cy = h / 2f;
            using (SolidBrush brush = new SolidBrush(fore))
            {
                g.FillRectangle(brush, w * 0.30f, cy - h * 0.045f, w * 0.40f, h * 0.09f);   // bar
                g.FillRectangle(brush, w * 0.25f, cy - h * 0.22f, w * 0.08f, h * 0.44f);    // left inner plate
                g.FillRectangle(brush, w * 0.67f, cy - h * 0.22f, w * 0.08f, h * 0.44f);    // right inner plate
                g.FillRectangle(brush, w * 0.15f, cy - h * 0.14f, w * 0.08f, h * 0.28f);    // left outer plate
                g.FillRectangle(brush, w * 0.77f, cy - h * 0.14f, w * 0.08f, h * 0.28f);    // right outer plate
            }
        }
    }
}
