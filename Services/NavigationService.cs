namespace MediatekaKinoteatr.Services
{
    /// <summary>
    /// Простая навигация между экранами (схема навигации из проектной документации).
    /// Shell (MainViewModel) подписан на событие и подменяет текущую страницу.
    /// </summary>
    public class NavigationService
    {
        public event Action<object>? Navigated;

        public void NavigateTo(object page) => Navigated?.Invoke(page);
    }
}
