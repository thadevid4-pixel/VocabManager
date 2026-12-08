using VocabManager.Helpers;
using VocabManager.Services;
namespace VocabManager.Forms;

public class StudyCard : UserControl
{
    public StudyCard(Action answered, bool all = false, HashSet<long>? session = null)
    {
        Dock = DockStyle.Fill;
        session ??= new HashSet<long>();
        var queue = VocabularyService.PracticeQueue(all);
        if (all) queue = queue.Where(r => !session.Contains((long)r[0])).ToList();
        int done = session.Count(id => queue.All(r => (long)r[0] != id));

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        void Line(Label label, float percent)
        {
            body.RowStyles.Add(new RowStyle(SizeType.Percent, percent));
            body.Controls.Add(label);
        }
        Label Text(string text, Font font, Color color) => new() { Text = text, Font = font, ForeColor = color,
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, AutoEllipsis = true };

        Controls.Add(body);
        Controls.Add(Theme.Header($"Study Practice: {queue.Count} remaining", 11));
        Controls.Add(Theme.Progress(done, done + queue.Count));
        if (queue.Count == 0)
        {
            Line(Text(all ? "Round complete. Select All words to start again." : "No words are due for review.",
                Theme.Ui(12), Theme.Muted), 100);
            return;
        }

        var w = queue[0];
        var shown = DateTime.Now;
        var meaning = Text($"{w[3]}", Theme.Khmer(15), Theme.Text);
        var example = Text($"{w[4]}", Theme.Ui(10), Theme.Muted);
        meaning.Visible = example.Visible = false;
        Line(Text($"{w[1]}", Theme.Ui(22, true), Theme.Text), 35);
        Line(Text($"{w[2]}", Theme.Ui(11), Theme.Muted), 15);
        Line(meaning, 25);
        Line(example, 25);

        var buttons = Theme.Columns(3);
        buttons.Dock = DockStyle.Bottom;
        buttons.Height = 50;
        var show = new IconButton("\uE7B3", "Show Meaning", Theme.Accent) { Dock = DockStyle.Bottom };
        show.Click += (_, _) => meaning.Visible = example.Visible = true;
        foreach (var (glyph, text, result, color) in new[] {
            ("\uE73E", "I Know", "Know", Color.FromArgb(16, 150, 100)),
            ("\uE72C", "Again", "Review", Color.FromArgb(220, 125, 20)),
            ("\uE711", "Forgot", "Forgot", Color.FromArgb(215, 50, 75)) })
        {
            var b = new IconButton(glyph, text, color) { Dock = DockStyle.Fill };
            b.Click += (_, _) =>
            {
                try
                {
                    int seconds = (int)Math.Min(120, (DateTime.Now - shown).TotalSeconds);
                    VocabularyService.Answer((long)w[0], result, seconds);
                    session.Add((long)w[0]);
                    BeginInvoke(answered);
                }
                catch (Exception ex) { MessageBox.Show("Your answer was not saved: " + ex.Message); }
            };
            buttons.Controls.Add(b);
        }
        Controls.Add(show);
        Controls.Add(buttons);
    }
}
