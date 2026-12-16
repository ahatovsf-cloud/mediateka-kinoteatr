using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatekaKinoteatr.Models;
using MediatekaKinoteatr.Services;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Строка сезона на карточке сериала: список серий, отметки просмотра, прогресс.
    /// Изменения сохраняются в базу сразу, чтобы не терять их при закрытии карточки.
    /// </summary>
    public partial class SeasonRowViewModel : ObservableObject
    {
        private readonly MediaRepository _repository;
        private readonly NotificationService _toasts;
        private readonly Action _onProgressChanged;

        public SeasonRowViewModel(Season season, MediaItem owner, MediaRepository repository,
            NotificationService toasts, Action onProgressChanged)
        {
            Season = season;
            Owner = owner;
            _repository = repository;
            _toasts = toasts;
            _onProgressChanged = onProgressChanged;

            Episodes.Clear();
            foreach (var episode in season.Episodes.OrderBy(e => e.EpisodeNumber))
                Episodes.Add(new EpisodeRow(episode, _ => PersistEpisode(episode)));
        }

        public Season Season { get; }
        public MediaItem Owner { get; }

        public ObservableCollection<EpisodeRow> Episodes { get; } = new();

        public string Header => Season.DisplayName;

        public string Progress => $"{Season.Episodes.Count(e => e.IsWatched)} / {Season.Episodes.Count}";

        public double ProgressPercent =>
            Season.Episodes.Count == 0 ? 0 : 100.0 * Season.Episodes.Count(e => e.IsWatched) / Season.Episodes.Count;

        private void PersistEpisode(Episode episode)
        {
            try
            {
                _repository.SaveEpisode(episode.Id, episode.EpisodeNumber, episode.Title, episode.IsWatched);
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(ProgressPercent));
                _onProgressChanged();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось сохранить отметку: {ex.Message}");
            }
        }

        [RelayCommand]
        private void AddEpisode()
        {
            try
            {
                var id = _repository.AddEpisode(Season.Id);
                if (id == 0) return;
                var number = Season.Episodes.Count == 0 ? 1 : Season.Episodes.Max(e => e.EpisodeNumber) + 1;
                var episode = new Episode { Id = id, SeasonId = Season.Id, EpisodeNumber = number, Title = $"Серия {number}" };
                Season.Episodes.Add(episode);
                Episodes.Add(new EpisodeRow(episode, _ => PersistEpisode(episode)));
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(ProgressPercent));
                _onProgressChanged();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось добавить серию: {ex.Message}");
            }
        }

        [RelayCommand]
        private void MarkAll()
        {
            try
            {
                _repository.SetSeasonWatched(Season.Id, true);
                foreach (var row in Episodes) row.IsWatched = true;
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(ProgressPercent));
                _onProgressChanged();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось отметить сезон: {ex.Message}");
            }
        }

        [RelayCommand]
        private void UnmarkAll()
        {
            try
            {
                _repository.SetSeasonWatched(Season.Id, false);
                foreach (var row in Episodes) row.IsWatched = false;
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(ProgressPercent));
                _onProgressChanged();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось сбросить отметки: {ex.Message}");
            }
        }

        [RelayCommand]
        private void DeleteSeason()
        {
            try
            {
                _repository.DeleteSeason(Season.Id);
                Deleted?.Invoke(this);
                _onProgressChanged();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
            {
                _toasts.Error($"Не удалось удалить сезон: {ex.Message}");
            }
        }

        /// <summary>Подписка карточки: строка сезона удалена, нужно убрать её из списка.</summary>
        public event Action<SeasonRowViewModel>? Deleted;
    }
}
