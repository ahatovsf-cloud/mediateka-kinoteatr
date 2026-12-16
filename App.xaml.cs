using System.IO;
using System.Windows;
using System.Windows.Threading;
using MediatekaKinoteatr.Services;
using MediatekaKinoteatr.ViewModels;
using MediatekaKinoteatr.Views;

namespace MediatekaKinoteatr;

/// <summary>
/// Точка входа: готовит базу, собирает зависимости и открывает главное окно.
/// </summary>
public partial class App : Application
{
    public MediaRepository Repository { get; } = new();
    public NavigationService Navigation { get; } = new();
    public NotificationService Toasts { get; } = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Любая необработанная ошибка интерфейса не должна ронять приложение (требование 4.2 ТЗ).
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        try
        {
            DatabaseInitializer.Initialize();
        }
        catch (Exception ex) when (ex is System.Data.Common.DbException or IOException or InvalidOperationException)
        {
            MessageBox.Show(
                $"Не удалось инициализировать базу данных.\n\n{ex.Message}\n\nПуть: {Models.MediatekaDbContext.DatabasePath}",
                "Домашняя медиатека", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        var shell = new MainViewModel(Repository, Navigation, Toasts);
        var window = new ShellWindow { DataContext = shell };
        MainWindow = window;
        window.Show();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        Toasts.Error($"Непредвиденная ошибка: {e.Exception.Message}");
    }
}
