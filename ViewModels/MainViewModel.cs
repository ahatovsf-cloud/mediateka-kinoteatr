using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Services;
using MediatekaKinoteatr.ViewModels;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Shell приложения: боковая навигация, текущий экран и всплывающие уведомления.
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        private readonly MediaRepository _repository;
        private readonly NavigationService _navigation;
        private readonly NotificationService _toasts;

        [ObservableProperty]
        private PageViewModel? _currentPage;

        [ObservableProperty]
        private string _currentSection = "Home";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasToast))]
        private string? _toastMessage;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ToastBrushKey))]
        private string _toastKind = "Info";

        public MainViewModel(MediaRepository repository, NavigationService navigation, NotificationService toasts)
        {
            _repository = repository;
            _navigation = navigation;
            _toasts = toasts;

            _navigation.Navigated += OnNavigated;
            _toasts.Raised += OnToastRaised;

            Navigate("Home");
        }

        public bool HasToast => !string.IsNullOrEmpty(ToastMessage);

        public string ToastBrushKey => ToastKind;

        private void OnNavigated(object page)
        {
            if (page is not PageViewModel vm) return;
            CurrentPage = vm;
            vm.OnNavigatedTo();
        }

        [RelayCommand]
        private void Navigate(string? section)
        {
            var key = section ?? "Home";
            CurrentSection = key;
            try
            {
                PageViewModel page = key switch
                {
                    "Catalog" => new CatalogPageViewModel(_repository, _navigation, _toasts),
                    "Series" => new CatalogPageViewModel(_repository, _navigation, _toasts, seriesOnly: true),
                    "Favorites" => new CatalogPageViewModel(_repository, _navigation, _toasts, favoritesOnly: true),
                    "Import" => new CsvImportViewModel(new CsvImportService(_repository), _repository, _toasts, _navigation),
                    "About" => new AboutViewModel(),
                    _ => new HomeViewModel(_repository, _navigation, _toasts)
                };
                _navigation.NavigateTo(page);
            }
            catch (Exception ex)
            {
                // Любая ошибка открытия раздела не должна ронять оболочку.
                _toasts.Error($"Не удалось открыть раздел: {ex.Message}");
            }
        }

        private void OnToastRaised(string message, ToastKind kind)
        {
            ToastKind = kind.ToString();
            ToastMessage = message;
        }
    }
}
