using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using MediatekaKinoteatr.Models;

namespace MediatekaKinoteatr.Services
{
    /// <summary>Строка CSV-файла с фильмом.</summary>
    public class CsvFilmRow
    {
        public string? Title { get; set; }
        public string? Year { get; set; }
        public string? Genre { get; set; }
        public string? Director { get; set; }
        public string? Duration { get; set; }
        public string? Rating { get; set; }
        public string? Description { get; set; }
    }

    /// <summary>Результат импорта одной строки — для журнала в окне импорта.</summary>
    public class ImportLogEntry
    {
        public int LineNumber { get; init; }
        public string Title { get; init; } = string.Empty;
        public ImportOutcome Outcome { get; init; }
        public string Message { get; init; } = string.Empty;

        public bool IsSuccess => Outcome == ImportOutcome.Imported;
    }

    public enum ImportOutcome
    {
        Imported,
        Duplicate,
        Invalid
    }

    public class ImportResult
    {
        public List<ImportLogEntry> Entries { get; } = new();
        public int ImportedCount => Entries.Count(e => e.Outcome == ImportOutcome.Imported);
        public int DuplicateCount => Entries.Count(e => e.Outcome == ImportOutcome.Duplicate);
        public int InvalidCount => Entries.Count(e => e.Outcome == ImportOutcome.Invalid);
        public bool HasErrors => DuplicateCount > 0 || InvalidCount > 0;
    }

    /// <summary>
    /// Импорт фильмов из CSV (требование 4.1, п.6 ТЗ).
    /// Проверка дубликатов выполняется по паре «название + год».
    /// Некорректные строки не прерывают импорт: они попадают в журнал с причиной.
    /// </summary>
    public class CsvImportService
    {
        private static readonly string[] TitleAliases = { "title", "name", "название", "фильм" };
        private static readonly string[] YearAliases = { "year", "год", "год выпуска" };
        private static readonly string[] GenreAliases = { "genre", "жанр" };
        private static readonly string[] DirectorAliases = { "director", "режиссёр", "режиссер" };
        private static readonly string[] DurationAliases = { "duration", "длительность", "хронометраж", "минуты" };
        private static readonly string[] RatingAliases = { "rating", "оценка", "рейтинг" };
        private static readonly string[] DescriptionAliases = { "description", "описание", "аннотация" };

        private readonly MediaRepository _repository;

        public CsvImportService(MediaRepository repository) => _repository = repository;

        /// <summary>Демонстрационный CSV рядом с проектом: для проверки импорта без подготовки файла.</summary>
        public static string DefaultSamplePath =>
            Path.Combine(AppContext.BaseDirectory, "Assets", "sample-import.csv");

        public List<CsvFilmRow> Preview(string path, int max = 100)
        {
            var rows = new List<CsvFilmRow>();
            foreach (var record in ReadRecords(path))
            {
                if (rows.Count >= max) break;
                rows.Add(record.row);
            }
            return rows;
        }

        public ImportResult Import(string path)
        {
            var result = new ImportResult();

            foreach (var (row, lineNumber) in ReadRecords(path))
            {
                var title = row.Title?.Trim();
                if (string.IsNullOrWhiteSpace(title))
                {
                    result.Entries.Add(new ImportLogEntry
                    {
                        LineNumber = lineNumber,
                        Outcome = ImportOutcome.Invalid,
                        Message = "Пустое название — строка пропущена."
                    });
                    continue;
                }

                if (!TryParseYear(row.Year, out var year))
                {
                    result.Entries.Add(new ImportLogEntry
                    {
                        LineNumber = lineNumber,
                        Title = title,
                        Outcome = ImportOutcome.Invalid,
                        Message = $"Некорректный год «{row.Year}» — строка пропущена."
                    });
                    continue;
                }

                if (_repository.Exists(title, year))
                {
                    result.Entries.Add(new ImportLogEntry
                    {
                        LineNumber = lineNumber,
                        Title = title,
                        Outcome = ImportOutcome.Duplicate,
                        Message = $"Дубликат: «{title}» ({year}) уже есть в каталоге."
                    });
                    continue;
                }

                var item = new MediaItem
                {
                    Kind = MediaKind.Film,
                    Title = title,
                    Year = year,
                    Genre = NullIfEmpty(row.Genre),
                    Director = NullIfEmpty(row.Director),
                    Duration = ParseIntOrZero(row.Duration),
                    Rating = Math.Clamp(ParseIntOrZero(row.Rating), 0, 10),
                    Description = NullIfEmpty(row.Description),
                    Status = WatchStatus.WantToWatch
                };

                try
                {
                    _repository.Save(item);
                    result.Entries.Add(new ImportLogEntry
                    {
                        LineNumber = lineNumber,
                        Title = title,
                        Outcome = ImportOutcome.Imported,
                        Message = $"Добавлен «{title}» ({year})."
                    });
                }
                catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
                {
                    result.Entries.Add(new ImportLogEntry
                    {
                        LineNumber = lineNumber,
                        Title = title,
                        Outcome = ImportOutcome.Invalid,
                        Message = $"Ошибка записи в базу: {ex.Message}"
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// Читает CSV, подставляя заголовки по псевдонимам (рус/англ).
        /// Разделитель определяется автоматически из первой строки.
        /// </summary>
        private static IEnumerable<(CsvFilmRow row, int line)> ReadRecords(string path)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null,
                BadDataFound = null,
                TrimOptions = TrimOptions.Trim,
                DetectDelimiter = true,
                PrepareHeaderForMatch = args => args.Header.Trim().ToLowerInvariant()
            };

            using var reader = new StreamReader(path, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            using var csv = new CsvReader(reader, config);

            if (!csv.Read()) yield break;
            csv.ReadHeader();
            var headers = csv.HeaderRecord ?? Array.Empty<string>();

            int IndexOf(string[] aliases)
            {
                for (var i = 0; i < headers.Length; i++)
                {
                    var h = headers[i].Trim().ToLowerInvariant();
                    if (aliases.Contains(h)) return i;
                }
                return -1;
            }

            var iTitle = IndexOf(TitleAliases);
            if (iTitle < 0) iTitle = 0; // если заголовков нет — считаем первую колонку названием
            var iYear = IndexOf(YearAliases);
            var iGenre = IndexOf(GenreAliases);
            var iDirector = IndexOf(DirectorAliases);
            var iDuration = IndexOf(DurationAliases);
            var iRating = IndexOf(RatingAliases);
            var iDescription = IndexOf(DescriptionAliases);

            string? Get(int index) => index < 0 || index >= csv.Parser.Count ? null : csv.Parser[index];

            while (csv.Read())
            {
                var line = (int)(csv.Parser.Row);
                yield return (new CsvFilmRow
                {
                    Title = Get(iTitle),
                    Year = Get(iYear),
                    Genre = Get(iGenre),
                    Director = Get(iDirector),
                    Duration = Get(iDuration),
                    Rating = Get(iRating),
                    Description = Get(iDescription)
                }, line);
            }
        }

        private static bool TryParseYear(string? raw, out int year)
        {
            year = 0;
            if (string.IsNullOrWhiteSpace(raw)) return false;
            // Отрезаем «2023г.» и подобные хвосты.
            var digits = new string(raw.Where(char.IsDigit).ToArray());
            if (digits.Length != 4) return false;
            if (!int.TryParse(digits, out var parsed)) return false;
            if (parsed is < 1895 or > 2100) return false;
            year = parsed;
            return true;
        }

        private static int ParseIntOrZero(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0;
            var digits = new string(raw.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out var value) ? value : 0;
        }

        private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
