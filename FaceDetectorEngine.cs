using System;
using System.IO;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    public class FaceDetectorEngine : IDisposable
    {
        private readonly CascadeClassifier _faceCascade;
        private readonly FaceRecognizerService _recognizer;

        public FaceDetectorEngine(string cascadeFilePath, FaceRecognizerService recognizer)
        {
            if (!File.Exists(cascadeFilePath))
            {
                throw new FileNotFoundException($"Yüz algılama model dosyası bulunamadı: {cascadeFilePath}");
            }

            _faceCascade = new CascadeClassifier(cascadeFilePath);
            if (_faceCascade.Empty())
            {
                throw new InvalidOperationException("Haar Cascade model dosyası yüklenemedi.");
            }

            _recognizer = recognizer;
        }

        public Rect[] DetectFaces(Mat frame, out Mat grayFrame)
        {
            grayFrame = new Mat();
            Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(grayFrame, grayFrame);

            return _faceCascade.DetectMultiScale(
                image: grayFrame,
                scaleFactor: 1.1,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new Size(60, 60));
        }

        public int ProcessAndAnnotate(Mat frame)
        {
            Rect[] faces = DetectFaces(frame, out Mat grayFrame);
            using (grayFrame)
            {
                foreach (var faceRect in faces)
                {
                    using (Mat faceRoi = new Mat(grayFrame, faceRect))
                    {
                        var (label, confidence) = _recognizer.Predict(faceRoi);
                        Scalar boxColor = label == "Taninmayan Yuz" || label == "Veri Seti Bos"
                            ? Scalar.OrangeRed
                            : Scalar.LimeGreen;

                        Cv2.Rectangle(frame, faceRect, boxColor, 2);

                        string caption = confidence > 0
                            ? $"{label} (%{confidence:F1})"
                            : label;

                        int textY = Math.Max(20, faceRect.Y - 8);
                        Cv2.PutText(frame, caption, new Point(faceRect.X, textY),
                            HersheyFonts.HersheySimplex, 0.6, boxColor, 2);
                    }
                }
            }
            return faces.Length;
        }

        public void Dispose()
        {
            _faceCascade?.Dispose();
        }
    }
}
