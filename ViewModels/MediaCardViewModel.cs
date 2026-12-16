using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Models;
using MediatekaKinoteatr.Services;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Карточка фильма или сериала: редактирование полей, валидация ввода,
    /// смена статуса и оценки, управление сезонами и сериями (ТЗ, п. 4.1, п. 2–4).
    /// </summary>
    public partial class MediaCardViewModel : PageViewModel, INotifyDataErrorInfo
    {
        private readonly MediaRepository _repository;
        private readonly NavigationService _navigation;
        private readonly NotificationService _toasts;
        private readonly Dictionary<string, List<string>> _errors = new(StringComparer.Ordinal);
        private int _itemId;

        public MediaCardViewModel(MediaItem item, MediaRepository repository, NavigationService navigation,
            NotificationService toasts, bool isNew = false)
        {
            _repository = repository;
            _navigation = navigation;
            _toasts = toasts;
            _itemId = item.Id;
            IsNew = isNew || item.Id == 0;

            // Копия для редактирования: изменения применяются к базе только по кнопке «Сохранить».
            EditableItem = new MediaItem
            {
                Id = item.Id,
                Kind = item.Kind,
                Title = item.Title,
                OriginalTitle = item.OriginalTitle,
                Year = item.Year == 0 ? DateTime.Now.Year : item.Year,
                Genre = item.Genre,
                Director = item.Director,
                Cast = item.Cast,
                Duration = item.Duration,
                Description = item.Description,
                PosterFile = item.PosterFile,
                Status = item.Status,
                Rating = item.Rating,
                IsFavorite = item.IsFavorite
            };

            Title = IsNew ? "Новая запись" : item.Title;
            LoadSeasons(item);
            ValidateAll();
        }

        /// <summary>Редактируемая копия записи (привязки полей формы).</summary>
        public MediaItem EditableItem { get; }

        public ObservableCollection<SeasonRowViewModel> Seasons { get; } = new();

        [ObservableProperty]
        private SeasonRowViewModel? _selectedSeason;

        [ObservableProperty]
        private bool _isNew;

        [ObservableProperty]
        private bool _isEditing = true;

        [ObservableProperty]
        private string? _saveMessage;

        [ObservableProperty]
        private bool _hasSeriesBlock;

        public bool IsSeries => EditableItem.Kind == MediaKind.Series;

        private void LoadSeasons(MediaItem item)
        {
            Seasons.Clear();
            if (item.Kind != MediaKind.Series)
            {
                HasSeriesBlock = false;
                return;
            }

            HasSeriesBlock = true;
            foreach (var season in item.Seasons.OrderBy(s => s.SeasonNumber))
            {
                var row = new SeasonRowViewModel(season, item, _repository, _toasts, RefreshProgress);
                row.Deleted += OnSeasonDeleted;
                Seasons.Add(row);
            }

            SelectedSeason = Seasons.FirstOrDefault();
        }

        private void OnSeasonDeleted(SeasonRowViewModel row)
        {
            row.Deleted -= OnSeasonDeleted;
            Seasons.Remove(row);
            SelectedSeason = Seasons.FirstOrDefault();
            RefreshProgress();
        }

        private void RefreshProgress()
        {
            OnPropertyChanged(nameof(SeriesProgressText));
            OnPropertyChanged(nameof(SeriesProgressPercent));
        }

        /// <summary>Общий прогресс по всем сезонам для шапки карточки.</summary>
        public string SeriesProgressText
        {
            get
            {
                var total = Seasons.Sum(s => s.Season.TotalCount);
                if (total == 0) return "Серии не добавлены";
                var watched = Seasons.Sum(s => s.Season.WatchedCount);
                return $"{watched} из {total} серий просмотрено · сезонов: {Seasons.Count}";
            }
        }

        public double SeriesProgressPercent
        {
            get
            {
                var total = Seasons.Sum(s => s.Season.TotalCount);
                return total == 0 ? 0 : 100.0 * Seasons.Sum(s => s.Season.WatchedCount) / total;
            }
        }

        // ---- Валидация (требование 4.2 ТЗ) -----------------------------------

        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public System.Collections.IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName)) return Array.Empty<string>();
            return _errors.TryGetValue(propertyName, out var list) ? list : Array.Empty<string>();
        }

        private void ValidateAll()
        {
            _errors.Clear();
            var title = EditableItem.Title?.Trim();
            if (string.IsNullOrWhiteSpace(title))
                AddError(nameof(MediaItem.Title), "Название обязательно для заполнения");

            if (title is { Length: > 200 })
                AddError(nameof(MediaItem.Title), "Название длиннее 200 символов");

            if (EditableItem.Year is < 1895 or > 2100)
                AddError(nameof(MediaItem.Year), "Год должен быть в диапазоне 1895–2100");

            if (EditableItem.Duration is < 0 or > 1000)
                AddError(nameof(MediaItem.Duration), "Длительность должна быть от 0 до 1000 минут");

            if (EditableItem.Rating is < 0 or > 10)
                AddError(nameof(MediaItem.Rating), "Оценка должна быть от 1 до 10");

            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(null));
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged(nameof(IsValid));
        }

        private void AddError(string property, string message)
        {
            if (!_errors.TryGetValue(property, out var list))
                _errors[property] = list = new List<string>();
            if (!list.Contains(message)) list.Add(message);
        }

        public bool IsValid => !HasErrors;

        // ---- Команды ---------------------------------------------------------

        [RelayCommand]
        private void Save()
        {
            ValidateAll();
            SaveMessage = null;

            if (!IsValid)
            {
                SaveMessage = "Исправьте ошибки в полях, отмеченных красным.";
                _toasts.Error("Проверка данных не пройдена: " + string.Join(" ", _errors.Values.SelectMany(v => v)));
                return;
            }

            try
            {
                EditableItem.Title = EditableItem.Title.Trim();
                if (_repository.Exists(EditableItem.Title, EditableItem.Year, EditableItem.Id))
                {
                    SaveMessage = "Такая запись уже есть в каталоге (совпали название и год).";
                    _toasts.Error(SaveMessage);
                    return;
                }

                _repository.Save(EditableItem);
                _itemId = EditableItem.Id;
                IsNew = false;
                Title = EditableItem.Title;
                SaveMessage = "Изменения сохранены.";
                _toasts.Success($"«{EditableItem.Title}» сохранено.");
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                SaveMessage = $"Ошибка базы данных: {ex.Message}";
                _toasts.Error(SaveMessage);
            }
        }

        [RelayCommand]
        private void Delete()
        {
            if (_itemId == 0)
            {
                Back();
                return;
            }

            try
            {
                _repository.Delete(_itemId);
                _toasts.Success($"«{Title}» удалено из медиатеки.");
                Back();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось удалить запись: {ex.Message}");
            }
        }

        [RelayCommand]
        private void Back() =>
            _navigation.NavigateTo(new CatalogPageViewModel(_repository, _navigation, _toasts));

        [RelayCommand]
        private void SetStatus(string? value)
        {
            if (!Enum.TryParse<WatchStatus>(value, out var status)) return;
            EditableItem.Status = status;
            OnPropertyChanged(nameof(StatusKey));
        }

        public string StatusKey => EditableItem.Status.ToString();

        [RelayCommand]
        private void SetRating(string? value)
        {
            if (!int.TryParse(value, out var rating)) return;
            EditableItem.Rating = rating;
            OnPropertyChanged(nameof(RatingKey));
            ValidateAll();
        }

        public string RatingKey => EditableItem.Rating.ToString();

        [RelayCommand]
        private void AddSeason()
        {
            if (_itemId == 0)
            {
                _toasts.Info("Сначала сохраните запись, чтобы добавить сезон.");
                return;
            }

            try
            {
                var number = Seasons.Count == 0 ? 1 : Seasons.Max(s => s.Season.SeasonNumber) + 1;
                var seasonId = _repository.AddSeason(_itemId, number, null);
                var season = new Season { Id = seasonId, MediaItemId = _itemId, SeasonNumber = number };
                var episode = new Episode { SeasonId = seasonId, EpisodeNumber = 1, Title = "Серия 1" };
                season.Episodes.Add(episode);

                var row = new SeasonRowViewModel(season, EditableItem, _repository, _toasts, RefreshProgress);
                row.Deleted += OnSeasonDeleted;
                Seasons.Add(row);
                SelectedSeason = row;
                RefreshProgress();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось добавить сезон: {ex.Message}");
            }
        }

        [RelayCommand]
        private void SelectSeason(SeasonRowViewModel? row) => SelectedSeason = row;
    }
}
