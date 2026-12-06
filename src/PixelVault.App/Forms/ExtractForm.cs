using PixelVault.Core.Steganography;
using PixelVault.Core.Payloads;
using System.Text;

namespace PixelVault.App;

public class ExtractForm : Form
{
    public ExtractForm()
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
        backButton.Click += (sender, e) => Close();
        TableLayoutPanel layout = new TableLayoutPanel();
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(20);
        layout.ColumnCount = 1;
        layout.RowCount = 4;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        Controls.Add(layout);
        FlowLayoutPanel toolbar = new FlowLayoutPanel();
        toolbar.Dock = DockStyle.Fill;
        Controls.Add(toolbar);
        Button chooseButton = new Button();
        chooseButton.Text = "Choose PNG";
        chooseButton.Size = new Size(130, 35);
        toolbar.Controls.Add(chooseButton);
        toolbar.Controls.Add(backButton);
        Payload? extractedPayload = null;
        Button saveButton = new Button();
        saveButton.Text = "Save File";
        saveButton.Size = new Size(130, 35);
        saveButton.Cursor = Cursors.Hand;
        toolbar.Controls.Add(saveButton);

        PictureBox preview = new PictureBox();
        preview.Dock = DockStyle.Fill;
        preview.BackColor = Color.WhiteSmoke;
        preview.SizeMode = PictureBoxSizeMode.Zoom;
        TextBox result = new TextBox();
        result.MaxLength = 0;
        result.Multiline = true;
        result.Dock = DockStyle.Fill;
        result.ReadOnly = true;
        result.ScrollBars = ScrollBars.Vertical;
        result.PlaceholderText = "Extracted text...";
        Button extractButton = new Button();
        extractButton.Text = "Extract Data";
        extractButton.Dock = DockStyle.Fill;
        extractButton.BackColor = Color.FromArgb(32, 33, 36);
        extractButton.ForeColor = Color.White;
        extractButton.FlatStyle = FlatStyle.Flat;
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(preview, 0, 1);
        layout.Controls.Add(result, 0, 2);
        layout.Controls.Add(extractButton, 0, 3);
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
        extractButton.Click += (sender, e) =>
        {
            extractedPayload = null;
            saveButton.Enabled = false;
            result.Clear();
            if (preview.Image is not Bitmap bitmap)
            {
                MessageBox.Show("Please select a PNG image first.");
                return;
            }
            try
            {
                byte[] rgb = ImageConverter.GetRgb(bitmap);
                extractedPayload = PayloadSteganography.ExtractPayload(rgb);
                result.Text = $"File Name: {extractedPayload.FileName}\r\nType: {extractedPayload.Type}\r\nData Size: {extractedPayload.Data.Length} bytes";
                if (extractedPayload.Type == PayloadType.Text)
                {
                    result.AppendText("\r\n\r\n");
                    result.AppendText(Encoding.UTF8.GetString(extractedPayload.Data));
                }
                saveButton.Enabled = true;
            }
            catch (Exception ex)
            {
                extractedPayload = null;
                result.Clear();
                MessageBox.Show($"Failed to extract payload: {ex.Message}");
            }


        };
        saveButton.Click += (sender, e) =>
        {
            if (extractedPayload == null)
            {
                MessageBox.Show("No payload to save. Please extract data first.");
                return;
            }
            try{
            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Save Extracted File";
            dialog.Filter = "All Files|*.*";
            dialog.FileName = Path.GetFileName(extractedPayload.FileName);
            dialog.AddExtension = false;
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                File.WriteAllBytes(dialog.FileName, extractedPayload.Data);
                MessageBox.Show("File saved successfully!");
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save file: {ex.Message}");
            }
        };


    }
}