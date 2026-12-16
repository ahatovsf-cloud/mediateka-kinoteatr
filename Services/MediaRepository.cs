using MediatekaKinoteatr.Models;
using Microsoft.EntityFrameworkCore;

namespace MediatekaKinoteatr.Services
{
    /// <summary>
    /// Слой доступа к данным. Каждый метод создаёт короткоживущий DbContext:
    /// это исключает гонки трекинга между экранами и упрощает обработку ошибок БД.
    /// </summary>
    public class MediaRepository
    {
        public List<MediaItem> GetCatalog(MediaKind? kind = null)
        {
            using var db = new MediatekaDbContext();
            var query = db.MediaItems
                .AsNoTracking()
                .Include(m => m.Seasons)
                .ThenInclude(s => s.Episodes)
                .AsQueryable();

            if (kind is not null) query = query.Where(m => m.Kind == kind);

            return query.OrderByDescending(m => m.Rating).ThenByDescending(m => m.Year).ToList();
        }

        public MediaItem? GetById(int id)
        {
            using var db = new MediatekaDbContext();
            return db.MediaItems
                .AsNoTracking()
                .Include(m => m.Seasons.OrderBy(s => s.SeasonNumber))
                .ThenInclude(s => s.Episodes.OrderBy(e => e.EpisodeNumber))
                .FirstOrDefault(m => m.Id == id);
        }

        public MediaItem Save(MediaItem item)
        {
            using var db = new MediatekaDbContext();
            if (item.Id == 0)
            {
                db.MediaItems.Add(item);
            }
            else
            {
                var entity = db.MediaItems.FirstOrDefault(m => m.Id == item.Id)
                             ?? throw new InvalidOperationException("Запись не найдена в базе данных.");

                entity.Kind = item.Kind;
                entity.Title = item.Title;
                entity.OriginalTitle = item.OriginalTitle;
                entity.Year = item.Year;
                entity.Genre = item.Genre;
                entity.Director = item.Director;
                entity.Cast = item.Cast;
                entity.Duration = item.Duration;
                entity.Description = item.Description;
                entity.PosterFile = item.PosterFile;
                entity.Status = item.Status;
                entity.Rating = item.Rating;
                entity.IsFavorite = item.IsFavorite;
            }

            db.SaveChanges();
            return item;
        }

        public void UpdateStatus(int id, WatchStatus status)
        {
            using var db = new MediatekaDbContext();
            var entity = db.MediaItems.FirstOrDefault(m => m.Id == id);
            if (entity is null) return;
            entity.Status = status;
            db.SaveChanges();
        }

        public void UpdateRating(int id, int rating)
        {
            using var db = new MediatekaDbContext();
            var entity = db.MediaItems.FirstOrDefault(m => m.Id == id);
            if (entity is null) return;
            entity.Rating = Math.Clamp(rating, 0, 10);
            db.SaveChanges();
        }

        public void ToggleFavorite(int id)
        {
            using var db = new MediatekaDbContext();
            var entity = db.MediaItems.FirstOrDefault(m => m.Id == id);
            if (entity is null) return;
            entity.IsFavorite = !entity.IsFavorite;
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new MediatekaDbContext();
            var entity = db.MediaItems.FirstOrDefault(m => m.Id == id);
            if (entity is null) return;
            // Сезоны и эпизоды удаляются каскадно средствами SQLite (см. OnModelCreating).
            db.MediaItems.Remove(entity);
            db.SaveChanges();
        }

        public bool Exists(string title, int year, int exceptId = 0)
        {
            using var db = new MediatekaDbContext();
            var normalized = title.Trim().ToLowerInvariant();
            return db.MediaItems.Any(m =>
                m.Id != exceptId &&
                m.Title.ToLower() == normalized &&
                m.Year == year);
        }

        // ---- Сезоны и эпизоды -------------------------------------------------

        public int AddSeason(int mediaItemId, int seasonNumber, string? title = null)
        {
            using var db = new MediatekaDbContext();
            var season = new Season
            {
                MediaItemId = mediaItemId,
                SeasonNumber = seasonNumber,
                Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim(),
                // Новый сезон начинается с одной серии, остальные добавляются вручную.
                Episodes = { new Episode { EpisodeNumber = 1, Title = "Серия 1" } }
            };
            db.Seasons.Add(season);
            db.SaveChanges();
            return season.Id;
        }

        public void DeleteSeason(int seasonId)
        {
            using var db = new MediatekaDbContext();
            var season = db.Seasons.Include(s => s.Episodes).FirstOrDefault(s => s.Id == seasonId);
            if (season is null) return;
            db.Seasons.Remove(season);
            db.SaveChanges();
        }

        public int AddEpisode(int seasonId)
        {
            using var db = new MediatekaDbContext();
            var season = db.Seasons.Include(s => s.Episodes).FirstOrDefault(s => s.Id == seasonId);
            if (season is null) return 0;

            var number = season.Episodes.Count == 0 ? 1 : season.Episodes.Max(e => e.EpisodeNumber) + 1;
            var episode = new Episode { SeasonId = seasonId, EpisodeNumber = number, Title = $"Серия {number}" };
            db.Episodes.Add(episode);
            db.SaveChanges();
            return episode.Id;
        }

        public void SaveEpisode(int episodeId, int number, string? title, bool isWatched)
        {
            using var db = new MediatekaDbContext();
            var episode = db.Episodes.FirstOrDefault(e => e.Id == episodeId);
            if (episode is null) return;
            episode.EpisodeNumber = number;
            episode.Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
            episode.IsWatched = isWatched;
            db.SaveChanges();
        }

        public void SetSeasonWatched(int seasonId, bool watched)
        {
            using var db = new MediatekaDbContext();
            var episodes = db.Episodes.Where(e => e.SeasonId == seasonId).ToList();
            foreach (var e in episodes) e.IsWatched = watched;
            db.SaveChanges();
        }

        /// <summary>Сводная статистика для главного экрана.</summary>
        public CatalogStats GetStats()
        {
            using var db = new MediatekaDbContext();
            var items = db.MediaItems.AsNoTracking().ToList();
            var episodes = db.Episodes.AsNoTracking().ToList();

            return new CatalogStats
            {
                Total = items.Count,
                Films = items.Count(i => i.Kind == MediaKind.Film),
                Series = items.Count(i => i.Kind == MediaKind.Series),
                WantToWatch = items.Count(i => i.Status == WatchStatus.WantToWatch),
                Watching = items.Count(i => i.Status == WatchStatus.Watching),
                Watched = items.Count(i => i.Status == WatchStatus.Watched),
                Favorites = items.Count(i => i.IsFavorite),
                EpisodesWatched = episodes.Count(e => e.IsWatched),
                EpisodesTotal = episodes.Count,
                AverageRating = items.Where(i => i.Rating > 0).Select(i => (double)i.Rating).DefaultIfEmpty(0).Average(),
                TotalMinutes = items.Sum(i => i.Duration)
            };
        }
    }

    public class CatalogStats
    {
        public int Total { get; set; }
        public int Films { get; set; }
        public int Series { get; set; }
        public int WantToWatch { get; set; }
        public int Watching { get; set; }
        public int Watched { get; set; }
        public int Favorites { get; set; }
        public int EpisodesWatched { get; set; }
        public int EpisodesTotal { get; set; }
        public double AverageRating { get; set; }
        public int TotalMinutes { get; set; }

        public string TotalHoursDisplay => $"{TotalMinutes / 60:#,0} ч";
        public double AverageRatingDisplay => Math.Round(AverageRating, 1);
        public double WatchedShare => Total == 0 ? 0 : (double)Watched / Total;
    }
}
