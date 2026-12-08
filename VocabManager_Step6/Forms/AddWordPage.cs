using VocabManager.Helpers;
using VocabManager.Models;
using VocabManager.Services;
namespace VocabManager.Forms;

public class AddWordPage : UserControl
{
    readonly TextBox english = Input(), khmer = Input(), pronunciation = Input(),
        example = Input(), notes = Input();
    readonly ComboBox part = Choice("Noun", "Verb", "Adjective", "Adverb", "Phrase", "Other"),
        category = Choice(), level = Choice("Easy", "Medium", "Hard");

    readonly long? editId;
    readonly Action done;

    public AddWordPage(Action close, long? id = null)
    {
        editId = id;
        done = close;
        AutoScroll = true;
        khmer.Font = Theme.Khmer(12);
        category.DisplayMember = "Name";
        category.Items.AddRange(VocabularyService.Categories().ToArray<object>());

        var sections = new TableLayoutPanel { Dock = DockStyle.Top, Height = 390, ColumnCount = 2 };
        sections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        sections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        sections.Controls.Add(Section("Word details", ("English word *", english),
            ("Khmer meaning *", khmer), ("Pronunciation", pronunciation), ("Part of speech", part)));
        sections.Controls.Add(Section("Usage and organization", ("Example sentence", example),
            ("Category", category), ("Difficulty", level), ("Notes", notes)));

        var save = new IconButton("\uE74E", "Save", Theme.Accent);
        var clear = new IconButton("\uE75C", "Clear", Theme.Surface);
        var cancel = new IconButton("\uE711", "Cancel", Theme.Surface);
        save.Click += (_, _) => Save();
        clear.Click += (_, _) => Clear();
        cancel.Click += (_, _) => close();
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        buttons.Controls.AddRange([save, clear, cancel]);

        var title = Theme.Label(id == null ? "Add new word" : "Edit word", 18, true);
        title.Dock = DockStyle.Top;
        title.Padding = new Padding(0, 0, 0, 16);
        Controls.AddRange([buttons, sections, title]);
        Clear();
        if (id is long existing)
        {
            var w = VocabularyService.Get(existing);
            english.Text = w.English; khmer.Text = w.Khmer; pronunciation.Text = w.Pronunciation;
            example.Text = w.Example; notes.Text = w.Notes;
            part.SelectedItem = w.PartOfSpeech; level.SelectedItem = w.Difficulty;
            category.SelectedItem = category.Items.Cast<Category>().First(c => c.Id == w.CategoryId);
        }
    }

    static Panel Section(string heading, params (string, Control)[] fields)
    {
        var flow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, BackColor = Theme.Surface,
            Padding = new Padding(18) };
        flow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        flow.Controls.Add(Theme.Label(heading, 13, true));
        foreach (var (name, input) in fields)
        {
            flow.Controls.Add(Theme.Label(name));
            var box = new Panel { Height = 40, Dock = DockStyle.Top, Padding = new Padding(10, 8, 10, 4),
                BackColor = Theme.Field, Margin = new Padding(3, 3, 3, 12) };
            input.Dock = DockStyle.Fill;
            input.Margin = Padding.Empty;
            input.BackColor = box.BackColor;
            box.Controls.Add(input);
            Theme.Round(box);
            flow.Controls.Add(box);
        }
        flow.Margin = new Padding(6);
        Theme.Round(flow);
        return flow;
    }

    static TextBox Input() => new() { Anchor = AnchorStyles.Left | AnchorStyles.Right,
        Font = Theme.Ui(12), BackColor = Theme.Surface, ForeColor = Theme.Text,
        BorderStyle = BorderStyle.None, MaxLength = 500, Margin = new Padding(3, 3, 3, 12) };

    static ComboBox Choice(params string[] items)
    {
        var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260,
            BackColor = Theme.Surface, ForeColor = Theme.Text, FlatStyle = FlatStyle.Flat,
            Margin = new Padding(3, 3, 3, 12) };
        c.Items.AddRange(items);
        return c;
    }

    void Clear()
    {
        foreach (var t in new[] { english, khmer, pronunciation, example, notes }) t.Clear();
        part.SelectedIndex = category.SelectedIndex = level.SelectedIndex = 0;
        english.Select();
    }

    void Save()
    {
        string word = english.Text.Trim(), meaning = khmer.Text.Trim();
        if (word.Length == 0 || meaning.Length == 0)
        {
            MessageBox.Show("Enter both the English word and the Khmer meaning.");
            return;
        }
        try
        {
            if ((editId == null || !word.Equals(VocabularyService.Get(editId.Value).English,
                StringComparison.OrdinalIgnoreCase)) && VocabularyService.Exists(word))
            {
                MessageBox.Show($"\"{word}\" is already in your vocabulary.");
                return;
            }
            var entry = new Word(word, meaning, pronunciation.Text.Trim(), part.Text,
                example.Text.Trim(), ((Category)category.SelectedItem!).Id, level.Text, notes.Text.Trim());
            if (editId is long id) VocabularyService.Update(id, entry);
            else VocabularyService.Add(entry);
            MessageBox.Show("Word saved.");
            if (editId == null) Clear(); else done();
        }
        catch (Exception ex)
        {
            MessageBox.Show("The word was not saved: " + ex.Message);
        }
    }
}
