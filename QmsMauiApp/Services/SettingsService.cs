// Services/SettingsService.cs
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace QmsMauiApp.Services
{
    public class SettingsService : ISettingsService
    {
        public async Task<string> GetSettingAsync(string key, string defaultValue = "")
        {
            return await Task.FromResult(Preferences.Get(key, defaultValue));
        }

        public async Task SetSettingAsync(string key, string value)
        {
            Preferences.Set(key, value);
            await Task.CompletedTask;
        }
    }
}
