namespace Bai5_2;
internal static class Ui
{
    public static readonly Color Blue = Color.FromArgb(30, 83, 155);
    public static void Setup(Form form, string title, int width, int height)
    {
        form.Text = title;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ClientSize = new Size(width, height);
        form.MinimumSize = new Size(width, height);
        form.Font = new Font("Segoe UI", 10F);
        form.BackColor = Color.FromArgb(239, 244, 250);
        form.AutoScaleMode = AutoScaleMode.Font;
    }
    public static Label Header(string text) => new Label
    { Text = text, Dock = DockStyle.Top, Height = 58, BackColor = Blue,
       ForeColor = Color.White, Font = new Font("Segoe UI", 16F, FontStyle.Bold),
       TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(18, 0, 0, 0) };
    public static Button Button(string name, string text, EventHandler handler)
    {
        var b = new Button { Name = name, Text = text, AutoSize = true,
            MinimumSize = new Size(96, 38), FlatStyle = FlatStyle.Flat,
            BackColor = Blue, ForeColor = Color.White, Margin = new Padding(5) };
        b.FlatAppearance.BorderSize = 0;
        b.Click += handler;
        return b;
    }
    public static TableLayoutPanel Fields(int rows) 
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2,
            RowCount = rows, Padding = new Padding(12), AutoScroll = true };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for(int i = 0; i < rows; i++) t.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        return t;
    }
    public static void Row(TableLayoutPanel table, int row, string label, Control input)
    {
        table.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(3, 5, 20, 5);
        table.Controls.Add(input, 1, row);
    }
}
