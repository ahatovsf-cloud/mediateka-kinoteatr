using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Models;
using MediatekaKinoteatr.Services;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Плитка каталога: постер, название, год, статус, прогресс сериала.
    /// Клик по плитке открывает карточку, звёзды меняют оценку, сердечко — избранное.
    /// </summary>
    public partial class MediaTileViewModel : ObservableObject
    {
        private readonly MediaRepository _repository;
        private readonly NotificationService _toasts;
        private readonly NavigationService _navigation;

        public MediaTileViewModel(MediaItem item, MediaRepository repository,
            NotificationService toasts, NavigationService navigation)
        {
            Item = item;
            _repository = repository;
            _toasts = toasts;
            _navigation = navigation;
        }

        public MediaItem Item { get; }

        public int Id => Item.Id;
        public string Title => Item.Title;
        public string? OriginalTitle => Item.OriginalTitle;
        public int Year => Item.Year;
        public string? PosterFile => Item.PosterFile;
        public int Rating => Item.Rating;
        public string StatusKey => Item.Status.ToString();
        public string IsFavoriteKey => Item.IsFavorite ? "True" : "False";
        public string MetaLine => $"{Item.Year} · {Item.KindDisplay}";
        public string GenreDisplay => string.IsNullOrWhiteSpace(Item.Genre) ? "Без жанра" : Item.Genre!;

        /// <summary>Пять кистей для звёздной шкалы (пересчитывается после смены оценки).</summary>
        public List<System.Windows.Media.Brush> StarsList
        {
            get
            {
                var filled = Math.Clamp((int)Math.Round(Item.Rating / 2.0), 0, 5);
                var on = System.Windows.Application.Current?.TryFindResource("GoldBrush") as System.Windows.Media.Brush
                         ?? System.Windows.Media.Brushes.Gold;
                var off = System.Windows.Application.Current?.TryFindResource("BorderBrush") as System.Windows.Media.Brush
                          ?? System.Windows.Media.Brushes.Gray;
                var list = new List<System.Windows.Media.Brush>(5);
                for (var s = 0; s < 5; s++) list.Add(s < filled ? on : off);
                return list;
            }
        }

        public string ProgressDisplay
        {
            get
            {
                if (Item.Kind != MediaKind.Series) return Item.DurationDisplay;
                var total = Item.Seasons.Sum(s => s.Episodes.Count);
                if (total == 0) return Item.DurationDisplay;
                var watched = Item.Seasons.Sum(s => s.Episodes.Count(e => e.IsWatched));
                return $"Просмотрено {watched} из {total} серий";
            }
        }

        [RelayCommand]
        private void Open()
        {
            var fresh = _repository.GetById(Id);
            if (fresh is null)
            {
                _toasts.Error("Запись не найдена — возможно, её уже удалили.");
                return;
            }
            _navigation.NavigateTo(new MediaCardViewModel(fresh, _repository, _navigation, _toasts));
        }

        [RelayCommand]
        private void SetRating(string? value)
        {
            if (!int.TryParse(value, out var rating)) return;
            try
            {
                _repository.UpdateRating(Id, rating);
                Item.Rating = rating;
                OnPropertyChanged(nameof(Rating));
                OnPropertyChanged(nameof(StarsList));
                _toasts.Success($"«{Title}» — оценка {rating}/10");
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось сохранить оценку: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ToggleFavorite()
        {
            try
            {
                _repository.ToggleFavorite(Id);
                Item.IsFavorite = !Item.IsFavorite;
                OnPropertyChanged(nameof(IsFavoriteKey));
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось изменить избранное: {ex.Message}");
            }
        }
    }
}
