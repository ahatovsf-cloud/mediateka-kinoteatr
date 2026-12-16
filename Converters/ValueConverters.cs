using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace MediatekaKinoteatr.Converters
{
    /// <summary>
    /// Кэш постеров: файлы лежат в ресурсах сборки (Assets/Posters/*.jpg).
    /// null-постер заменяется универсальной заглушкой «Нет постера».
    /// </summary>
    public static class ThemePosters
    {
        private const string PackRoot = "pack://application:,,,/Assets/Posters/";

        private static readonly Dictionary<string, BitmapImage?> Cache = new(StringComparer.OrdinalIgnoreCase);
        private static BitmapImage? _placeholder;

        public static BitmapImage? Placeholder
        {
            get
            {
                if (_placeholder is not null) return _placeholder;
                _placeholder = BuildPlaceholder();
                return _placeholder;
            }
        }

        public static BitmapImage? Get(string? file)
        {
            if (string.IsNullOrWhiteSpace(file)) return Placeholder;
            lock (Cache)
            {
                if (Cache.TryGetValue(file, out var cached)) return cached ?? Placeholder;
                BitmapImage? image = null;
                try
                {
                    var uri = new Uri(PackRoot + file, UriKind.Absolute);
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = uri;
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.DecodePixelWidth = 480;
                    bmp.EndInit();
                    bmp.Freeze();
                    image = bmp;
                }
                catch (Exception ex) when (ex is IOException or NotSupportedException or UriFormatException)
                {
                    image = null;
                }
                Cache[file] = image;
                return image ?? Placeholder;
            }
        }

        /// <summary>Заглушка рисуется в памяти: тёмный прямоугольник с ромбом.</summary>
        private static BitmapImage BuildPlaceholder()
        {
            var width = 300; var height = 450;
            var visual = new System.Windows.Media.DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle(
                    new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x1E, 0x20, 0x26)),
                    null, new Rect(0, 0, width, height));
                var pen = new System.Windows.Media.Pen(
                    new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x3A, 0x3E, 0x4A)), 2);
                dc.DrawEllipse(null, pen, new Point(width / 2.0, height / 2.0), 58, 58);
                dc.DrawLine(pen, new Point(width / 2.0 - 18, height / 2.0 - 22), new Point(width / 2.0 + 22, height / 2.0));
                dc.DrawLine(pen, new Point(width / 2.0 + 22, height / 2.0), new Point(width / 2.0 - 18, height / 2.0 + 22));
            }

            var rtb = new RenderTargetBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            rtb.Render(visual);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using var ms = new MemoryStream();
            encoder.Save(ms);
            ms.Position = 0;
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.StreamSource = ms;
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
    }

    /// <summary>Значение PosterFile → BitmapImage (из кэша ресурсов).</summary>
    public class PosterConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => ThemePosters.Get(value as string) ?? ThemePosters.Placeholder;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Оценка 1..10 → число закрашенных звёзд (0 при отсутствии оценки).</summary>
    public class RatingToStarsConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var rating = value is int i ? i : 0;
            return Math.Clamp((int)Math.Ceiling(rating / 2.0), 0, 5);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>bool → Visibility; параметр "Invert" меняет поведение.</summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var flag = value is true;
            if (string.Equals(parameter as string, "Invert", StringComparison.OrdinalIgnoreCase)) flag = !flag;
            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Умножение числа на коэффициент из параметра (для прогресс-баров).</summary>
    public class RatioConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not int v) return 0d;
            var factor = parameter is string s && double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 1d;
            return v * factor;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Оценка 1..10 → список кистей для пяти звёзд на плитке.</summary>
    public class StarsListConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var rating = value is int i ? i : 0;
            var filled = Math.Clamp((int)Math.Round(rating / 2.0), 0, 5);
            var on = System.Windows.Application.Current?.TryFindResource("GoldBrush") as System.Windows.Media.Brush
                     ?? System.Windows.Media.Brushes.Gold;
            var off = System.Windows.Application.Current?.TryFindResource("BorderBrush") as System.Windows.Media.Brush
                      ?? System.Windows.Media.Brushes.Gray;

            var list = new List<System.Windows.Media.Brush>(5);
            for (var s = 0; s < 5; s++) list.Add(s < filled ? on : off);
            return list;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Объект не null → Visible (для блоков, зависящих от выбранной сущности).</summary>
    public class NotNullToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is null ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Количество 0 → Visible (подсказка «список пуст»), иначе Collapsed.</summary>
    public class ZeroToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var count = value is int i ? i : 0;
            return count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Непустая строка → Visible (для плашек с ошибками).</summary>
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Ключ статуса просмотра → подпись на плитке.</summary>
    public class StatusTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            (value as string) switch
            {
                "Watched" => "Просмотрено",
                "Watching" => "Смотрю",
                "WantToWatch" => "Хочу посмотреть",
                _ => "—"
            };

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>
    /// Ключ семантического цвета ("Watched", "Success", ...) → кисть из темы.
    /// Тема ещё не загружена на этапе инициализации — тогда возвращается нейтральная кисть.
    /// </summary>
    public class HexColorConverter : IValueConverter
    {
        private static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Watched"] = "SuccessBrush",
            ["Watching"] = "AccentBrush",
            ["WantToWatch"] = "TextMutedBrush",
            ["Success"] = "SuccessBrush",
            ["Error"] = "DangerBrush",
            ["Info"] = "TextMutedBrush",
            ["True"] = "AccentBrush",
            ["False"] = "TextDimBrush"
        };

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var key = value as string ?? string.Empty;
            var fallback = System.Windows.Media.Brushes.Gray;

            if (!Map.TryGetValue(key, out var brushKey)) return fallback;
            if (System.Windows.Application.Current?.TryFindResource(brushKey) is System.Windows.Media.Brush brush)
                return brush;
            return fallback;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
