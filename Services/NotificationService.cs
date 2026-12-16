namespace MediatekaKinoteatr.Services
{
    /// <summary>
    /// Мини-шина уведомлений: любой экран показывает «тост», Shell его отображает.
    /// </summary>
    public class NotificationService
    {
        public event Action<string, ToastKind>? Raised;

        public void Info(string message) => Raised?.Invoke(message, ToastKind.Info);
        public void Success(string message) => Raised?.Invoke(message, ToastKind.Success);
        public void Error(string message) => Raised?.Invoke(message, ToastKind.Error);
    }

    public enum ToastKind
    {
        Info,
        Success,
        Error
    }
}
