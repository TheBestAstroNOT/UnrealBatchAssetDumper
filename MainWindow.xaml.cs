using CUE4Parse.Compression;
using CUE4Parse.Encryption.Aes;
using CUE4Parse.FileProvider;
using CUE4Parse.UE4.Versions;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace UnrealBatchAssetDumper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string OkText = "Next";
        public List<UserControl> pages = new List<UserControl>()
        {
            new Pages.GameSelect(),
            new Pages.RegexSelect(),
            new Pages.ConsoleOutputControl()
        };
        public int CurrentPageIndex = 0;
        public MainWindow()
        {
            InitializeComponent();
            WizardPage.Content = pages[CurrentPageIndex];
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPageIndex > 0)
            {
                CurrentPageIndex--;
                WizardPage.Content = pages[CurrentPageIndex];
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPageIndex < pages.Count - 1)
            {
                CurrentPageIndex++;
                WizardPage.Content = pages[CurrentPageIndex];
                if (CurrentPageIndex == pages.Count - 1)
                {
                    var gameSelectPage = pages[0] as Pages.GameSelect;
                    var regexSelectPage = pages[1] as Pages.RegexSelect;
                    var consolePage = pages[2] as Pages.ConsoleOutputControl;
                    ZlibHelper.DownloadDll();
                    ZlibHelper.Initialize(ZlibHelper.DLL_NAME);
                    NextButton.Visibility = Visibility.Collapsed;
                    BackButton.Visibility = Visibility.Collapsed;
                    var provider = new DefaultFileProvider(
                    directory: gameSelectPage.PakPathBox.Text,
                    searchOption: SearchOption.TopDirectoryOnly,
                    isCaseInsensitive: true,
                    versions: new VersionContainer((EGame)gameSelectPage.VersionBox.SelectedItem));
                    provider.Initialize();
                    provider.SubmitKey(new CUE4Parse.UE4.Objects.Core.Misc.FGuid(), new CUE4Parse.Encryption.Aes.FAesKey(gameSelectPage.AESBox.Text));
                    provider.PostMount();
                    var outputDir = gameSelectPage.OutPathBox.Text;
                    var files = provider.Files.Values;
                    var includePatterns = regexSelectPage.IncludeItems;
                    var excludePatterns = regexSelectPage.ExcludeItems;

                    var filteredFiles = files
                    .Where(file =>
                    {
                        var path = file.Path;

                        bool matchesInclude = !includePatterns.Any() ||
                            includePatterns.Any(p => Regex.IsMatch(path, p, RegexOptions.IgnoreCase));

                        bool matchesExclude = excludePatterns.Any(p => Regex.IsMatch(path, p, RegexOptions.IgnoreCase));

                        return matchesInclude && !matchesExclude;
                    })
                    .ToList();
                    long totalSizeBytes = filteredFiles.Sum(file => file.Size);
                    long freeSpaceBytes = (new DriveInfo(Path.GetPathRoot(outputDir))).AvailableFreeSpace;
                    MessageBoxResult result = System.Windows.MessageBox.Show("Proceeding will delete everything in your output directory. Are you sure you want to continue?", "Warning", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.No)
                    {
                        CurrentPageIndex--;
                        WizardPage.Content = pages[CurrentPageIndex];
                        NextButton.Visibility = Visibility.Visible;
                        BackButton.Visibility = Visibility.Visible;
                        return;
                    }
                    if (Directory.Exists(outputDir))
                    {
                        Directory.Delete(outputDir, true); // true = delete recursively
                    }

                    // Recreate the empty folder
                    Directory.CreateDirectory(outputDir);
                    if (totalSizeBytes > freeSpaceBytes)
                    {
                        System.Windows.MessageBox.Show($"Not enough free space in {outputDir}. Required: {totalSizeBytes / (1024 * 1024)} MB, Available: {freeSpaceBytes / (1024 * 1024)} MB", "Insufficient Space", MessageBoxButton.OK, MessageBoxImage.Error);
                        CurrentPageIndex--;
                        WizardPage.Content = pages[CurrentPageIndex];
                        NextButton.Visibility = Visibility.Visible;
                        BackButton.Visibility = Visibility.Visible;
                        return;
                    }
                    consolePage.AppendOutput($"Found {filteredFiles.Count} files matching the criteria.");
                    foreach (var file in filteredFiles)
                    {
                        try
                        {
                            var data = provider.SaveAsset(file);
                            string savePath = Path.Combine(outputDir!, file.Path.Replace('/', Path.DirectorySeparatorChar));
                            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
                            File.WriteAllBytes(savePath, data);
                            consolePage.AppendOutput($"Saved file {file.Path} to {savePath}, Size: {file.Size / (1024 * 1024)} MB");
                        }
                        catch (Exception ex)
                        {
                            consolePage.AppendOutput($"Error saving file {file.Path}: {ex.Message}");
                        }
                    }
                    FinishButton.Visibility = Visibility.Visible;
                }
            }
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}