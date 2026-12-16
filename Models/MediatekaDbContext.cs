using Microsoft.EntityFrameworkCore;
using System.IO;

namespace MediatekaKinoteatr.Models
{
    /// <summary>
    /// Контекст Entity Framework Core для SQLite.
    /// Файл базы создаётся автоматически в %LOCALAPPDATA%\Mediateka\mediateka.db
    /// (требование 4.6 ТЗ), поэтому установка отдельной СУБД не нужна.
    /// Имя папки латиницей намеренно: нативная библиотека SQLite не открывает файл,
    /// если в пути есть символы вне текущей ANSI-кодовой страницы.
    /// </summary>
    public class MediatekaDbContext : DbContext
    {
        public MediatekaDbContext()
        {
        }

        /// <summary>Конструктор для тестов и сценариев с явно заданной строкой подключения.</summary>
        public MediatekaDbContext(DbContextOptions<MediatekaDbContext> options) : base(options)
        {
        }

        public DbSet<MediaItem> MediaItems { get; set; } = null!;
        public DbSet<Season> Seasons { get; set; } = null!;
        public DbSet<Episode> Episodes { get; set; } = null!;

        /// <summary>
        /// Путь к файлу базы данных. Вычисляется лениво: если профиль пользователя
        /// недоступен для записи, приложение не падает при загрузке типа — ошибку
        /// обрабатывает вызывающий код.
        /// </summary>
        public static string DatabasePath => _databasePath ??= BuildDatabasePath();

        private static string? _databasePath;

        private static string BuildDatabasePath()
        {
            var folder = TryCreateFolder(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Mediateka"));

            if (folder is null)
            {
                LogStartupError(new IOException("Папка профиля недоступна для записи, используется временный каталог."));
                folder = TryCreateFolder(Path.Combine(Path.GetTempPath(), "Mediateka"))
                         ?? throw new IOException("Не удалось создать каталог для базы данных: нет доступа к профилю и временной папке.");
            }

            return Path.Combine(folder, "mediateka.db");
        }

        /// <summary>Пробует создать папку и проверить запись в неё индикаторным файлом.</summary>
        private static string? TryCreateFolder(string dir)
        {
            try
            {
                Directory.CreateDirectory(dir);
                var probe = Path.Combine(dir, ".write-test");
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return dir;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                LogStartupError(ex);
                return null;
            }
        }

        private static void LogStartupError(Exception ex)
        {
            try
            {
                var log = Path.Combine(Path.GetTempPath(), "mediateka-startup.log");
                File.AppendAllText(log, $"{DateTime.Now:u} :: {ex}{Environment.NewLine}");
            }
            catch (Exception inner) when (inner is IOException or UnauthorizedAccessException)
            {
                // Логирование не должно ронять запуск.
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured) return;
            var connectionString = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                ForeignKeys = true
            }.ToString();
            optionsBuilder.UseSqlite(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MediaItem>(e =>
            {
                e.ToTable("MediaItems");
                e.HasIndex(x => new { x.Title, x.Year });
                e.HasIndex(x => x.Kind);
                e.HasIndex(x => x.Status);
            });

            modelBuilder.Entity<Season>(e =>
            {
                e.ToTable("Seasons");
                // Каскадное удаление: сериал -> сезоны -> эпизоды.
                e.HasOne(s => s.MediaItem)
                    .WithMany(m => m.Seasons)
                    .HasForeignKey(s => s.MediaItemId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(s => new { s.MediaItemId, s.SeasonNumber }).IsUnique();
            });

            modelBuilder.Entity<Episode>(e =>
            {
                e.ToTable("Episodes");
                e.HasOne(ep => ep.Season)
                    .WithMany(s => s.Episodes)
                    .HasForeignKey(ep => ep.SeasonId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(ep => new { ep.SeasonId, ep.EpisodeNumber }).IsUnique();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
