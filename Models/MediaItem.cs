using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediatekaKinoteatr.Models
{
    /// <summary>
    /// Запись каталога домашней медиатеки: фильм или сериал.
    /// Фильмы и сериалы хранятся в одной таблице, различаются полем Kind.
    /// </summary>
    public class MediaItem
    {
        [Key]
        public int Id { get; set; }

        public MediaKind Kind { get; set; } = MediaKind.Film;

        [Required(ErrorMessage = "Название обязательно для заполнения")]
        [MaxLength(200)]
        [Display(Name = "Название")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(200)]
        [Display(Name = "Оригинальное название")]
        public string? OriginalTitle { get; set; }

        [Range(1895, 2100, ErrorMessage = "Год выпуска должен быть в диапазоне 1895–2100")]
        [Display(Name = "Год выпуска")]
        public int Year { get; set; }

        [MaxLength(120)]
        [Display(Name = "Жанр")]
        public string? Genre { get; set; }

        [MaxLength(150)]
        [Display(Name = "Режиссёр")]
        public string? Director { get; set; }

        [MaxLength(200)]
        [Display(Name = "В ролях")]
        public string? Cast { get; set; }

        /// <summary>Хронометраж в минутах (для сериала — средняя длительность одной серии).</summary>
        [Range(0, 1000, ErrorMessage = "Длительность должна быть в диапазоне 0–1000 минут")]
        [Display(Name = "Длительность, мин")]
        public int Duration { get; set; }

        [MaxLength(400)]
        [Display(Name = "Краткое описание")]
        public string? Description { get; set; }

        /// <summary>Имя файла постера из папки Assets/Posters (только имя, без пути).</summary>
        [MaxLength(200)]
        public string? PosterFile { get; set; }

        public WatchStatus Status { get; set; } = WatchStatus.WantToWatch;

        /// <summary>Личная оценка от 1 до 10. 0 — оценка не выставлена.</summary>
        [Range(0, 10, ErrorMessage = "Оценка должна быть в диапазоне 1–10")]
        [Display(Name = "Моя оценка")]
        public int Rating { get; set; }

        [Display(Name = "Избранное")]
        public bool IsFavorite { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;

        /// <summary>Сезоны сериала. Используется только при Kind = Series.</summary>
        public List<Season> Seasons { get; set; } = new();

        [NotMapped]
        public string StatusDisplay => Status switch
        {
            WatchStatus.WantToWatch => "Хочу посмотреть",
            WatchStatus.Watching => "Смотрю",
            WatchStatus.Watched => "Просмотрено",
            _ => "Неизвестно"
        };

        [NotMapped]
        public string KindDisplay => Kind == MediaKind.Series ? "Сериал" : "Фильм";

        [NotMapped]
        public bool HasRating => Rating > 0;

        /// <summary>Отображаемая длительность: «2 ч 22 мин» или «42 мин».</summary>
        [NotMapped]
        public string DurationDisplay
        {
            get
            {
                if (Duration <= 0) return "—";
                var h = Duration / 60;
                var m = Duration % 60;
                return h > 0 ? $"{h} ч {m:00} мин" : $"{m} мин";
            }
        }
    }
}
