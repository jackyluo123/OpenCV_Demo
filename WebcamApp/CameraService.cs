using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using OpenCvSharp;

namespace WebcamApp
{
    public class CameraService
    {
        // video feed, not in bitmaps
        private VideoCapture _webcam;

        private bool _stopReading;


        public event EventHandler<FrameEventArgs>? FrameRead;

        public void OpenCamera()
        {
            _webcam = new VideoCapture(0);

            if (!_webcam.IsOpened())
            {
                throw new Exception("Could not open webcam");
            }

            _stopReading = false;

            Task.Run(() =>
            {
                using (Mat frame = new Mat())
                {
                    while (!_stopReading)
                    {
                        _webcam.Read(frame);

                        if (!frame.Empty())
                            FrameRead?.Invoke(this, new FrameEventArgs(frame));
                    }
                }
            });
        }

        public void StopCamera()
        {
            _stopReading = true;
            if (_webcam != null)
            {
                _webcam.Release();
                _webcam.Dispose();
            }
            _webcam = null;
        }
    }

    public class FrameEventArgs : EventArgs
    {
        public Mat Frame { get; }
        public FrameEventArgs(Mat frame)
        {
            Frame = frame;
        }
    }
}
