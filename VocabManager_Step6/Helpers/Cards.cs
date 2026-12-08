namespace VocabManager.Helpers;

public static partial class Theme
{
    public static Panel Card(Color color, params Control[] children)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = color, Padding = new Padding(16), Margin = new Padding(6) };
        p.Controls.AddRange(children);
        Round(p);
        return p;
    }

    public static Label Header(string text, float size = 13) => new() { Text = text, Dock = DockStyle.Top,
        Height = (int)(size * 3), Font = Ui(size, true), ForeColor = Text };

    public static Panel Progress(int value, int total)
    {
        var p = new Panel { Dock = DockStyle.Bottom, Height = 8, BackColor = Field };
        p.Resize += (_, _) => p.Invalidate();
        p.Paint += (_, e) =>
        {
            using var fill = new SolidBrush(Accent);
            e.Graphics.FillRectangle(fill, 0, 0, p.Width * value / Math.Max(1, total), p.Height);
        };
        return p;
    }
}
