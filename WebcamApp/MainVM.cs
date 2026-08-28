using OpenCvSharp.WpfExtensions;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Input;

namespace WebcamApp
{
    public class MainVM : INotifyPropertyChanged
    {

        // may be pre or post processing frame
        public BitmapSource? CurrentFrame { get { return _currentFrame; } set { _currentFrame = value; OnPropertyChanged(); } }
        private BitmapSource? _currentFrame;

        public double FPS { get { return _fps; } set { _fps = value; OnPropertyChanged(); } }
        private double _fps;

        public double AreaFilter { get { return _visionProcessor.AreaFilter; } set { _visionProcessor.AreaFilter = value; OnPropertyChanged();  } }

        private readonly CameraService _camera;
        private readonly VisionService _visionProcessor;

        public MainVM()
        {
            _camera = new CameraService();
            _camera.FrameRead += Camera_FrameRead;
            _camera.OpenCamera();
            _visionProcessor = new VisionService();
            _visionProcessor.FPSChanged += VisionProcessor_FPSChanged;
            FPS = 0;
        }

        private void VisionProcessor_FPSChanged(object? sender, double e)
        {
            FPS = Math.Round((double)e, 2);
        }

        private void Camera_FrameRead(object? sender, FrameEventArgs args)
        {
            // send frame to vision processing
            Mat newFrame = _visionProcessor.ProcessFrame(args.Frame);

            var bitmap = BitmapSourceConverter.ToBitmapSource(newFrame);

            bitmap.Freeze();

            Application.Current.Dispatcher.Invoke(() =>
            {
                CurrentFrame = bitmap;
            });
        }

        public ICommand StopCameraCommand => new RelayCommand(StopCamera);
        public void StopCamera()
        {
            _camera.StopCamera();
        }

        public ICommand StartCameraCommand => new RelayCommand(StartCamera);
        public void StartCamera()
        {
            _camera.OpenCamera();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    
}
