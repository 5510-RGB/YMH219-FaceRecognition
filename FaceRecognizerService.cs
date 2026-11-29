using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    public class FaceSample
    {
        public string Label { get; set; }
        public Mat Histogram { get; set; }
    }

    public class FaceRecognizerService : IDisposable
    {
        private readonly string _datasetDir = "dataset";
        private readonly List<FaceSample> _samples = new List<FaceSample>();

        public int SampleCount => _samples.Count;

        public FaceRecognizerService()
        {
            Directory.CreateDirectory(_datasetDir);
            LoadDataset();
        }

        public void LoadDataset()
        {
            foreach (var sample in _samples)
            {
                sample.Histogram?.Dispose();
            }
            _samples.Clear();

            if (!Directory.Exists(_datasetDir)) return;

            foreach (var labelDir in Directory.GetDirectories(_datasetDir))
            {
                string label = Path.GetFileName(labelDir);
                foreach (var imgPath in Directory.GetFiles(labelDir, "*.png"))
                {
                    using (Mat img = Cv2.ImRead(imgPath, ImreadModes.Grayscale))
                    {
                        if (!img.Empty())
                        {
                            _samples.Add(new FaceSample
                            {
                                Label = label,
                                Histogram = ComputeNormalizedHistogram(img)
                            });
                        }
                    }
                }
            }
        }

        public void AddSample(string label, Mat faceGrayCropped)
        {
            if (string.IsNullOrWhiteSpace(label))
                throw new ArgumentException("Etiket adı boş bırakılamaz.");

            string safeLabel = string.Join("_", label.Trim().Split(Path.GetInvalidFileNameChars()));
            string labelFolder = Path.Combine(_datasetDir, safeLabel);
            Directory.CreateDirectory(labelFolder);

            using (Mat resized = new Mat())
            {
                Cv2.Resize(faceGrayCropped, resized, new Size(100, 100));
                string filePath = Path.Combine(labelFolder, $"sample_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
                Cv2.ImWrite(filePath, resized);

                _samples.Add(new FaceSample
                {
                    Label = safeLabel,
                    Histogram = ComputeNormalizedHistogram(resized)
                });
            }
        }

        public (string Label, double Confidence) Predict(Mat faceGrayCropped)
        {
            if (_samples.Count == 0)
            {
                return ("Veri Seti Bos", 0.0);
            }

            using (Mat resized = new Mat())
            {
                Cv2.Resize(faceGrayCropped, resized, new Size(100, 100));
                using (Mat targetHist = ComputeNormalizedHistogram(resized))
                {
                    string bestLabel = "Bilinmiyor";
                    double bestScore = -1.0;

                    foreach (var sample in _samples)
                    {
                        double score = Cv2.CompareHist(targetHist, sample.Histogram, HistCompMethods.Correl);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestLabel = sample.Label;
                        }
                    }

                    double confidencePercent = Math.Max(0, Math.Min(100, bestScore * 100.0));
                    if (confidencePercent < 55.0)
                    {
                        return ("Taninmayan Yuz", confidencePercent);
                    }

                    return (bestLabel, confidencePercent);
                }
            }
        }

        private Mat ComputeNormalizedHistogram(Mat grayImg)
        {
            Mat hist = new Mat();
            int[] histSize = { 64 };
            Rangef[] ranges = { new Rangef(0, 256) };
            Cv2.CalcHist(new[] { grayImg }, new[] { 0 }, null, hist, 1, histSize, ranges);
            Cv2.Normalize(hist, hist, 0, 1, NormTypes.MinMax);
            return hist;
        }

        public void Dispose()
        {
            foreach (var sample in _samples)
            {
                sample.Histogram?.Dispose();
            }
            _samples.Clear();
        }
    }
}
