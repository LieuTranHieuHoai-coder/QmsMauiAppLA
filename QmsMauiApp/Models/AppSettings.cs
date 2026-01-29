
// Models/AppSettings.cs
using QmsMauiApp.Services;

namespace QmsMauiApp.Models
{
    public static class AppSettings
    {
        private static ISettingsService _settingsService;

        public static void Initialize(ISettingsService settingsService)
        {
            _settingsService = settingsService;
            _ = LoadSettingsAsync();
        }

        public static string QmsApiUrl { get; set; } = "http://eip.qve.com.vn:9999";
        public static string ApiLocal { get; set; } = "http://cloud.qve.com.vn:7070/api";
        public static string ApiLocalLA { get; set; } = "http://192.168.1.20:5000/api";

        private static async Task LoadSettingsAsync()
        {
            if (_settingsService != null)
            {
                QmsApiUrl = await _settingsService.GetSettingAsync("QmsApiUrl", "http://eip.qve.com.vn:9999");
                ApiLocal = await _settingsService.GetSettingAsync("ApiLocal", "http://cloud.qve.com.vn:7070/api");
                ApiLocalLA = await _settingsService.GetSettingAsync("ApiLocalLA", "http://192.168.1.20:5000/api");
            }
        }

        public static async Task SaveSettingsAsync()
        {
            if (_settingsService != null)
            {
                await _settingsService.SetSettingAsync("QmsApiUrl", QmsApiUrl);
                await _settingsService.SetSettingAsync("ApiLocal", ApiLocal);
                await _settingsService.SetSettingAsync("ApiLocalLA", ApiLocalLA);
            }
        }

    }
}