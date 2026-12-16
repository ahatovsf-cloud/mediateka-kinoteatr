using CommunityToolkit.Mvvm.ComponentModel;

namespace MediatekaKinoteatr.ViewModels
{
    /// <summary>
    /// Базовый класс экрана: знает, как обновить свои данные при повторном показе.
    /// </summary>
    public abstract partial class PageViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _title = string.Empty;

        public virtual void OnNavigatedTo()
        {
        }
    }
}
