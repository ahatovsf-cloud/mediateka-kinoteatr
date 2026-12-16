using System.Windows;
using System.Windows.Threading;
using MediatekaKinoteatr.ViewModels;

namespace MediatekaKinoteatr.Views
{
    /// <summary>
    /// Окно-оболочка: навигация и рабочая область. Тосты скрываются по таймеру.
    /// </summary>
    public partial class ShellWindow : Window
    {
        private readonly DispatcherTimer _toastTimer = new() { Interval = TimeSpan.FromSeconds(4) };

        public ShellWindow()
        {
            InitializeComponent();
            _toastTimer.Tick += OnToastTimerTick;
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is MainViewModel shell)
            {
                shell.PropertyChanged += OnShellPropertyChanged;
            }
        }

        private void OnShellPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(MainViewModel.ToastMessage)) return;
            if (string.IsNullOrEmpty((sender as MainViewModel)?.ToastMessage))
            {
                _toastTimer.Stop();
                return;
            }

            _toastTimer.Stop();
            _toastTimer.Start();
        }

        private void OnToastTimerTick(object? sender, EventArgs e)
        {
            _toastTimer.Stop();
            if (DataContext is MainViewModel shell) shell.ToastMessage = null;
        }
    }
}
