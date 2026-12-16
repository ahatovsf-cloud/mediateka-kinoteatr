using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Models;
using MediatekaKinoteatr.Services;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Справка «О программе»: состав стека, расположение базы, сброс демо-данных.
    /// </summary>
    public partial class AboutViewModel : PageViewModel
    {
        public AboutViewModel()
        {
            Title = "О программе";
            RefreshPaths();
        }

        [ObservableProperty]
        private string _databasePath = string.Empty;

        [ObservableProperty]
        private string _databaseSize = string.Empty;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private bool _isConfirmationVisible;

        public string Version => "1.0.0 · .NET 11 · WPF";

        public string Stack =>
            "C# · .NET 11 (net11.0-windows) · WPF · MVVM (CommunityToolkit.Mvvm 8.4) · " +
            "SQLite + Entity Framework Core 11 · CsvHelper 33";

        private void RefreshPaths()
        {
            DatabasePath = MediatekaDbContext.DatabasePath;
            var bytes = DatabaseInitializer.GetDatabaseSizeBytes();
            DatabaseSize = bytes == 0 ? "файл ещё не создан" : $"{bytes / 1024.0:0.0} КБ";
        }

        /// <summary>Сброс необратим, поэтому действие требует подтверждения вторым нажатием.</summary>
        [RelayCommand]
        private void ResetDemo()
        {
            if (!IsConfirmationVisible)
            {
                IsConfirmationVisible = true;
                StatusMessage = "Внимание: текущая коллекция будет удалена. Нажмите «Сбросить базу» ещё раз для подтверждения.";
                return;
            }

            IsConfirmationVisible = false;
            try
            {
                DatabaseInitializer.ResetToDemo();
                RefreshPaths();
                StatusMessage = "База пересоздана и заполнена демонстрационным каталогом.";
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException or IOException)
            {
                StatusMessage = $"Не удалось сбросить базу: {ex.Message}";
            }
        }

        [RelayCommand]
        private void CancelReset()
        {
            IsConfirmationVisible = false;
            StatusMessage = string.Empty;
        }

        [RelayCommand]
        private void RefreshInfo() => RefreshPaths();
    }
}
