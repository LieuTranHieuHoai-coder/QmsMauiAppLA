using QMS.Models;
using QMS.Models.QcModels;
using QmsMauiApp.Models.QmsModels;
using System.Net;
using System.Net.Http.Json; // Dùng extension method
using System.Text.Json;     // Dùng System.Text.Json thay vì Newtonsoft

namespace QmsMauiApp.Business
{
    public class QmsDefectBusiness
    {
        // Singleton HttpClient để tránh lỗi Socket Exhaustion
        private static readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions _jsonOptions;

        static QmsDefectBusiness()
        {
            // Cấu hình HttpClient cơ bản
            var handler = new HttpClientHandler();

            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(30) // Timeout an toàn
            };

            // Cấu hình Json Serializer
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public QmsDefectBusiness() { }

        #region Helper Methods
        private async Task<T?> GetFromApi<T>(string url) where T : class
        {
            try
            {
                using var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    if (stream.Length > 0)
                        return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions).ConfigureAwait(false);
                }
                return null;
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }

        private async Task<HttpResponseMessage> PostToApi(string url, object data)
        {
            return await _httpClient.PostAsJsonAsync(url, data, _jsonOptions).ConfigureAwait(false);
        }

        private string GetCurrentUserId()
        {
            return !string.IsNullOrEmpty(Global.ObjClass.userid)
                   ? Global.ObjClass.userid
                   : Global.ObjClass.LoggedUser?.Uid ?? "";
        }
        #endregion

        // Nhưng tối ưu lại phần parse chuỗi
        public async Task<List<ReturnBtn>?> GetListDefect()
        {
            try
            {
                string apiUrl = "http://qvnqms.qve.com.vn/savedatabase.php";
                var cookies = new CookieContainer();
                cookies.Add(new Uri("http://qvnqms.qve.com.vn"), new Cookie("SITE", "QVN"));
                cookies.Add(new Uri("http://qvnqms.qve.com.vn"), new Cookie("LANGUAGE", "vn"));

                using var handler = new HttpClientHandler { CookieContainer = cookies };
                using var client = new HttpClient(handler);

                var form = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string,string>("func","SelectQCMaintainPart"),
                });

                var message = await client.PostAsync(apiUrl, form).ConfigureAwait(false);

