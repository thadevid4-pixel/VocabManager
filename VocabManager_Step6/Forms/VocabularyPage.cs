using VocabManager.Helpers;
using VocabManager.Models;
using VocabManager.Services;
namespace VocabManager.Forms;

public class VocabularyPage : UserControl
{
    readonly TextBox search = new() { Width = 220, PlaceholderText = "Search English or Khmer", Font = Theme.Khmer(11) };
    readonly ComboBox category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 },
        level = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    readonly DataGridView grid = Theme.Grid("Id", "English", "Khmer", "Category", "Level", "Status");

    public VocabularyPage()
    {
        category.DisplayMember = "Name";
        category.Items.Add(new Category(0, "All categories"));
        category.Items.AddRange(VocabularyService.Categories().ToArray<object>());
        level.Items.AddRange(["All levels", "Easy", "Medium", "Hard"]);
        category.SelectedIndex = level.SelectedIndex = 0;
        grid.Columns[0].Visible = false;
        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 4 || e.Graphics == null || e.Value is not string value) return;
            e.PaintBackground(e.CellBounds, true);
            var color = value is "Easy" or "Learned" ? Color.FromArgb(16, 140, 95)
                : value is "Hard" ? Color.FromArgb(205, 50, 75)
                : value is "New" ? Theme.Accent : Color.FromArgb(200, 110, 15);
            var badge = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + 8, Math.Min(96, e.CellBounds.Width - 12), e.CellBounds.Height - 16);
            using var fill = new SolidBrush(color);
            e.Graphics.FillRectangle(fill, badge);
            TextRenderer.DrawText(e.Graphics, value, Theme.Ui(9, true), badge, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        };
        foreach (var combo in new[] { category, level })
        {
            combo.FlatStyle = FlatStyle.Flat;
            combo.BackColor = Theme.Field;
            combo.ForeColor = Theme.Text;
            combo.Font = Theme.Ui(11);
            combo.Margin = new Padding(6, 8, 6, 8);
        }
        search.BorderStyle = BorderStyle.None;
        search.BackColor = Theme.Field;
        search.ForeColor = Theme.Text;

        var view = new IconButton("\uE7B3", "Details", Theme.Surface) { Width = 110 };
        var edit = new IconButton("\uE70F", "Edit", Theme.Accent) { Width = 100 };
        var delete = new IconButton("\uE74D", "Delete", Color.FromArgb(215, 50, 75)) { Width = 110 };
        view.Click += (_, _) => Run(id =>
        {
            var w = VocabularyService.Get(id);
            MessageBox.Show($"{w.English}  {w.Pronunciation}\n{w.PartOfSpeech}, {w.Difficulty}\n\n" +
                $"Meaning: {w.Khmer}\nExample: {w.Example}\nNotes: {w.Notes}", "Word details");
        });
        edit.Click += (_, _) => Run(Edit);
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Run(Edit); };
        delete.Click += (_, _) => Run(id =>
        {
            if (MessageBox.Show("Delete this word and its study history?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            VocabularyService.Delete(id);
            Reload();
        });

        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        bar.Controls.AddRange([category, level, view, edit, delete]);
        var box = new Panel { Size = new Size(260, 42), BackColor = Theme.Field, Padding = new Padding(12, 9, 12, 4) };
        search.Dock = DockStyle.Fill;
        box.Controls.Add(search);
        Theme.Round(box);
        bar.Controls.Add(box);
        bar.Controls.SetChildIndex(box, 0);
        Controls.Add(Theme.Card(Theme.Surface, grid));
        Controls.Add(bar);
        search.TextChanged += (_, _) => Reload();
        category.SelectedIndexChanged += (_, _) => Reload();
        level.SelectedIndexChanged += (_, _) => Reload();
        Reload();
    }

    void Reload()
    {
        grid.Rows.Clear();
        foreach (var row in VocabularyService.Search(search.Text.Trim(), ((Category)category.SelectedItem!).Id,
            level.SelectedIndex == 0 ? "" : level.Text)) grid.Rows.Add(row);
    }

    void Run(Action<long> action)
    {
        if (grid.CurrentRow == null) { MessageBox.Show("Select a word first."); return; }
        try { action((long)grid.CurrentRow.Cells[0].Value!); }
        catch (Exception ex) { MessageBox.Show("The action failed: " + ex.Message); }
    }

    void Edit(long id)
    {
        using var dialog = new Form { Text = "Edit word", Size = new Size(900, 600), BackColor = Theme.Back,
            Padding = new Padding(16), StartPosition = FormStartPosition.CenterParent };
        dialog.Controls.Add(new AddWordPage(dialog.Close, id) { Dock = DockStyle.Fill });
        dialog.ShowDialog(this);
        Reload();
    }
}
