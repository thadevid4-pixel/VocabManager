namespace VocabManager.Helpers;

public class IconButton : Button
{
    readonly string glyph;
    readonly bool center;
    public IconButton(string glyph, string text, Color color, bool center = true)
    {
        this.glyph = glyph; this.center = center;
        Text = text; BackColor = color; ForeColor = color.GetBrightness() > 0.8f ? Theme.Text : Color.White; Font = Theme.Ui(10, true);
        FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; Cursor = Cursors.Hand;
        FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.2f);
        Size = new Size(150, 42);
        BackColorChanged += (_, _) => ForeColor = BackColor.GetBrightness() > 0.8f ? Theme.Text : Color.White;
        BackColorChanged += (_, _) => FlatAppearance.MouseOverBackColor = ControlPaint.Light(BackColor, 0.2f);
        Theme.Round(this);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.Clear(ClientRectangle.Contains(PointToClient(MousePosition))
            ? FlatAppearance.MouseOverBackColor : BackColor);
        using var icons = new Font("Segoe MDL2 Assets", 12);
        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
        int width = TextRenderer.MeasureText(Text, Font).Width + 28;
        int x = center ? (Width - width) / 2 : 16;
        TextRenderer.DrawText(e.Graphics, glyph, icons, new Rectangle(x, 0, 24, Height), ForeColor, flags);
        TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(x + 30, 0, Width - x - 30, Height), ForeColor, flags);
    }
}

public class Banner : Control
{
    public Banner() { Dock = DockStyle.Fill; DoubleBuffered = true; ResizeRedraw = true; Theme.Round(this); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        using var sky = new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle,
            Color.FromArgb(15, 30, 75), Color.FromArgb(105, 70, 145), 15f);
        g.FillRectangle(sky, ClientRectangle);
        using var city = new SolidBrush(Color.FromArgb(9, 14, 35));
        for (int i = 0; i < 18; i++)
            g.FillRectangle(city, Width - 380 + i * 22, Height - 22 - i * 7 % 27, 20, 60);
        int tower = Width - 170;
        g.FillRectangle(city, tower, 38, 28, Height);
        g.FillPolygon(city, new Point[] { new(tower - 3, 38), new(tower + 14, 6), new(tower + 31, 38) });
        g.FillEllipse(Brushes.Gold, tower + 6, 45, 16, 16);
        TextRenderer.DrawText(g, "Welcome back!", Theme.Ui(22, true), new Point(24, 14), Color.White, Color.Transparent);
        TextRenderer.DrawText(g, $"Keep learning, keep growing.   {DateTime.Today:dddd, MMM d, yyyy}",
            Theme.Ui(11), new Point(28, 66), Color.White, Color.Transparent);
    }
}
