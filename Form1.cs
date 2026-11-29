using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private FaceRecognizerService _recognizerService;
        private FaceDetectorEngine _detectorEngine;
        private VideoCapture _capture;
        private Timer _cameraTimer;
        private Mat _currentRawFrame;

        public Form1()
        {
            InitializeComponent();
            InitializeEngine();
        }

        private void InitializeEngine()
        {
            try
            {
                _recognizerService = new FaceRecognizerService();
                string cascadePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");
                _detectorEngine = new FaceDetectorEngine(cascadePath, _recognizerService);

                _cameraTimer = new Timer { Interval = 33 }; // ~30 FPS
                _cameraTimer.Tick += CameraTimer_Tick;

                lblStatus.Text = $"Durum: Model yüklendi | Kayıtlı örnek sayısı: {_recognizerService.SampleCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Başlatma Hatası:\n{ex.Message}", "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnStartCamera.Enabled = false;
                btnSelectImage.Enabled = false;
            }
        }

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            try
            {
                _capture = new VideoCapture(0);
                if (!_capture.IsOpened())
                {
                    _capture.Dispose();
                    _capture = null;
                    throw new InvalidOperationException("Kamera açılamadı. Bağlı bir web kamerası olduğundan emin olun.");
                }

                _cameraTimer.Start();
                btnStartCamera.Enabled = false;
                btnStopCamera.Enabled = true;
                lblStatus.Text = "Durum: Kamera aktif - Gerçek zamanlı yüz algılama çalışıyor...";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            StopCamera();
            lblStatus.Text = "Durum: Kamera durduruldu.";
        }

        private void StopCamera()
        {
            _cameraTimer?.Stop();
            if (_capture != null)
            {
                _capture.Release();
                _capture.Dispose();
                _capture = null;
            }
            btnStartCamera.Enabled = true;
            btnStopCamera.Enabled = false;
        }

        private void CameraTimer_Tick(object sender, EventArgs e)
        {
            if (_capture == null || !_capture.IsOpened()) return;

            using (Mat frame = new Mat())
            {
                if (_capture.Read(frame) && !frame.Empty())
                {
                    ProcessFrame(frame);
                }
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            StopCamera();

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Mat img = Cv2.ImRead(ofd.FileName))
                        {
                            if (img.Empty())
                                throw new InvalidOperationException("Seçilen görüntü dosyası okunamadı.");

                            int faceCount = ProcessFrame(img);
                            lblStatus.Text = $"Durum: Görüntü işlendi | Algılanan yüz sayısı: {faceCount}";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Görüntü işleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private int ProcessFrame(Mat sourceFrame)
        {
            _currentRawFrame?.Dispose();
            _currentRawFrame = sourceFrame.Clone();

            using (Mat displayFrame = sourceFrame.Clone())
            {
                int count = _detectorEngine.ProcessAndAnnotate(displayFrame);
                Bitmap bmp = BitmapConverter.ToBitmap(displayFrame);

                var oldImg = picPreview.Image;
                picPreview.Image = bmp;
                oldImg?.Dispose();

                return count;
            }
        }

        private void btnRegisterFace_Click(object sender, EventArgs e)
        {
            if (_currentRawFrame == null || _currentRawFrame.Empty())
            {
                MessageBox.Show("Önce kamera açın veya bir görüntü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Rect[] faces = _detectorEngine.DetectFaces(_currentRawFrame, out Mat grayFrame);
                using (grayFrame)
                {
                    if (faces.Length == 0)
                    {
                        MessageBox.Show("Karede kaydedilecek yüz algılanamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (Mat faceRoi = new Mat(grayFrame, faces[0]))
                    {
                        _recognizerService.AddSample(txtPersonLabel.Text, faceRoi);
                    }
                }

                ProcessFrame(_currentRawFrame);
                lblStatus.Text = $"Durum: '{txtPersonLabel.Text}' etiketi eklendi | Toplam örnek: {_recognizerService.SampleCount}";
                MessageBox.Show("Yüz örneği yerel veri kümesine kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSaveDetected_Click(object sender, EventArgs e)
        {
            if (_currentRawFrame == null || _currentRawFrame.Empty())
            {
                MessageBox.Show("İşlenecek aktif görüntü bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Rect[] faces = _detectorEngine.DetectFaces(_currentRawFrame, out Mat grayFrame);
            grayFrame.Dispose();

            if (faces.Length == 0)
            {
                MessageBox.Show("Karede yüz bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string outDir = "detected_faces";
            Directory.CreateDirectory(outDir);

            for (int i = 0; i < faces.Length; i++)
            {
                using (Mat cropped = new Mat(_currentRawFrame, faces[i]))
                {
                    string filePath = Path.Combine(outDir, $"face_{DateTime.Now:yyyyMMdd_HHmmss}_{i + 1}.png");
                    Cv2.ImWrite(filePath, cropped);
                }
            }

            MessageBox.Show($"{faces.Length} adet yüz '{outDir}/' klasörüne kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
            _currentRawFrame?.Dispose();
            _detectorEngine?.Dispose();
            _recognizerService?.Dispose();
        }
    }
}
