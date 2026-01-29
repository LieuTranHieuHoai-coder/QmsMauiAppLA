using MASMauiApp.Models.QmsModels;
using QMS.Models;
using System.Net.Http.Json; // Dùng extension method cho gọn
using System.Text.Json;     // Dùng System.Text.Json

namespace QmsMauiApp.Business
{
    public class QmsSettingBusiness
    {
        // Singleton HttpClient
        private static readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions _jsonOptions;

        static QmsSettingBusiness()
        {
            _httpClient = new HttpClient
            {
                // BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl), // Nên set ở đây nếu URL cố định
                Timeout = TimeSpan.FromSeconds(30)
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public QmsSettingBusiness() { }

        // Helper method để gọi API chung
        private async Task<T?> GetFromApi<T>(string url) where T : class
        {
            try
            {
                using var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    // Đọc từ Stream để tối ưu RAM
                    using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    // Kiểm tra stream rỗng
                    if (stream.Length == 0) return null;

                    return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions).ConfigureAwait(false);
                }
                return null;
            }
            catch
            {
                // Log lỗi nếu cần, ở đây return null để UI xử lý
                return null;
            }
        }

        public async Task<List<xFactory>?> GetSites()
        {
            var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/qc/master/GetSites";
            return await GetFromApi<List<xFactory>>(url);
        }

        public async Task<List<xFactory>?> GetFactories(string site)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/qc/master/GetFactories/{site}";
            return await GetFromApi<List<xFactory>>(url);
        }

        public async Task<List<xFactory>?> GetSewLines(string site, string fact)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/qc/master/GetSewLines?site={site}&fty={fact}";
            return await GetFromApi<List<xFactory>>(url);
        }

        public async Task<string> SaveWorkPlace(string site, string fac, string line)
        {
            try
            {
                Global.ObjClass.WorkingSite = site;
                Global.ObjClass.WorkingFactory = fac;
                Global.ObjClass.WorkingLine = line;

                var userid = Global.ObjClass.userid ?? Global.ObjClass.LoggedUser?.Uid ?? "";

                UserWorkPlace userWorkPlace = new UserWorkPlace
                {
                    WorkingSite = site,
                    WorkingFact = fac,
                    WorkingLine = line,
                    Uid = userid
                };

                var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/qc/master/SaveWorkPlace";

                // Dùng PostAsJsonAsync của System.Net.Http.Json gọn nhẹ hơn
                var response = await _httpClient.PostAsJsonAsync(url, userWorkPlace).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    return "Ok";
                }
                return "NotFound";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}