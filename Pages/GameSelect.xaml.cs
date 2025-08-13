using CUE4Parse.UE4.Versions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UnrealBatchAssetDumper.Pages
{
    /// <summary>
    /// Interaction logic for GameSelect.xaml
    /// </summary>
    public partial class GameSelect : UserControl
    {
        public GameSelect()
        {
            InitializeComponent();
            VersionBox.ItemsSource = Enum.GetValues(typeof(EGame));
        }

        private void PakBrowseButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFolderDialog openFolderDialog = new Microsoft.Win32.OpenFolderDialog();
            if (openFolderDialog.ShowDialog() == true)
            {
                PakPathBox.Text = openFolderDialog.FolderName;
            }
        }
        private void OutBrowseButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFolderDialog openFolderDialog = new Microsoft.Win32.OpenFolderDialog();
            if (openFolderDialog.ShowDialog() == true)
            {
               OutPathBox.Text = openFolderDialog.FolderName;
            }
        }
    }
}
