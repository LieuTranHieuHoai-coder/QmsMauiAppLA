using Android.Content;
using Microsoft.Maui.Controls.PlatformConfiguration;

[assembly: ExportFont("MaterialIconsOutlinedRegular.otf", Alias = "MaterialIconsOutlinedRegular")]
namespace QmsMauiApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new MainPage();
        }

        public string GetLocalDownloadPathFromFileName(string fileName)
        {
            string downloadDir = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads).AbsolutePath;
            return System.IO.Path.Combine(downloadDir, fileName);
        }

        public string GetLocalDownloadPathFromUrl(string url)
        {
            string fileName = Android.Net.Uri.Parse(url).Path.Split('/').Last();
            return GetLocalDownloadPathFromFileName(fileName);
        }

        public void OpenDownloads()
        {
            Platform.CurrentActivity.StartActivity(new Intent(Android.App.DownloadManager.ActionViewDownloads));
        }
    }
}
