using ImageMagick;
using System.Diagnostics;
namespace ConvertFile
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string imageExtenstion = "*.heic;*.heif;*.jpg;*.gif;*.jpeg;*.png;*.tiff;";
        private void btnAddFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new();

            //dlg.Filter = "All Files|*.*|HEIC Files|*.heic|HEIF Files|*.heif";
            dlg.Filter = $"All Image File|{imageExtenstion}";
            dlg.Multiselect = true;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lstFiles.Items.AddRange(dlg.FileNames);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dlg = new();

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtOutputFolder.Text = dlg.SelectedPath;
            }
        }
        private void ConvertFile(string sourcePath,
                         string outputFolder,
                         string format)
        {
            using var image = new MagickImage(sourcePath);

            string fileName =
                Path.GetFileNameWithoutExtension(sourcePath);

            string outputPath =
                Path.Combine(outputFolder,
                             $"{fileName}.{format.ToLower()}");

            image.Write(outputPath);
        }
        private async Task ConvertFilesAsync()
        {
            var files = lstFiles.Items
                                .Cast<string>()
                                .ToList();
            
            string convertFormat = string.IsNullOrEmpty(cmbFormat.SelectedItem?.ToString())? "jpg":cmbFormat.SelectedItem.ToString()!;

            string outputFolder =
                txtOutputFolder.Text;

            int completed = 0;

            progressBar.Value = 0;
            progressBar.Maximum = files.Count;

            await Parallel.ForEachAsync(
                files,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism =
                        Environment.ProcessorCount
                },
                async (file, token) =>
                {
                    ConvertFile(file,
                                outputFolder,
                               convertFormat);

                    int current =
                        Interlocked.Increment(
                            ref completed);

                    BeginInvoke(() =>
                    {
                        progressBar.Value = current;

                        lblStatus.Text =
                            $"{current}/{files.Count}";
                    });

                    await Task.CompletedTask;
                });
        }

        private async void btnConvert_Click(object sender, EventArgs e)
        {
            btnConvert.Enabled = false;

            try
            {

                if (lstFiles.Items.Count == 0)
                    throw new Exception("هیچ فایلی برای تبدیل انتخاب نشده است. لطفا فایل های موردنظر خود را انتخاب کنید");
                if (string.IsNullOrEmpty(txtOutputFolder.Text) || !Directory.Exists(txtOutputFolder.Text))
                    throw new Exception("مسیر فایل های خروجی به درستی انتخاب نشده است. لطفا مسیر مناسب را انتخاب کنید");
                progressBar.Visible = true;
                lblStatus.Visible = true;
                await ConvertFilesAsync();

                MessageBox.Show(
                    "تبدیل همه فایل ها انجام شد", "رخداد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start(new ProcessStartInfo()
                {
                    FileName = txtOutputFolder.Text,
                    UseShellExecute=true
                });
                lstFiles.Items.Clear();
                txtOutputFolder.Clear();
                btnAddFiles.Focus();
                lblStatus.Text = "0/0";
                lblStatus.Visible = false;
                progressBar.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "رخداد خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
              
            }
            finally
            {
                btnConvert.Enabled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFormat.SelectedIndex = 0;
        }
    }
}
