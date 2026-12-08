using VocabManager.Data;
using VocabManager.Helpers;
using VocabManager.Services;
namespace VocabManager.Forms;

public class SettingsPage : UserControl
{
    public SettingsPage()
    {
        var theme = Choice("Theme", "Dark", "Dark", "Light");
        var size = Choice("FontSize", "100", "90", "100", "115");
        var goal = new NumericUpDown { Minimum = 1, Maximum = 500, Width = 220,
            Value = int.TryParse(SettingsService.Get("Goal", "10"), out var g) ? Math.Clamp(g, 1, 500) : 10 };

        var save = new IconButton("\uE74E", "Save and restart", Theme.Accent) { Width = 220 };
        var backup = new IconButton("\uE896", "Back up database", Theme.Surface) { Width = 220 };
        var restore = new IconButton("\uE898", "Restore database", Theme.Surface) { Width = 220 };

        save.Click += (_, _) => Try(() =>
        {
            SettingsService.Set("Theme", theme.Text);
            SettingsService.Set("FontSize", size.Text);
            SettingsService.Set("Goal", $"{(int)goal.Value}");
            Application.Restart();
        });
        backup.Click += (_, _) => Try(() =>
        {
            using var dialog = new SaveFileDialog { Filter = "Database (*.db)|*.db",
                FileName = $"vocab-backup-{DateTime.Today:yyyy-MM-dd}.db" };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            Database.Backup(dialog.FileName);
            MessageBox.Show("Backup saved.");
        });
        restore.Click += (_, _) => Try(() =>
        {
            using var dialog = new OpenFileDialog { Filter = "Database (*.db)|*.db" };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            if (MessageBox.Show("Replace all current data with this backup?", "Confirm restore",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            Database.Restore(dialog.FileName);
            MessageBox.Show("Database restored. The application will restart.");
            Application.Restart();
        });

        theme.Font = size.Font = goal.Font = Theme.Ui(11);
        var page = Theme.Columns(2);
        page.RowCount = 2;
        for (int i = 0; i < 2; i++) page.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        page.Controls.Add(Section("Appearance", Theme.Label("Theme"), theme, Theme.Label("Font size (%)"), size));
        page.Controls.Add(Section("Learning Preferences", Theme.Label("Daily goal (words)"), goal, save));
        page.Controls.Add(Section("Data Management", backup, restore));
        page.Controls.Add(Section("Application Information",
            Theme.Label("Personal English Vocabulary Manager\nVersion 1.2\nC# Windows Forms and SQLite")));
        Controls.Add(page);
    }

    static Panel Section(string title, params Control[] items)
    {
        var list = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true };
        foreach (var item in items) item.Margin = new Padding(3, 4, 3, 6);
        list.Controls.AddRange(items);
        return Theme.Card(Theme.Surface, list, Theme.Header(title));
    }

    static ComboBox Choice(string key, string fallback, params string[] items)
    {
        var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        box.Items.AddRange(items);
        box.SelectedItem = SettingsService.Get(key, fallback);
        if (box.SelectedIndex < 0) box.SelectedItem = fallback;
        return box;
    }

    static void Try(Action action)
    {
        try { action(); }
        catch (Exception ex) { MessageBox.Show("The action failed: " + ex.Message); }
    }
}
