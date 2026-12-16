using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Models;
using MediatekaKinoteatr.Services;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Каталог с поиском и фильтрами (требование 4.1, п.5 ТЗ):
    /// поиск по названию/жанру/режиссёру, фильтр по статусу и типу, сортировка.
    /// </summary>
    public partial class CatalogPageViewModel : PageViewModel
    {
        private readonly MediaRepository _repository;
        private readonly NavigationService _navigation;
        private readonly NotificationService _toasts;
        private readonly bool _seriesOnly;
        private readonly bool _favoritesOnly;
        private readonly WatchStatus? _initialStatus;

        private List<MediaItem> _all = new();

        public CatalogPageViewModel(MediaRepository repository, NavigationService navigation,
            NotificationService toasts, bool seriesOnly = false, bool favoritesOnly = false,
            WatchStatus? initialStatus = null)
        {
            _repository = repository;
            _navigation = navigation;
            _toasts = toasts;
            _seriesOnly = seriesOnly;
            _favoritesOnly = favoritesOnly;
            _initialStatus = initialStatus;

            Title = seriesOnly ? "Сериалы" : favoritesOnly ? "Избранное" : "Каталог";
            StatusFilter = initialStatus is null ? "All" : initialStatus.ToString()!;
            OnNavigatedTo();
        }

        public ObservableCollection<MediaTileViewModel> Items { get; } = new();

        public ObservableCollection<string> Genres { get; } = new();

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _statusFilter = "All";

        [ObservableProperty]
        private string _sortBy = "Rating";

        [ObservableProperty]
        private string? _selectedGenre;

        [ObservableProperty]
        private int _resultCount;

        [ObservableProperty]
        private bool _isEmpty;

        [ObservableProperty]
        private string? _errorMessage;

        public override void OnNavigatedTo()
        {
            try
            {
                ErrorMessage = null;
                _all = _repository.GetCatalog(_seriesOnly ? MediaKind.Series : null);
                if (_favoritesOnly) _all = _all.Where(i => i.IsFavorite).ToList();

                var currentGenres = _all
                    .SelectMany(i => (i.Genre ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Select(g => g.Trim())
                    .Where(g => g.Length > 0)
                    .Distinct()
                    .OrderBy(g => g)
                    .ToList();

                Genres.Clear();
                foreach (var g in currentGenres) Genres.Add(g);
                if (SelectedGenre is not null && !currentGenres.Contains(SelectedGenre)) SelectedGenre = null;

                ApplyFilter();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                ErrorMessage = $"Не удалось загрузить каталог: {ex.Message}";
                Items.Clear();
                IsEmpty = true;
            }
        }

        partial void OnSearchTextChanged(string value) => ApplyFilter();
        partial void OnStatusFilterChanged(string value) => ApplyFilter();
        partial void OnSortByChanged(string value) => ApplyFilter();
        partial void OnSelectedGenreChanged(string? value) => ApplyFilter();

        private void ApplyFilter()
        {
            IEnumerable<MediaItem> query = _all;

            var search = SearchText?.Trim() ?? string.Empty;
            if (search.Length > 0)
            {
                query = query.Where(i =>
                    Contains(i.Title, search) ||
                    Contains(i.OriginalTitle, search) ||
                    Contains(i.Genre, search) ||
                    Contains(i.Director, search) ||
                    Contains(i.Cast, search));
            }

            if (!string.Equals(StatusFilter, "All", StringComparison.OrdinalIgnoreCase) &&
                Enum.TryParse<WatchStatus>(StatusFilter, out var status))
            {
                query = query.Where(i => i.Status == status);
            }

            if (!string.IsNullOrEmpty(SelectedGenre))
            {
                query = query.Where(i =>
                    (i.Genre ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Any(g => string.Equals(g.Trim(), SelectedGenre, StringComparison.OrdinalIgnoreCase)));
            }

            query = SortBy switch
            {
                "Year" => query.OrderByDescending(i => i.Year),
                "Title" => query.OrderBy(i => i.Title),
                "Added" => query.OrderByDescending(i => i.AddedAt),
                _ => query.OrderByDescending(i => i.Rating).ThenByDescending(i => i.Year)
            };

            Items.Clear();
            foreach (var item in query)
                Items.Add(new MediaTileViewModel(item, _repository, _toasts, _navigation));

            ResultCount = Items.Count;
            IsEmpty = Items.Count == 0;
        }

        private static bool Contains(string? source, string needle) =>
            !string.IsNullOrEmpty(source) &&
            source.Contains(needle, StringComparison.OrdinalIgnoreCase);

        [RelayCommand]
        private void ClearFilters()
        {
            SearchText = string.Empty;
            StatusFilter = "All";
            SortBy = "Rating";
            SelectedGenre = null;
        }

        [RelayCommand]
        private void Back()
        {
            _navigation.NavigateTo(new HomeViewModel(_repository, _navigation, _toasts));
        }

        [RelayCommand]
        private void CreateNew()
        {
            var blank = new MediaItem
            {
                Kind = _seriesOnly ? MediaKind.Series : MediaKind.Film,
                Year = DateTime.Now.Year,
                Status = WatchStatus.WantToWatch
            };
            _navigation.NavigateTo(new MediaCardViewModel(blank, _repository, _navigation, _toasts, isNew: true));
        }

        [RelayCommand]
        private void Refresh() => OnNavigatedTo();
    }
}
