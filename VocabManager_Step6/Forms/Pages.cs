using VocabManager.Helpers;
using VocabManager.Services;
namespace VocabManager.Forms;

public class StudyPage : UserControl
{
    public StudyPage(bool all = false)
    {
        var host = Theme.Card(Theme.Surface);
        var session = new HashSet<long>();
        var due = new IconButton("\uE787", "Due words", Theme.Surface);
        var every = new IconButton("\uE8F1", "All words", Theme.Surface);
        var goal = Theme.Label("", 11, true);
        goal.Margin = new Padding(16, 12, 0, 0);
        void Load(bool useAll)
        {
            all = useAll;
            goal.Text = SettingsService.GoalProgress();
            due.BackColor = all ? Theme.Surface : Theme.Accent;
            every.BackColor = all ? Theme.Accent : Theme.Surface;
            foreach (var old in host.Controls.Cast<Control>().ToArray()) old.Dispose();
            host.Controls.Add(new StudyCard(() => Load(all), all, session));
        }
        due.Click += (_, _) => { session.Clear(); Load(false); };
        every.Click += (_, _) => { session.Clear(); Load(true); };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        bar.Controls.AddRange([due, every, goal]);
        Controls.Add(host);
        Controls.Add(bar);
        Load(all);
    }
}

public class SchedulePage : UserControl
{
    public SchedulePage(Action start)
    {
        var columns = Theme.Columns(2);
        columns.RowCount = 2;
        for (int i = 0; i < 2; i++) columns.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        int total = VocabularyService.Total();
        foreach (var (title, from, to, glyph) in new[] { ("Overdue", -3650, -1, "\uE7BA"), ("Today", 0, 0, "\uE823"),
            ("Tomorrow", 1, 1, "\uE787"), ("Upcoming", 2, 3650, "\uE72A") })
        {
            var words = VocabularyService.DueBetween(from, to);
            var list = Theme.Grid("Word", "Review date");
            list.ColumnHeadersVisible = false;
            foreach (var r in words) list.Rows.Add(r);
            var icon = new Label { Text = glyph, Font = new Font("Segoe MDL2 Assets", 18), ForeColor = Theme.Accent,
                Dock = DockStyle.Left, Width = 40 };
            var head = new Panel { Dock = DockStyle.Top, Height = 42 };
            head.Controls.Add(Theme.Header($"{title}: {words.Count} words"));
            head.Controls.Add(icon);
            columns.Controls.Add(Theme.Card(Theme.Surface, list, head, Theme.Progress(words.Count, total)));
        }
        var go = new IconButton("\uE768", "Start Review", Theme.Accent) { Dock = DockStyle.Bottom };
        go.Enabled = VocabularyService.Due() > 0;
        go.Click += (_, _) => start();
        Controls.Add(columns);
        Controls.Add(go);
    }
}

public class StatisticsPage : UserControl
{
    public StatisticsPage()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var cards = Theme.Columns(4);
        foreach (var (title, value, color) in new[] {
            ("Total words", $"{VocabularyService.Total()}", Color.FromArgb(25, 70, 150)),
            ("Learned", $"{VocabularyService.Learned()}", Color.FromArgb(20, 105, 85)),
            ("Need review", $"{VocabularyService.Due()}", Color.FromArgb(145, 85, 25)),
            ("Success rate", VocabularyService.SuccessRate(), Color.FromArgb(80, 40, 140)) })
        {
            var text = Theme.Header($"{title}\n{value}", 14);
            text.Dock = DockStyle.Fill;
            text.ForeColor = Color.White;
            cards.Controls.Add(Theme.Card(color, text));
        }
        root.Controls.Add(cards);

        var charts = Theme.Columns(2);
        foreach (var (title, days) in new[] { ("Last 7 days", 7), ("Last 30 days", 30) })
        {
            var data = VocabularyService.Activity(days);
            charts.Controls.Add(new BarChart($"{title}: {data.Sum(d => d.Item2)} answers", data));
        }
        root.Controls.Add(charts);
        root.Controls.Add(new BarChart("Words per category", VocabularyService.Distribution(), true));
        Controls.Add(root);
    }
}

public class BarChart : Control
{
    readonly string title;
    readonly List<(string Label, int Value)> data;
    readonly bool sideways;

    public BarChart(string title, List<(string, int)> data, bool sideways = false)
    {
        this.title = title; this.data = data; this.sideways = sideways;
        Dock = DockStyle.Fill; BackColor = Theme.Surface; Margin = new Padding(6);
        DoubleBuffered = true; ResizeRedraw = true;
        Theme.Round(this);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        using var bold = Theme.Ui(11, true);
        using var small = Theme.Ui(8);
        using var brush = new SolidBrush(Theme.Accent);
        TextRenderer.DrawText(g, title, bold, new Point(16, 10), Theme.Text);
        if (data.Count == 0) return;
        int max = Math.Max(1, data.Max(d => d.Value));
        if (sideways)
        {
            float row = (Height - 52f) / data.Count;
            for (int i = 0; i < data.Count; i++)
            {
                int y = 44 + (int)(i * row), w = (Width - 230) * data[i].Value / max;
                TextRenderer.DrawText(g, data[i].Label, small, new Point(16, y), Theme.Text);
                g.FillRectangle(brush, 170, y + 3, w, Math.Max(3, row * 0.5f));
                TextRenderer.DrawText(g, $"{data[i].Value}", small, new Point(178 + w, y), Theme.Muted);
            }
            return;
        }
        float step = (Width - 40f) / data.Count;
        g.DrawLine(Pens.Gray, 20, Height - 28, Width - 20, Height - 28);
        for (int i = 0; i < data.Count; i++)
        {
            float x = 20 + i * step, h = Math.Max(0, Height - 90f) * data[i].Value / max;
            g.FillRectangle(brush, x + step * 0.15f, Height - 28 - h, step * 0.7f, h);
            if (data[i].Value > 0 && data.Count <= 10)
                TextRenderer.DrawText(g, $"{data[i].Value}", small, new Point((int)x + 4, Height - 46 - (int)h), Theme.Text);
            if (data.Count <= 10 || i % 7 == 1)
                TextRenderer.DrawText(g, data[i].Label, small, new Point((int)x, Height - 22), Theme.Muted);
        }
    }
}
