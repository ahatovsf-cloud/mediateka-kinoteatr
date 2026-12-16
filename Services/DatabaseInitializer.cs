using System.IO;
using MediatekaKinoteatr.Models;

namespace MediatekaKinoteatr.Services
{
    /// <summary>
    /// Единая точка работы с базой: создание схемы и инициализация демонстрационными данными.
    /// База создаётся при первом запуске приложения (требование 4.6 ТЗ).
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var db = new MediatekaDbContext();
            db.Database.EnsureCreated();
            SeedIfEmpty(db);
        }

        private static void SeedIfEmpty(MediatekaDbContext db)
        {
            if (db.MediaItems.Any()) return;

            var now = DateTime.Now;
            var items = DemoCatalog.Create();
            for (var i = 0; i < items.Count; i++)
            {
                items[i].AddedAt = now.AddDays(-(items.Count - i));
            }

            db.MediaItems.AddRange(items);
            db.SaveChanges();
            db.ChangeTracker.Clear();
        }

        /// <summary>Полная переустановка базы (пункт меню «Сбросить демо-данные»).</summary>
        public static void ResetToDemo()
        {
            using (var db = new MediatekaDbContext())
            {
                db.Database.EnsureDeleted();
            }

            Initialize();
        }

        public static long GetDatabaseSizeBytes()
        {
            try
            {
                var info = new FileInfo(MediatekaDbContext.DatabasePath);
                return info.Exists ? info.Length : 0;
            }
            catch (IOException)
            {
                return 0;
            }
        }
    }
}
