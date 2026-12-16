using System.Windows.Input;
using System.Windows.Controls;
using MediatekaKinoteatr.ViewModels;

namespace MediatekaKinoteatr.Views
{
    /// <summary>Плитка каталога: клик по постеру открывает карточку.</summary>
    public partial class MediaTile : UserControl
    {
        public MediaTile() => InitializeComponent();

        private void OnTileClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MediaTileViewModel tile && tile.OpenCommand.CanExecute(null))
                tile.OpenCommand.Execute(null);
        }
    }
}
