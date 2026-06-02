using ConvertFile.Properties;

namespace ConvertFile
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAddFiles = new Button();
            btnConvert = new Button();
            btnBrowse = new Button();
            lstFiles = new ListBox();
            txtOutputFolder = new TextBox();
            cmbFormat = new ComboBox();
            label1 = new Label();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnAddFiles
            // 
            btnAddFiles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddFiles.Image = Resources.icons8_add_32;
            btnAddFiles.Location = new Point(12, 4);
            btnAddFiles.Name = "btnAddFiles";
            btnAddFiles.Size = new Size(241, 45);
            btnAddFiles.TabIndex = 0;
            btnAddFiles.Text = "اضافه کردن فایلها";
            btnAddFiles.TextAlign = ContentAlignment.MiddleLeft;
            btnAddFiles.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddFiles.UseVisualStyleBackColor = true;
            btnAddFiles.Click += btnAddFiles_Click;
            // 
            // btnConvert
            // 
            btnConvert.Image = Resources.icons8_start_32;
            btnConvert.Location = new Point(406, 606);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(232, 45);
            btnConvert.TabIndex = 1;
            btnConvert.Text = "شروع فرآیند تبدیل";
            btnConvert.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBrowse.Image = Resources.icons8_output_32;
            btnBrowse.Location = new Point(437, 545);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(201, 45);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "انتخاب مکان ذخیره";
            btnBrowse.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lstFiles
            // 
            lstFiles.BackColor = SystemColors.Info;
            lstFiles.ForeColor = Color.Blue;
            lstFiles.FormattingEnabled = true;
            lstFiles.Location = new Point(12, 55);
            lstFiles.Name = "lstFiles";
            lstFiles.RightToLeft = RightToLeft.No;
            lstFiles.Size = new Size(626, 484);
            lstFiles.TabIndex = 4;
            // 
            // txtOutputFolder
            // 
            txtOutputFolder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtOutputFolder.Location = new Point(13, 554);
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.ReadOnly = true;
            txtOutputFolder.RightToLeft = RightToLeft.Yes;
            txtOutputFolder.Size = new Size(418, 27);
            txtOutputFolder.TabIndex = 5;
            txtOutputFolder.TextAlign = HorizontalAlignment.Right;
            // 
            // cmbFormat
            // 
            cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbFormat.FormattingEnabled = true;
            cmbFormat.Items.AddRange(new object[] { "Jpg", "Png", "Bmp", "Webp" });
            cmbFormat.Location = new Point(112, 613);
            cmbFormat.Name = "cmbFormat";
            cmbFormat.Size = new Size(290, 31);
            cmbFormat.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 618);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 7;
            label1.Text = "فرمت خروجی";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 679);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(626, 13);
            progressBar.TabIndex = 8;
            progressBar.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("B Titr", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblStatus.ForeColor = Color.FromArgb(192, 0, 192);
            lblStatus.Location = new Point(309, 649);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(19, 26);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "0";
            lblStatus.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("B Mitra", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(488, 6);
            label2.Name = "label2";
            label2.Size = new Size(150, 26);
            label2.TabIndex = 10;
            label2.Text = "طراحی :  سعید شریعتی";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 697);
            Controls.Add(label2);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(label1);
            Controls.Add(cmbFormat);
            Controls.Add(txtOutputFolder);
            Controls.Add(lstFiles);
            Controls.Add(btnBrowse);
            Controls.Add(btnConvert);
            Controls.Add(btnAddFiles);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            MaximizeBox = false;
            MaximumSize = new Size(668, 744);
            MinimizeBox = false;
            MinimumSize = new Size(668, 744);
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تبدیل فایل";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddFiles;
        private Button btnConvert;
        private Button btnBrowse;
        private ListBox lstFiles;
        private TextBox txtOutputFolder;
        private ComboBox cmbFormat;
        private Label label1;
        private ProgressBar progressBar;
        private Label lblStatus;
        private Label label2;
    }
}
