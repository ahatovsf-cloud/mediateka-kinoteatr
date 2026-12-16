namespace MediatekaKinoteatr.Models
{
    /// <summary>
    /// Статус просмотра записи медиатеки (ТЗ, п. 4.1, требование 3).
    /// </summary>
    public enum WatchStatus
    {
        WantToWatch = 0,
        Watching = 1,
        Watched = 2
    }

    /// <summary>
    /// Тип медиа-объекта: фильм или сериал.
    /// </summary>
    public enum MediaKind
    {
        Film = 0,
        Series = 1
    }
}
