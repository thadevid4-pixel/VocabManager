using VocabManager.Helpers;
using VocabManager.Services;
namespace VocabManager.Forms;

public class DashboardPage : UserControl
{
    public DashboardPage(Action reload)
    {
        var root = Table(1, 4);
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));

        root.Controls.Add(new Banner());

        var cards = Table(4, 1);
        foreach (var (glyph, title, value, color) in new[] {
            ("\uE82D", "Total words", $"{VocabularyService.Total()}", Color.FromArgb(25, 70, 150)),
            ("\uE73E", "Learned", $"{VocabularyService.Learned()}", Color.FromArgb(20, 105, 85)),
            ("\uE945", "Study streak", $"{VocabularyService.Streak()} days", Color.FromArgb(145, 85, 25)),
            ("\uE823", "Today's study", $"{VocabularyService.MinutesToday()} min", Color.FromArgb(80, 40, 140)) })
        {
            var icon = Theme.Label(glyph, 24);
            icon.Font = new Font("Segoe MDL2 Assets", 24);
            icon.Location = new Point(18, 28);
            var text = Theme.Label($"{title}\n{value}", 14, true);
            text.Location = new Point(80, 18);
            icon.ForeColor = text.ForeColor = Color.White;
            cards.Controls.Add(Card(color, icon, text));
        }
        root.Controls.Add(cards);

        var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            RowHeadersVisible = false, BorderStyle = BorderStyle.None, BackgroundColor = Theme.Surface,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, EnableHeadersVisualStyles = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        grid.DefaultCellStyle.BackColor = grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Surface;
        grid.DefaultCellStyle.ForeColor = grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Text;
        grid.RowTemplate.Height = 36;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(40, 58, 100);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 60, 115);
        grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex == 3 && e.CellStyle is { } style)
                style.ForeColor = e.Value as string == "Easy" ? (Theme.Light ? Color.SeaGreen : Color.LightGreen)
                    : e.Value as string == "Hard" ? Color.Salmon : Color.Orange;
        };
        foreach (var name in new[] { "Word", "Meaning (ខ្មែរ)", "Example sentence", "Level" })
            grid.Columns.Add(name, name);
        grid.Columns[1].DefaultCellStyle.Font = Theme.Khmer(11);
        foreach (var row in VocabularyService.Recent()) grid.Rows.Add(row);
        var middle = Table(2, 1);
        middle.ColumnStyles[0].Width = 64;
        middle.ColumnStyles[1].Width = 36;
        middle.Controls.Add(Card(Theme.Surface, grid, Title("Recent vocabulary")));
        middle.Controls.Add(Card(Theme.Surface, new StudyCard(reload)));
        root.Controls.Add(middle);

        var bottom = Table(3, 1);
        var plan = Theme.Label(VocabularyService.Schedule(), 10);
        plan.Dock = DockStyle.Fill;
        plan.AutoSize = false;
        bottom.Controls.Add(Card(Theme.Surface, plan, Title("Review schedule")));
        var data = VocabularyService.AddedLast30Days();
        var chart = new Panel { Dock = DockStyle.Fill };
        chart.Resize += (_, _) => chart.Invalidate();
        chart.Paint += (_, e) =>
        {
            int max = Math.Max(1, data.Max());
            float step = chart.Width / 30f;
            using var brush = new SolidBrush(Theme.Accent);
            for (int i = 0; i < data.Length; i++)
            {
                float h = (chart.Height - 20f) * data[i] / max;
                e.Graphics.FillRectangle(brush, i * step, chart.Height - h, step * 0.7f, h);
            }
            TextRenderer.DrawText(e.Graphics, $"Peak: {max} per day", Font, Point.Empty, Theme.Muted);
        };
        bottom.Controls.Add(Card(Theme.Surface, chart, Title("Words added, last 30 days")));

        var top = VocabularyService.TopCategories();
        int total = Math.Max(1, VocabularyService.Total());
        var bars = new Panel { Dock = DockStyle.Fill };
        bars.Resize += (_, _) => bars.Invalidate();
        bars.Paint += (_, e) =>
        {
            Color[] colors = [Theme.Accent, Color.MediumSeaGreen, Color.Orange, Color.MediumPurple];
            for (int i = 0; i < top.Count; i++)
            {
                int percent = Convert.ToInt32(top[i][1]) * 100 / total, y = i * 33;
                TextRenderer.DrawText(e.Graphics, $"{top[i][0]}  {percent}%", Font, new Point(0, y), Theme.Text);
                e.Graphics.FillRectangle(Brushes.MidnightBlue, 0, y + 22, bars.Width, 7);
                using var fill = new SolidBrush(colors[i]);
                e.Graphics.FillRectangle(fill, 0, y + 22, bars.Width * percent / 100, 7);
            }
        };
        bottom.Controls.Add(Card(Theme.Surface, bars, Title("Top categories")));
        root.Controls.Add(bottom);
        Controls.Add(root);
    }

    static TableLayoutPanel Table(int columns, int rows)
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = columns, RowCount = rows,
            Margin = Padding.Empty };
        for (int i = 0; i < columns; i++)
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
        return t;
    }

    static Label Title(string text)
    {
        var l = Theme.Label(text, 12, true);
        l.Dock = DockStyle.Top;
        l.Padding = new Padding(0, 0, 0, 8);
        return l;
    }

    static Panel Card(Color color, params Control[] children)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = color, Padding = new Padding(14),
            Margin = new Padding(6) };
        p.Controls.AddRange(children);
        Theme.Round(p);
        return p;
    }
}
