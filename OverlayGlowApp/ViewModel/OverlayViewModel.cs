using OverlayGlowApp.LegacyCode;
using System;
using System.Windows.Threading;

namespace OverlayGlowApp
{
    public class OverlayViewModel : MyNotifyPropertyChanged

    {
        private readonly DispatcherTimer _timer;
        public event Action RequestGlowReplay;
        public event Action RequestGlowStart;
        public event Action RequestGlowStop;
        public MyDelegateCommand ToggleAnimationCommand { get; }

        public OverlayViewModel()
        {
            ToggleAnimationCommand = new MyDelegateCommand(_ =>
            {
                IsGlowActive = !IsGlowActive;

            });
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1/2)
            };

            
        }

        public void StartGlow()
        {
            _timer.Start();
        }

        public void StopGlow()
        {
            _timer.Stop();
        }


        private MainWindow _view;
        private bool _isGlowActive = true;

        public bool IsGlowActive
        {
            get => _isGlowActive;
            set
            {
                if (_isGlowActive != value)
                {
                    _isGlowActive = value;
                    NotifyPropertyChanged();
                    if (_isGlowActive)
                        _timer.Tick += (s, e) => RequestGlowStart?.Invoke();
                    else if (!_isGlowActive)
                        _timer.Tick += (s, e) => RequestGlowStop?.Invoke();
                    else
                        _timer.Tick += (s, e) => RequestGlowReplay?.Invoke();

                }
            }
        }
    }
}