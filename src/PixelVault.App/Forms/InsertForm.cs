namespace PixelVault.App;

public class InsertForm : Form
{
    public InsertForm()
    {
        Text = "PixelVault";
        ClientSize = new Size(800, 550);
        MinimumSize = new Size(640, 450);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 11);
        Button backButton = new Button();
        backButton.Text = "Back";
        backButton.Size = new Size(90, 35);
        backButton.Location = new Point(20, 20);
        backButton.FlatStyle = FlatStyle.Flat;
        backButton.Cursor = Cursors.Hand;
        backButton.Click += (sender, e) =>  Close();
        TableLayoutPanel layout = new TableLayoutPanel();
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(20);
        layout.ColumnCount = 1;
        layout.RowCount = 4;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        Controls.Add(layout);
        FlowLayoutPanel toolbar = new FlowLayoutPanel();
        toolbar.Dock = DockStyle.Fill;
        Button chooseButton = new Button();
        chooseButton.Text = "Choose PNG";
        chooseButton.Size = new Size(130, 35);
        toolbar.Controls.Add(chooseButton);
        toolbar.Controls.Add(backButton);
        PictureBox preview = new PictureBox();
        preview.Dock = DockStyle.Fill;
        preview.BackColor = Color.WhiteSmoke;
        preview.SizeMode = PictureBoxSizeMode.Zoom;
        TextBox message = new TextBox();
        message.Multiline = true;
        message.Dock = DockStyle.Fill;
        message.PlaceholderText = "Enter text...";
        message.ScrollBars = ScrollBars.Vertical;
        Button insertButton = new Button();
        insertButton.Text = "Insert Data";
        insertButton.Dock = DockStyle.Fill;
        insertButton.BackColor = Color.FromArgb(32, 33, 36);
        insertButton.ForeColor = Color.White;
        insertButton.FlatStyle = FlatStyle.Flat;

        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(preview, 0, 1); 
        layout.Controls.Add(message, 0, 2);
        layout.Controls.Add(insertButton, 0, 3);
    }
}