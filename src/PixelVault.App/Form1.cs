namespace PixelVault.App;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        Text = "PixelVault";
        ClientSize = new Size(800, 550);
        MinimumSize = new Size(640, 450);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 11);
        Label title = new Label();
        title.Text = "PixelVault";
        title.Font = new Font("Segoe UI", 32, FontStyle.Bold);
        title.AutoSize = false;
        title.Size = new Size(600, 70);
        title.Location = new Point(100, 100);
        title.TextAlign = ContentAlignment.MiddleCenter;
        Controls.Add(title);
        Button insertButton = new Button();
        insertButton.Text = "Insert Data";
        insertButton.Size = new Size(260, 100);
        insertButton.Location = new Point(120, 240);
        insertButton.BackColor = Color.FromArgb(32, 33, 36);
        insertButton.ForeColor = Color.White;
        insertButton.FlatStyle = FlatStyle.Flat;
        insertButton.FlatAppearance.BorderSize = 0;
        insertButton.Font = new Font("Segoe UI", 16);
        insertButton.Cursor = Cursors.Hand;
        Controls.Add(insertButton);
        Button extractButton = new Button();
        extractButton.Text = "Extract Data";
        extractButton.Size = new Size(260, 100);
        extractButton.Location = new Point(420, 240);
        extractButton.BackColor = Color.FromArgb(32, 33, 36);
        extractButton.ForeColor = Color.White;
        extractButton.FlatStyle = FlatStyle.Flat;
        extractButton.FlatAppearance.BorderSize = 0;
        extractButton.Font = new Font("Segoe UI", 16);
        extractButton.Cursor = Cursors.Hand;
        Controls.Add(extractButton);
        void CenterControls()
        {
            int gap = 40;
            int totalWidth = insertButton.Width + extractButton.Width + gap;
            int startX = (ClientSize.Width - totalWidth) / 2;
            int StartY = (ClientSize.Height - insertButton.Height - 220) / 2;
            title.Width = ClientSize.Width;
            title.Location = new Point(0, StartY);
            insertButton.Location = new Point(startX, StartY + 120);
            extractButton.Location = new Point(startX + insertButton.Width + gap, StartY + 120);
        }
        CenterControls();
        ClientSizeChanged += (sender, e) => CenterControls();
        insertButton.Click += (sender, e) =>
        {
            InsertForm insertForm = new InsertForm();
            insertForm.ShowDialog(this);
        };
        extractButton.Click += (sender, e) =>
        {
            ExtractForm extractForm = new ExtractForm();
            extractForm.ShowDialog(this);
        };

    }
}
