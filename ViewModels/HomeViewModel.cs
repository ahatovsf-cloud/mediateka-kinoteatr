using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Models;
using MediatekaKinoteatr.Services;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Главный экран: сводка по коллекции и быстрое продолжение просмотра.
    /// </summary>
    public partial class HomeViewModel : PageViewModel
    {
        private readonly MediaRepository _repository;
        private readonly NavigationService _navigation;
        private readonly NotificationService _toasts;

        public HomeViewModel(MediaRepository repository, NavigationService navigation, NotificationService toasts)
        {
            _repository = repository;
            _navigation = navigation;
            _toasts = toasts;
            Title = "Главная";
            OnNavigatedTo();
        }

        public ObservableCollection<MediaTileViewModel> ContinueWatching { get; } = new();
        public ObservableCollection<MediaTileViewModel> RecentlyAdded { get; } = new();
        public ObservableCollection<MediaTileViewModel> TopRated { get; } = new();

        [ObservableProperty]
        private CatalogStats _stats = new();

        [ObservableProperty]
        private string _greeting = string.Empty;

        [ObservableProperty]
        private bool _isEmpty;

        [ObservableProperty]
        private string? _errorMessage;

        public override void OnNavigatedTo()
        {
            try
            {
                ErrorMessage = null;
                Stats = _repository.GetStats();
                Greeting = BuildGreeting();

                var all = _repository.GetCatalog();
                IsEmpty = all.Count == 0;

                Fill(ContinueWatching, all.Where(i => i.Status == WatchStatus.Watching)
                    .OrderByDescending(i => i.AddedAt).Take(8));
                Fill(RecentlyAdded, all.OrderByDescending(i => i.AddedAt).Take(8));
                Fill(TopRated, all.Where(i => i.Rating >= 8).OrderByDescending(i => i.Rating).Take(8));
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                ErrorMessage = $"База данных недоступна: {ex.Message}";
                IsEmpty = true;
            }
        }

        private void Fill(ObservableCollection<MediaTileViewModel> target, IEnumerable<MediaItem> source)
        {
            target.Clear();
            foreach (var item in source)
                target.Add(new MediaTileViewModel(item, _repository, _toasts, _navigation));
        }

        private static string BuildGreeting()
        {
            var part = DateTime.Now.Hour switch
            {
                >= 5 and < 12 => "Доброе утро",
                >= 12 and < 18 => "Добрый день",
                >= 18 and < 23 => "Добрый вечер",
                _ => "Доброй ночи"
            };
            return $"{part}! Вот что происходит в вашей медиатеке.";
        }

        [RelayCommand]
        private void OpenCatalog() =>
            _navigation.NavigateTo(new CatalogPageViewModel(_repository, _navigation, _toasts));

        [RelayCommand]
        private void OpenWatching() =>
            _navigation.NavigateTo(new CatalogPageViewModel(_repository, _navigation, _toasts,
                initialStatus: WatchStatus.Watching));
    }
}
