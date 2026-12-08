using System.Drawing.Drawing2D;
namespace VocabManager.Helpers;

public static partial class Theme
{
    public static Color Back = Color.FromArgb(10, 18, 40), Surface = Color.FromArgb(19, 31, 62),
        Accent = Color.FromArgb(22, 119, 242), Text = Color.White, Muted = Color.FromArgb(160, 175, 205),
        Field = Color.FromArgb(32, 48, 88);
    public static bool Light;
    static float scale = 1;

    public static void Load(string theme, string fontSize)
    {
        scale = fontSize == "90" ? 0.9f : fontSize == "115" ? 1.15f : 1;
        Light = theme == "Light";
        if (!Light) return;
        Back = Color.FromArgb(235, 240, 250);
        Surface = Color.White;
        Field = Color.FromArgb(225, 232, 246);
        Text = Color.FromArgb(20, 30, 55);
        Muted = Color.FromArgb(80, 95, 125);
    }

    public static Font Ui(float size, bool bold = false) =>
        new("Segoe UI", size * scale, bold ? FontStyle.Bold : FontStyle.Regular);
    public static Font Khmer(float size) => new("Leelawadee UI", size * scale);

    public static void Round(Control c, int radius = 14)
    {
        void Apply()
        {
            if (c.Width < radius || c.Height < radius) return;
            using var p = new GraphicsPath();
            int d = radius, w = c.Width - d, h = c.Height - d;
            p.AddArc(0, 0, d, d, 180, 90); p.AddArc(w, 0, d, d, 270, 90);
            p.AddArc(w, h, d, d, 0, 90); p.AddArc(0, h, d, d, 90, 90);
            p.CloseFigure();
            c.Region = new Region(p);
        }
        c.Resize += (_, _) => Apply();
        Apply();
    }

    public static Button Button(string text, Color color)
    {
        var b = new Button { Text = text, BackColor = color, ForeColor = Text, Font = Ui(10, true),
            FlatStyle = FlatStyle.Flat, Size = new Size(180, 44), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0;
        Round(b);
        return b;
    }

    public static Label Label(string text, float size = 10, bool bold = false) =>
        new() { Text = text, Font = Ui(size, bold), ForeColor = Text, AutoSize = true };
}
