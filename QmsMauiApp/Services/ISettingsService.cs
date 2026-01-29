// Services/ISettingsService.cs
using QmsMauiApp.Services;
using System.Threading.Tasks;

namespace QmsMauiApp.Services
{
    public interface ISettingsService
    {
        Task<string> GetSettingAsync(string key, string defaultValue = "");
        Task SetSettingAsync(string key, string value);
    }
}