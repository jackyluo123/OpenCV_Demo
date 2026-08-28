using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using OpenCvSharp;

namespace WebcamApp
{
    public class VisionService
    {
        public event EventHandler<double>? FPSChanged;
        private int _counter;
        private Stopwatch _stopwatch;
        private double? _fps;

        // settings 
        public double AreaFilter { get; set; }
        public bool RedScale { get; set; }
        public bool BinaryFilter { get; set; }
        public bool DisplayRects { get; set; }
        public bool GaussianBlur { get; set; }

        public VisionService() 
        {
            _counter = 0;
            _stopwatch = new Stopwatch();
            _stopwatch.Start();

            RedScale = true;
            BinaryFilter = true;
            DisplayRects = true;
            GaussianBlur = false;
            AreaFilter = 1000;
        }

        public Mat ProcessFrame(Mat frame)
        {
            Mat newFrame = frame.Clone();

            // apply gaussian blur
            Mat blur = new Mat();
            if (GaussianBlur)
            {
                Cv2.GaussianBlur(frame, blur, new Size(7, 7), 0);
            }
            else
                blur = frame.Clone();

            // apply colour filter
            Mat red = new Mat();
            Mat mask1 = new Mat();
            Mat mask2 = new Mat();
            Mat mask = new Mat();
            if (RedScale)
            {
                Cv2.CvtColor(blur, red, ColorConversionCodes.BGR2HSV);
                Cv2.InRange(red, new Scalar(170, 50, 100), new Scalar(179, 255, 255), mask1);
                Cv2.InRange(red, new Scalar(0, 75, 50), new Scalar(10, 255, 255), mask2);
                Cv2.BitwiseOr(mask1, mask2, mask);
            }
            else
                // turn into gray scale
                Cv2.CvtColor(blur, mask, ColorConversionCodes.BGR2GRAY);

            //assign numbers to pixels
            Mat binary = new Mat();
            if (BinaryFilter)
                Cv2.Threshold(mask, binary, 50, 255, ThresholdTypes.Binary);
            else
                binary = mask;

            Point[][] contours;
            HierarchyIndex[] hierarchy;

            Cv2.FindContours(
                binary,
                out contours,
                out hierarchy,
                RetrievalModes.External,
                ContourApproximationModes.ApproxSimple);

            Mat display = new Mat();
            display = frame.Clone();

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);

                if (area < AreaFilter)
                    continue;

                RotatedRect bounds = Cv2.MinAreaRect(contour);
                Point2f[] corners = bounds.Points();
                if (DisplayRects)
                {
                    for (int i = 0; i < corners.Length; i++)
                    {
                        Cv2.Line(display, (Point)corners[i], (Point)corners[(i + 1) % 4], Scalar.Green, 2);
                    }
                }
            }

            _counter++;
            if (_stopwatch.ElapsedMilliseconds >= 1000)
            {
                _fps = _counter / _stopwatch.Elapsed.TotalSeconds;

                _counter = 0;
                _stopwatch.Restart();

                FPSChanged?.Invoke(this, _fps.Value);
            }

            return display;
        }
    }
}
