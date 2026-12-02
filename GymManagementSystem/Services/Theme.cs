using System.Drawing;

namespace GymManagementSystem.Services
{
    /// <summary>Central place for all colours and fonts so every page looks consistent.</summary>
    public static class Theme
    {
        public static readonly Color Background   = ColorTranslator.FromHtml("#171923");
        public static readonly Color Sidebar      = ColorTranslator.FromHtml("#202431");
        public static readonly Color Card         = ColorTranslator.FromHtml("#212637");
        public static readonly Color CardAlt      = ColorTranslator.FromHtml("#1B1F2D");
        public static readonly Color RowAlt       = ColorTranslator.FromHtml("#252B3E");
        public static readonly Color Input        = ColorTranslator.FromHtml("#2B3145");
        public static readonly Color Border       = ColorTranslator.FromHtml("#303751");
        public static readonly Color Selection    = ColorTranslator.FromHtml("#4B2733");

        public static readonly Color Primary      = ColorTranslator.FromHtml("#E63946");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#F24E5B");
        public static readonly Color PrimaryDown  = ColorTranslator.FromHtml("#C42F3B");
        public static readonly Color DangerBg     = ColorTranslator.FromHtml("#7C2631");
        public static readonly Color DangerHover  = ColorTranslator.FromHtml("#A02F3D");
        public static readonly Color SecondaryHover = ColorTranslator.FromHtml("#383F5A");
        public static readonly Color NavHover     = ColorTranslator.FromHtml("#2A3046");

        public static readonly Color TextPrimary  = Color.White;
        public static readonly Color Muted        = ColorTranslator.FromHtml("#9AA3B8");
        public static readonly Color Success      = ColorTranslator.FromHtml("#2ECC71");
        public static readonly Color Warning      = ColorTranslator.FromHtml("#F5A623");
        public static readonly Color Info         = ColorTranslator.FromHtml("#4EA8DE");

        public static readonly Font Body        = new Font("Segoe UI", 10F);
        public static readonly Font BodyBold    = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Small       = new Font("Segoe UI", 9F);
        public static readonly Font SmallBold   = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font Heading     = new Font("Segoe UI", 13F, FontStyle.Bold);
        public static readonly Font Title       = new Font("Segoe UI", 21F, FontStyle.Bold);
        public static readonly Font InputFont   = new Font("Segoe UI", 11F);
        public static readonly Font BigNumber   = new Font("Segoe UI", 22F, FontStyle.Bold);
        public static readonly Font Symbol      = new Font("Segoe UI Symbol", 12F);
        public static readonly Font SymbolLarge = new Font("Segoe UI Symbol", 16F);
    }
}
