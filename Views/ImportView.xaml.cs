using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using MediatekaKinoteatr.ViewModels;

namespace MediatekaKinoteatr.Views
{
    /// <summary>Экран импорта CSV: диалог выбора файла живёт во View, а не во ViewModel.</summary>
    public partial class ImportView : UserControl
    {
        public ImportView()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is not CsvImportViewModel vm) return;

            vm.SetFilePicker(() =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Выберите CSV-файл со списком фильмов",
                    Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                    CheckFileExists = true
                };
                return dialog.ShowDialog(Window.GetWindow(this)) == true ? dialog.FileName : null;
            });
        }
    }
}
