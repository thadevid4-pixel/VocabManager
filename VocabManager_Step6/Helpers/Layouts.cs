namespace VocabManager.Helpers;

public static partial class Theme
{
    public static TableLayoutPanel Columns(int count)
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = count, RowCount = 1 };
        for (int i = 0; i < count; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / count));
        return t;
    }

    public static DataGridView Grid(params string[] columns)
    {
        var g = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false, RowHeadersVisible = false, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Surface,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, EnableHeadersVisualStyles = false,
            BorderStyle = BorderStyle.None, Font = Khmer(11) };
        g.DefaultCellStyle.BackColor = g.ColumnHeadersDefaultCellStyle.BackColor = Surface;
        g.DefaultCellStyle.ForeColor = g.ColumnHeadersDefaultCellStyle.ForeColor = Text;
        g.RowTemplate.Height = 42;
        g.ColumnHeadersHeight = 44;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersDefaultCellStyle.BackColor = g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Field;
        g.ColumnHeadersDefaultCellStyle.Font = Ui(10, true);
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Field;
        g.AlternatingRowsDefaultCellStyle.BackColor = Light ? Color.FromArgb(244, 247, 253) : Color.FromArgb(25, 40, 78);
        g.DefaultCellStyle.SelectionBackColor = Accent;
        g.DefaultCellStyle.SelectionForeColor = Color.White;
        foreach (var name in columns) g.Columns.Add(name, name);
        return g;
    }
}
