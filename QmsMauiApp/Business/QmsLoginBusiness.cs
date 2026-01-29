using MASMauiApp.Models.QmsModels;
using QMS.Models.PermitModels;
using QmsMauiApp.Models.QmsModels;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json; // Sử dụng System.Text.Json thay vì Newtonsoft để tối ưu bộ nhớ
using System.Threading.Tasks;

namespace QmsMauiApp.Business
{
    public class QmsLoginBusiness
    {
        // Sử dụng Singleton HttpClient để tránh lỗi Socket Exhaustion và tối ưu tài nguyên
        private static readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions _jsonOptions;

        static QmsLoginBusiness()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(20) // Tăng timeout lên 20s cho mạng yếu
            };

            // Cấu hình Json đọc không phân biệt hoa thường
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public QmsLoginBusiness() { }

        #region Helper Methods (Core API Call)
        private async Task<T?> GetFromApi<T>(string url) where T : class
        {
            try
            {
                // ConfigureAwait(false) giúp tránh Deadlock UI khi thư viện chạy ngầm
                using var response = await _httpClient.GetAsync(url).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    // Đọc trực tiếp từ Stream giúp tiết kiệm RAM (tránh load cả cục string to vào bộ nhớ)
                    using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions).ConfigureAwait(false);
                }

                Console.WriteLine($"API Error: {url} returned {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception calling {url}: {ex.Message}");
                return null;
            }
        }
        #endregion

        #region Business Logic
        public async Task<int> GetPermision(int id)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/getperm/{id}";
            var perms = await GetFromApi<List<AdminGroupPerm>>(url);

            if (perms != null)
            {
                Global.ObjClass.Permisions = perms;
                return 1;
            }
            return 0;
        }

        public async Task<int> SetWorkPlace(string uid)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/qc/master/GetUserWorkPlace/{uid}";
            var place = await GetFromApi<UserWorkPlace>(url);

            if (place != null)
            {
                Global.ObjClass.WorkingFactory = place.WorkingFact;
                Global.ObjClass.WorkingSite = place.WorkingSite;
                Global.ObjClass.WorkingLine = place.WorkingLine;
                return 1;
            }
            return 0;
        }

        public async Task<Models.QmsModels.Version?> CheckVersion()
        {
            var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/CheckVersion";
            return await GetFromApi<Models.QmsModels.Version>(url);
        }

        public async Task<string> Login(string authorCode, string uid = null, string pw = null)
        {
            try
            {
                // Bước 1: Login bằng Hash Code (Ưu tiên cao nhất)
                var user = await TryLoginWithAuthorCode(authorCode);
                if (user != null) return await ProcessSuccessfulLogin(user);

                // Bước 2: Login bằng User/Pass (Nếu có nhập)
                if (!string.IsNullOrEmpty(uid) && !string.IsNullOrEmpty(pw))
                {
                    var localUser = await TryLocalLogin(uid, pw);
                    if (localUser != null) return await ProcessSuccessfulLogin(localUser);
                }

                // Bước 3: Login bằng Code (Dự phòng)
                var codeUser = await TryLoginByCode(authorCode);
                if (codeUser != null) return await ProcessSuccessfulLogin(codeUser);

                return "Not Found";
            }
            catch (Exception ex)
            {
                // Trả về lỗi để UI hiển thị thay vì crash app
                return $"Lỗi kết nối: {ex.Message}";
            }
        }

        private async Task<xUser?> TryLoginWithAuthorCode(string authorCode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/login/{authorCode}";
            return await GetFromApi<xUser>(url);
        }

        private async Task<Employee?> TryLocalLogin(string uid, string pw)
        {
            var endpoint = $"/login/LoginByHash?uid={uid}&pw={pw}";
            return await TryWithFallbackServer<Employee>(endpoint);
        }

        private async Task<Employee?> TryLoginByCode(string authorCode)
        {
            var endpoint = $"/login/loginbycode?code={authorCode}";
            return await TryWithFallbackServer<Employee>(endpoint);
        }

        // Logic tự động chuyển server nếu server chính chết
        private async Task<T?> TryWithFallbackServer<T>(string endpoint) where T : class
        {
            // 1. Thử server chính
            var primaryUrl = $"{Global.ApiUrls.apiLocal.TrimEnd('/')}{endpoint}";
            var result = await GetFromApi<T>(primaryUrl);
            if (result != null) return result;

            // 2. Thử server dự phòng (LA)
            Console.WriteLine("Switching to backup server (LA)...");
            var backupUrl = $"{Global.ApiUrls.apiLocalLA.TrimEnd('/')}{endpoint}";
            return await GetFromApi<T>(backupUrl);
        }

        private async Task<string> ProcessSuccessfulLogin(object user)
        {
            string empIdForUpdate = "";

            if (user is xUser xUser)
            {
                Global.ObjClass.LoggedUser = xUser;
                Global.ObjClass.userid = xUser.Uid?.ToString();
                Global.ObjClass.FullName = xUser.Fullname;
                empIdForUpdate = xUser.Uid?.ToString() ?? "";

                // CHẠY SONG SONG: Lấy quyền và Vị trí cùng lúc để tiết kiệm thời gian chờ
                var taskPerm = GetPermision(xUser.Id);
                var taskWork = SetWorkPlace(xUser.Uid);
                await Task.WhenAll(taskPerm, taskWork);
            }
            else if (user is Employee employee)
            {
                Global.ObjClass.userid = employee.EmpID;
                Global.ObjClass.FullName = employee.EmpName;
                empIdForUpdate = employee.EmpID;

                await SetWorkPlace(employee.EmpID);
            }

            // Lấy thêm thông tin chi tiết nhân viên (Nếu cần)
            if (!string.IsNullOrEmpty(empIdForUpdate))
            {
                var url = $"{Global.ApiUrls.qmsApiUrl.TrimEnd('/')}/cutting/GetEmployees?user={empIdForUpdate}";
                var empDetail = await GetFromApi<Employee>(url);
                if (empDetail != null)
                {
                    Global.ObjClass.FullName = empDetail.EmpName;
                }
            }

            return "Ok";
        }
        #endregion
    }
}