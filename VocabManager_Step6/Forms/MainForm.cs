using VocabManager.Helpers;
using VocabManager.Services;
namespace VocabManager.Forms;

public class MainForm : Form
{
    readonly Panel content = new() { Dock = DockStyle.Fill, Padding = new Padding(16) };

    public MainForm()
    {
        Text = "Personal English Vocabulary Manager";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Size = new Size(1280, 800);
        MinimumSize = new Size(1100, 720);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Back;
        Font = Theme.Ui(10);

        var side = new FlowLayoutPanel { Dock = DockStyle.Left, Width = 220,
            FlowDirection = FlowDirection.TopDown, Padding = new Padding(16), BackColor = Theme.Surface };
        var brand = Theme.Label("Learn English\nBuild a better future", 11, true);
        brand.Margin = new Padding(3, 8, 3, 24);
        side.Controls.Add(new PictureBox { Size = new Size(96, 96), SizeMode = PictureBoxSizeMode.Zoom,
            Margin = new Padding(46, 0, 0, 0),
            Image = Image.FromStream(typeof(MainForm).Assembly.GetManifestResourceStream("logo.png")!) });
        side.Controls.Add(brand);

        var nav = new List<IconButton>();
        IconButton Nav(string glyph, string text)
        {
            var button = new IconButton(glyph, text, Theme.Surface, false) { Width = 188 };
            nav.Add(button);
            side.Controls.Add(button);
            return button;
        }
        void Go(IconButton active, Control page)
        {
            foreach (var n in nav) n.BackColor = n == active ? Theme.Accent : Theme.Surface;
            foreach (var old in content.Controls.Cast<Control>().ToArray()) old.Dispose();
            page.Dock = DockStyle.Fill;
            content.Controls.Add(page);
        }
        var home = Nav("\uE80F", "Dashboard");
        var add = Nav("\uE710", "Add New Word");
        var words = Nav("\uE8F1", "My Vocabulary");
        var study = Nav("\uE768", "Study Practice");
        var plan = Nav("\uE787", "Review Schedule");
        var stats = Nav("\uE9D2", "Statistics");
        var settings = Nav("\uE713", "Settings");
        var about = Nav("\uE946", "About");
        void ShowHome() => Go(home, new DashboardPage(ShowHome));
        void ShowStudy() => Go(study, new StudyPage());
        words.Click += (_, _) => Go(words, new VocabularyPage());
        stats.Click += (_, _) => Go(stats, new StatisticsPage());
        home.Click += (_, _) => ShowHome();
        add.Click += (_, _) => Go(add, new AddWordPage(ShowHome));
        study.Click += (_, _) => ShowStudy();
        plan.Click += (_, _) => Go(plan, new SchedulePage(ShowStudy));
        settings.Click += (_, _) => Go(settings, new SettingsPage());
        about.Click += (_, _) => MessageBox.Show("Personal English Vocabulary Manager\nVersion 1.1", "About");

        Controls.Add(content);
        Controls.Add(side);
        ShowHome();
    }
}