                if (message.IsSuccessStatusCode)
                {
                    var result = await message.Content.ReadAsStringAsync().ConfigureAwait(false);

                    string[] arrBtn = result.Split('"', '\n', '[', ']', '{', '}', ':');

                    var list = new List<ReturnBtn>();
                    for (int i = 10; i < arrBtn.Length; i += 20)
                    {
                        if (!string.IsNullOrEmpty(arrBtn[i]))
                        {
                            var btn = new ReturnBtn
                            {
                                DefectBtn = Uri.UnescapeDataString(System.Text.RegularExpressions.Regex.Unescape(arrBtn[i])),
                                xID = arrBtn[i + 10]
                            };
                            list.Add(btn);
                        }
                    }
                    return list;
                }
                Global.ObjClass.errorMes = "List Defect Empty";
                return null;
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }

        public async Task<List<xDefectCause>?> GetDefectCode(int id)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetParentDefect?site={Global.ObjClass.WorkingSite}";
            var list = await GetFromApi<List<xDefectCause>>(url);

            if (list != null)
            {
                return list.Where(x => x.ParentID == id).ToList();
            }

            Global.ObjClass.errorMes = "List Defect Code Empty";
            return null;
        }

        public async Task<List<DirectionDefect>?> GetDirectDefect()
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetDirectDefect";
            var list = await GetFromApi<List<DirectionDefect>>(url);

            if (list == null) Global.ObjClass.errorMes = "List Defect Direction Empty";
            return list;
        }

        public async Task<List<ReturnBtn>?> GetReturnBtns()
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetReturnBtns?site={Global.ObjClass.WorkingSite}";
            var list = await GetFromApi<List<ReturnBtn>>(url);

            if (list == null) Global.ObjClass.errorMes = "List Defect ReturnBtn Empty";
            return list;
        }

        public async Task<List<DirectionDefect>?> GetDirectionDefectBySite(string site)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetDirectDefectBySite?site={site}";
            var list = await GetFromApi<List<DirectionDefect>>(url);

            if (list == null) Global.ObjClass.errorMes = "List Defect Direction Empty";
            return list;
        }

        // Gộp logic ShowDefectList và ShowDefectListSemi vì giống hệt nhau 99%
        public async Task<List<DefectPositionView>?> ShowDefectList(string qr)
        {
            return await ShowDefectListInternal(qr);
        }

        public async Task<List<DefectPositionView>?> ShowDefectListSemi(string qr)
        {
            // Logic giống hệt ShowDefectList trong code gốc
            return await ShowDefectListInternal(qr);
        }

        private async Task<List<DefectPositionView>?> ShowDefectListInternal(string qr)
        {
            try
            {
                var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetDefectPositions/{qr}";
                using var response = await _httpClient.GetAsync(url).ConfigureAwait(false);

                if (response.StatusCode == HttpStatusCode.NotFound || response.ReasonPhrase == "Not Found")
                {
                    Global.ObjClass.errorMes = "List Defect Empty";
                    return null;
                }

                if (response.IsSuccessStatusCode)
                {
                    using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    var list = await JsonSerializer.DeserializeAsync<List<DefectPositionView>>(stream, _jsonOptions).ConfigureAwait(false);

                    if (list == null || !list.Any())
                    {
                        Global.ObjClass.errorMes = "Áo chưa bắt lỗi";
                        return null;
                    }

                    // Tối ưu string concatenation bằng StringBuilder hoặc format
                    foreach (var item in list)
                    {
                        string separator = (item.ReasonVN?.Length > 15) ? "\n " : " ";
                        string aoType = item.ImageID == "Front" ? "Áo chính" : "Áo lót";

                        item.ImageID = $"- {item.DefineCode} - {aoType} - {item.PartNameVN} - \n{item.viVN} - {separator}{item.ReasonVN}";
                    }

                    return list.Where(x => x.Status == "A").ToList();
                }

                Global.ObjClass.errorMes = "Áo chưa bắt lỗi";
                return null;
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }

        public async Task<int> DeleteDefect(DefectPositionView item)
        {
            try
            {
                var urlDelPos = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/DeleteDefectPosition/{item.xID}";
                using var resPos = await _httpClient.GetAsync(urlDelPos).ConfigureAwait(false);

                if (resPos.IsSuccessStatusCode)
                {
                    // Fire-and-forget delete image để tăng tốc UI
                    var urlDelImg = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/DeleteImage?xID={item.xIDImg}";
                    _ = _httpClient.GetAsync(urlDelImg);
                    return 1;
                }
                return 0;
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return -1;
            }
        }

        public async Task<xDefectImage?> GetImage(string dpid)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetDefectImage/{dpid}";
            var img = await GetFromApi<xDefectImage>(url);
            if (img != null) Global.ObjClass.xDefectImage = img;
            return img;
        }

        // Tối ưu PassDefect: Gom nhóm request
        public async Task<string> PassDefect(List<DefectPositionView> defectPositionViews)
        {
            return await PassDefectInternal(defectPositionViews, isSemi: false);
        }

        public async Task<string> PassDefectSemi(List<DefectPositionView> defectPositionViews)
        {
            return await PassDefectInternal(defectPositionViews, isSemi: true);
        }

        private async Task<string> PassDefectInternal(List<DefectPositionView> list, bool isSemi)
        {
            try
            {
                string uid = GetCurrentUserId();
                string qr = Global.ObjClass.QcQrCode;

                // Lọc danh sách cần xử lý trước
                var itemsToProcess = list.Where(x => x.Status == "A" && x.ProcStatus == "D").ToList();

                // Lấy Pcode 1 lần duy nhất (giả sử các lỗi cùng 1 QR thì cùng Pcode)
                string pcode = "0";
                if (itemsToProcess.Any())
                {
                    var pcodeUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetPcode/{qr}";
                    var processList = await GetFromApi<List<xProductionProcess>>(pcodeUrl);
                    if (processList != null && processList.Any())
                    {
                        pcode = processList[0].Pcode.ToString();
                    }
                }

                // Xử lý song song các item (Task.WhenAll) để tăng tốc độ thay vì loop await
                var tasks = itemsToProcess.Select(async item =>
                {
                    var urlSetF = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/SetDefectPointF?xID={item.xID}&user={uid}&xIDImg={item.xIDImg}";
                    await _httpClient.GetAsync(urlSetF).ConfigureAwait(false);

                    if (pcode != "0")
                    {
                        var detail = new DetailQcQrCode
                        {
                            Pcode = pcode,
                            QrCode = qr,
                            UId = uid,
                            CreateBy = uid,
                            Status = "Pass"
                        };

                        await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/DetailQcQrCode", detail);

                        var urlDelImg = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/DeleteImage?xID={item.xIDImg}";
                        await _httpClient.GetAsync(urlDelImg).ConfigureAwait(false);
                    }
                });

                await Task.WhenAll(tasks);

                // Check lại danh sách lỗi
                var urlCheck = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetDefectPositions/{qr}";
                using var resCheck = await _httpClient.GetAsync(urlCheck).ConfigureAwait(false);

                if (resCheck.StatusCode == HttpStatusCode.NotFound || resCheck.ReasonPhrase == "Not Found")
                {
                    var endpoint = isSemi ? "SetPassStatusSemi" : "SetPassStatus";
                    var urlSetPass = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/{endpoint}?qr={qr}&user={uid}";

                    using var resPass = await _httpClient.GetAsync(urlSetPass).ConfigureAwait(false);
                    if (resPass.IsSuccessStatusCode)
                    {
                        return "linkscan";
                    }
                }
                return "passdefect";
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }

        public async Task<string> PassC()
        {
            try
            {
                string uid = GetCurrentUserId();
                var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/SetBrokenStatus?qr={Global.ObjClass.QcQrCode}&user={uid}";

                using var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
                return response.IsSuccessStatusCode ? "PassC" : "PassFail";
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }

        public async Task<string> ReturnDefect(DefectPositionView refresh)
        {
            return await ReturnDefectInternal(refresh, isSemi: false);
        }

        public async Task<string> ReturnDefectSemi(DefectPositionView refresh)
        {
            return await ReturnDefectInternal(refresh, isSemi: true);
        }

        private async Task<string> ReturnDefectInternal(DefectPositionView refresh, bool isSemi)
        {
            try
            {
                string uid = GetCurrentUserId();
                var defect = new DefectProcessStatus
                {
                    ProcessPerson = uid,
                    LastProcessPerson = uid,
                    Id = refresh.Id,
                    DefectId = refresh.xID
                };

                var res = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/SaveDefectProcess", defect);

                if (res.IsSuccessStatusCode)
                {
                    string qr = Global.ObjClass.QcQrCode;
                    // Chạy ngầm logic đếm lại Rework
                    _ = Task.Run(async () =>
                    {
                        string pcode = isSemi ? await GetPcodeSemi(qr) : await GetPcode(qr);
                        if (!string.IsNullOrEmpty(pcode))
                        {
                            if (isSemi) await CountReworkSemi(pcode); else await CountRework(pcode);
                        }
                    });

                    return "Ok";
                }
                return "Fail";
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.ToString();
                return ex.Message;
            }
        }

        public async Task<string> GetPcode(string qrcode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetPcode/{qrcode}";
            var list = await GetFromApi<List<xProductionProcess>>(url);
            return list != null && list.Any() ? list[0].Pcode.ToString() : null;
        }

        public async Task<string> GetPcodeSemi(string qrcode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetPcodeSemi/{qrcode}";
            var list = await GetFromApi<List<xProductionProcess>>(url);
            return list != null && list.Any() ? list[0].Pcode.ToString() : null;
        }

        public async Task<int> UpdateRePrint(string id)
        {
            return await UpdateRePrintInternal(id, isSemi: false);
        }

        public async Task<int> UpdateRePrintSemi(string id)
        {
            return await UpdateRePrintInternal(id, isSemi: true);
        }

        private async Task<int> UpdateRePrintInternal(string id, bool isSemi)
        {
            try
            {
                string endpoint = isSemi ? "UpdateRePrintSemi" : "UpdateRePrint";
                var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/{endpoint}/{id}";
                using var res = await _httpClient.GetAsync(url).ConfigureAwait(false);
                return res.IsSuccessStatusCode ? 200 : 404;
            }
            catch { return 404; }
        }

        public async Task<List<xProductionProcess>?> GetPcodeByQr(string qrcode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetPcode/{qrcode}";
            return await GetFromApi<List<xProductionProcess>>(url);
        }

        public async Task<List<xProductionProcess>?> GetPcodeByQrSemi(string qrcode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetPcodeSemi/{qrcode}";
            return await GetFromApi<List<xProductionProcess>>(url);
        }

        public async Task<int> UpdatePcode(string pcode, string qr)
        {
            try
            {
                var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/UpdatePcode?pcode={pcode}&qr={qr}";
                using var res = await _httpClient.GetAsync(url).ConfigureAwait(false);
                return res.IsSuccessStatusCode ? 200 : 404;
            }
            catch { return 404; }
        }

        public async Task<int> CountRework(string pcode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/CountRework/{pcode}";
            var process = await GetFromApi<xProductionProcess>(url);
            return process?.Rework ?? (process != null ? 0 : -1);
        }

        public async Task<int> CountReworkSemi(string pcode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/CountReworkSemi/{pcode}";
            var process = await GetFromApi<xProductionProcess>(url);
            return process?.Rework ?? (process != null ? 0 : -1);
        }

        public async Task<xProductionProcess?> GetProductionProcess(string qrcode)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetProductionProcess/{qrcode}";
            return await GetFromApi<xProductionProcess>(url);
        }
    }
}