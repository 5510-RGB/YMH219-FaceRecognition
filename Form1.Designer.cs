namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Button btnStartCamera;
        private System.Windows.Forms.Button btnStopCamera;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.GroupBox grpTraining;
        private System.Windows.Forms.Label lblLabelName;
        private System.Windows.Forms.TextBox txtPersonLabel;
        private System.Windows.Forms.Button btnRegisterFace;
        private System.Windows.Forms.Button btnSaveDetected;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.btnStartCamera = new System.Windows.Forms.Button();
            this.btnStopCamera = new System.Windows.Forms.Button();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.grpTraining = new System.Windows.Forms.GroupBox();
            this.lblLabelName = new System.Windows.Forms.Label();
            this.txtPersonLabel = new System.Windows.Forms.TextBox();
            this.btnRegisterFace = new System.Windows.Forms.Button();
            this.btnSaveDetected = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.grpTraining.SuspendLayout();
            this.SuspendLayout();

            // picPreview
            this.picPreview.BackColor = System.Drawing.Color.Black;
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Location = new System.Drawing.Point(15, 15);
            this.picPreview.Size = new System.Drawing.Size(640, 420);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // btnStartCamera
            this.btnStartCamera.BackColor = System.Drawing.Color.SeaGreen;
            this.btnStartCamera.ForeColor = System.Drawing.Color.White;
            this.btnStartCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartCamera.Location = new System.Drawing.Point(670, 15);
            this.btnStartCamera.Size = new System.Drawing.Size(210, 38);
            this.btnStartCamera.Text = "Kamerayı Başlat";
            this.btnStartCamera.Click += new System.EventHandler(this.btnStartCamera_Click);

            // btnStopCamera
            this.btnStopCamera.BackColor = System.Drawing.Color.IndianRed;
            this.btnStopCamera.ForeColor = System.Drawing.Color.White;
            this.btnStopCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopCamera.Enabled = false;
            this.btnStopCamera.Location = new System.Drawing.Point(670, 62);
            this.btnStopCamera.Size = new System.Drawing.Size(210, 38);
            this.btnStopCamera.Text = "Kamerayı Durdur";
            this.btnStopCamera.Click += new System.EventHandler(this.btnStopCamera_Click);

            // btnSelectImage
            this.btnSelectImage.Location = new System.Drawing.Point(670, 115);
            this.btnSelectImage.Size = new System.Drawing.Size(210, 38);
            this.btnSelectImage.Text = "Görüntü Dosyası Seç...";
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);

            // grpTraining
            this.grpTraining.Controls.Add(this.btnRegisterFace);
            this.grpTraining.Controls.Add(this.txtPersonLabel);
            this.grpTraining.Controls.Add(this.lblLabelName);
            this.grpTraining.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpTraining.Location = new System.Drawing.Point(670, 175);
            this.grpTraining.Size = new System.Drawing.Size(210, 145);
            this.grpTraining.Text = "Yerel Örnek Veri Ekleme";

            this.lblLabelName.AutoSize = true;
            this.lblLabelName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblLabelName.Location = new System.Drawing.Point(12, 28);
            this.lblLabelName.Text = "Kişi / Etiket Adı:";

            this.txtPersonLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.txtPersonLabel.Location = new System.Drawing.Point(12, 50);
            this.txtPersonLabel.Size = new System.Drawing.Size(185, 25);
            this.txtPersonLabel.Text = "Mehmet";

            this.btnRegisterFace.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRegisterFace.ForeColor = System.Drawing.Color.White;
            this.btnRegisterFace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterFace.Location = new System.Drawing.Point(12, 88);
            this.btnRegisterFace.Size = new System.Drawing.Size(185, 40);
            this.btnRegisterFace.Text = "Yüzü Örnek Olarak Kaydet";
            this.btnRegisterFace.Click += new System.EventHandler(this.btnRegisterFace_Click);

            // btnSaveDetected
            this.btnSaveDetected.Location = new System.Drawing.Point(670, 340);
            this.btnSaveDetected.Size = new System.Drawing.Size(210, 40);
            this.btnSaveDetected.Text = "Algılanan Yüzleri Kaydet";
            this.btnSaveDetected.Click += new System.EventHandler(this.btnSaveDetected_Click);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblStatus.Location = new System.Drawing.Point(15, 448);
            this.lblStatus.Text = "Durum: Hazır";

            // Form1
            this.ClientSize = new System.Drawing.Size(895, 480);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSaveDetected);
            this.Controls.Add(this.grpTraining);
            this.Controls.Add(this.btnSelectImage);
            this.Controls.Add(this.btnStopCamera);
            this.Controls.Add(this.btnStartCamera);
            this.Controls.Add(this.picPreview);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH 219 - OpenCV Yüz Algılama ve Tanıma";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.grpTraining.ResumeLayout(false);
            this.grpTraining.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
