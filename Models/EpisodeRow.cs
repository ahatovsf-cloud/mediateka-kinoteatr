using CommunityToolkit.Mvvm.ComponentModel;

namespace MediatekaKinoteatr.Models
{
    /// <summary>
    /// Обёртка над эпизодом для интерфейса карточки сериала:
    /// галочка просмотра сразу сохраняется в базу и обновляет прогресс сезона.
    /// </summary>
    public partial class EpisodeRow : ObservableObject
    {
        private readonly Action<EpisodeRow>? _onChanged;

        public EpisodeRow(Episode episode, Action<EpisodeRow>? onChanged = null)
        {
            Episode = episode;
            _onChanged = onChanged;
            _isWatched = episode.IsWatched;
            _title = episode.Title ?? string.Empty;
        }

        public Episode Episode { get; }

        public int Id => Episode.Id;

        public int EpisodeNumber => Episode.EpisodeNumber;

        [ObservableProperty]
        private bool _isWatched;

        [ObservableProperty]
        private string _title;

        public string NumberDisplay => $"#{EpisodeNumber}";

        partial void OnIsWatchedChanged(bool value)
        {
            Episode.IsWatched = value;
            if (value) Episode.Title = Title;
            _onChanged?.Invoke(this);
        }

        partial void OnTitleChanged(string value) => Episode.Title = value;
    }
}
