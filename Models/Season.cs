using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace MediatekaKinoteatr.Models
{
    /// <summary>
    /// Сезон сериала. При удалении сериала удаляется каскадно (требование 4.2 ТЗ).
    /// </summary>
    public class Season
    {
        [Key]
        public int Id { get; set; }

        public int MediaItemId { get; set; }

        [Range(1, 100, ErrorMessage = "Номер сезона должен быть от 1 до 100")]
        public int SeasonNumber { get; set; }

        [MaxLength(200)]
        public string? Title { get; set; }

        public MediaItem? MediaItem { get; set; }

        public List<Episode> Episodes { get; set; } = new();

        [NotMapped]
        public string DisplayName => string.IsNullOrWhiteSpace(Title)
            ? $"Сезон {SeasonNumber}"
            : $"Сезон {SeasonNumber} · {Title}";

        [NotMapped]
        public int WatchedCount => Episodes.Count(e => e.IsWatched);

        [NotMapped]
        public int TotalCount => Episodes.Count;

        [NotMapped]
        public string ProgressDisplay => $"{WatchedCount} / {TotalCount}";
    }

    /// <summary>
    /// Эпизод (серия) сезона с отметкой просмотра.
    /// </summary>
    public class Episode
    {
        [Key]
        public int Id { get; set; }

        public int SeasonId { get; set; }

        [Range(1, 1000, ErrorMessage = "Номер серии должен быть от 1 до 1000")]
        public int EpisodeNumber { get; set; }

        [MaxLength(200)]
        public string? Title { get; set; }

        public bool IsWatched { get; set; }

        public Season? Season { get; set; }

        [NotMapped]
        public string DisplayName => $"Серия {EpisodeNumber}" +
            (string.IsNullOrWhiteSpace(Title) ? string.Empty : $" · {Title}");
    }
}
