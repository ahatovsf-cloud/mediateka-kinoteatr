using System.IO;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Services;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Окно импорта CSV (ТЗ, п. 4.1, п.6): выбор файла, предпросмотр и журнал
    /// с результатом по каждой строке (добавлено / дубликат / ошибка).
    /// </summary>
    public partial class CsvImportViewModel : PageViewModel
    {
        private readonly CsvImportService _importService;
        private readonly MediaRepository _repository;
        private readonly NotificationService _toasts;
        private readonly NavigationService _navigation;

        public CsvImportViewModel(CsvImportService importService, MediaRepository repository,
            NotificationService toasts, NavigationService navigation)
        {
            _importService = importService;
            _repository = repository;
            _toasts = toasts;
            _navigation = navigation;
            Title = "Импорт CSV";
            FilePath = CsvImportService.DefaultSamplePath;
        }

        public ObservableCollection<ImportLogEntry> Log { get; } = new();

        public ObservableCollection<CsvFilmRow> Preview { get; } = new();

        [ObservableProperty]
        private string? _filePath;

        [ObservableProperty]
        private string? _statusMessage = "Выберите CSV-файл со столбцами: title, year, genre, director, duration, rating.";

        [ObservableProperty]
        private string? _errorMessage;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _summary = string.Empty;

        private Func<string?>? PickFile;

        /// <summary>Shell подставляет диалог выбора файла (чтобы ViewModel не зависел от WPF-окон).</summary>
        public void SetFilePicker(Func<string?> picker) => PickFile = picker;

        [RelayCommand]
        private void ChooseFile()
        {
            var path = PickFile?.Invoke();
            if (!string.IsNullOrWhiteSpace(path)) FilePath = path;
        }

        [RelayCommand]
        private void UseSample() => FilePath = CsvImportService.DefaultSamplePath;

        [RelayCommand]
        private void PreviewFile()
        {
            ErrorMessage = null;
            Preview.Clear();
            if (!ValidateFile(out var path)) return;

            try
            {
                foreach (var row in _importService.Preview(path, 50)) Preview.Add(row);
                StatusMessage = $"Предпросмотр: прочитано строк — {Preview.Count}.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CsvHelper.CsvHelperException)
            {
                ErrorMessage = $"Не удалось прочитать файл: {ex.Message}";
            }
        }

        [RelayCommand]
        private void Import()
        {
            ErrorMessage = null;
            Log.Clear();
            Summary = string.Empty;
            if (!ValidateFile(out var path)) return;

            IsBusy = true;
            try
            {
                var result = _importService.Import(path);
                foreach (var entry in result.Entries) Log.Add(entry);

                Summary = $"Добавлено: {result.ImportedCount} · дубликатов: {result.DuplicateCount} · ошибок: {result.InvalidCount}";
                StatusMessage = "Импорт завершён.";
                if (result.ImportedCount > 0)
                    _toasts.Success($"Импорт завершён: добавлено {result.ImportedCount} записей.");
                if (result.HasErrors)
                    _toasts.Info("Часть строк пропущена — подробности в журнале импорта.");
            }
            catch (IOException ex)
            {
                ErrorMessage = $"Файл недоступен: {ex.Message}";
            }
            catch (UnauthorizedAccessException ex)
            {
                ErrorMessage = $"Нет доступа к файлу: {ex.Message}";
            }
            catch (CsvHelper.CsvHelperException ex)
            {
                ErrorMessage = $"Файл повреждён или имеет неверный формат: {ex.Message}";
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                ErrorMessage = $"Ошибка базы данных: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool ValidateFile(out string path)
        {
            path = FilePath?.Trim() ?? string.Empty;
            if (path.Length == 0)
            {
                ErrorMessage = "Файл не выбран.";
                return false;
            }
            if (!File.Exists(path))
            {
                ErrorMessage = $"Файл не найден: {path}";
                return false;
            }
            return true;
        }

        [RelayCommand]
        private void Back() =>
            _navigation.NavigateTo(new CatalogPageViewModel(_repository, _navigation, _toasts));
    }
}
