using System.Text;
using PixelVault.Core.Steganography;
using System.Drawing.Imaging;
using PixelVault.Core.Payloads;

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
        string? selectedFilePath = null;
        Button chooseFileButton = new Button();
        chooseFileButton.Text = "Choose File";
        chooseFileButton.Size = new Size(130, 35);
        chooseFileButton.Cursor = Cursors.Hand;
        Label fileLabel = new Label();
        fileLabel.Text = "No file selected";
        fileLabel.Size = new Size(180, 35);
        fileLabel.TextAlign = ContentAlignment.MiddleLeft;
        fileLabel.AutoEllipsis = true;
        toolbar.Controls.Add(chooseFileButton);
        toolbar.Controls.Add(fileLabel);
        chooseFileButton.Click += (sender, e) =>
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select a file";
            dialog.Filter = "All Files|*.*";
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                selectedFilePath = dialog.FileName;
                fileLabel.Text = Path.GetFileName(selectedFilePath);
            }
        }; 
        PictureBox preview = new PictureBox();
        preview.Dock = DockStyle.Fill;
        preview.BackColor = Color.WhiteSmoke;
        preview.SizeMode = PictureBoxSizeMode.Zoom;
        TextBox message = new TextBox();
        message.MaxLength = 0;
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
                chooseButton.Click += (sender, e) =>
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select a PNG file";
            dialog.Filter = "PNG Files|*.png";
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            try
            {
                using Image image = Image.FromFile(dialog.FileName);
                Bitmap bitmap = new Bitmap(image);
                preview.Image?.Dispose();
                preview.Image = bitmap;
                long capacity = CapacityCalculator.GetCapacity(bitmap.Width, bitmap.Height);
                Text = $"PixelVault - Capacity: {capacity} bytes";
            }
            catch (Exception)
            {
                MessageBox.Show("Couldn't load the image");
            }
        };
        FormClosed += (sender, e) =>
        {
            preview.Image?.Dispose();
        };

        insertButton.Click += (sender, e) =>
        {
            if (preview.Image is not Bitmap bitmap)
            {
                MessageBox.Show("Please select a PNG image first.");
                return;
            }
            if (selectedFilePath == null && string.IsNullOrEmpty(message.Text)) 
            {
                MessageBox.Show("Please select a file or enter a message.");
                return;
            }
            try
            {
             Payload payload;
             if (selectedFilePath != null)
                {
                    payload = PayloadFactory.FromFile(selectedFilePath);
                }
                else
                {
                    payload = PayloadFactory.FromText(message.Text);
                }   
                byte[] rgb = ImageConverter.GetRgb(bitmap);
                PayloadSteganography.InsertPayload(payload, rgb);
                using Bitmap output = ImageConverter.CreateBitmap(rgb, bitmap.Width, bitmap.Height);
                using SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "PNG Files|*.png";
                dialog.FileName = "PixelVault.png";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    output.Save(dialog.FileName, ImageFormat.Png);
                    MessageBox.Show("Data inserted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }


        };
    }
}