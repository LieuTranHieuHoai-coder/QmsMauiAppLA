using QMS.Models;
using QMS.Models.QcModels;
using QmsMauiApp.Models.QmsModels;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace QmsMauiApp.Business
{
    public class QmsQcJobBusiness
    {
        // Sử dụng Singleton để tối ưu kết nối và bộ nhớ
        private static readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions _jsonOptions;

        static QmsQcJobBusiness()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30) // Set timeout 30s để tránh treo app quá lâu
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true, // Không phân biệt hoa thường khi map field
                WriteIndented = false
            };
        }

        public QmsQcJobBusiness() { }

        #region Helper Methods (Core)

        /// <summary>
        /// Hàm Generic để GET dữ liệu từ API, đọc trực tiếp từ Stream giúp tiết kiệm RAM
        /// </summary>
        private async Task<T?> GetFromApi<T>(string url) where T : class
        {
            try
            {
                using var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    if (stream.Length > 0)
                    {
                        return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions).ConfigureAwait(false);
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Hàm Generic để POST dữ liệu lên API
        /// </summary>
        private async Task<HttpResponseMessage> PostToApi(string url, object data)
        {
            return await _httpClient.PostAsJsonAsync(url, data, _jsonOptions).ConfigureAwait(false);
        }

        /// <summary>
        /// Lấy User ID hiện tại (Ưu tiên Userid -> LoggedUser -> Rỗng)
        /// </summary>
        private string GetCurrentUserId()
        {
            if (!string.IsNullOrEmpty(Global.ObjClass.userid))
                return Global.ObjClass.userid;

            if (Global.ObjClass.LoggedUser != null && !string.IsNullOrEmpty(Global.ObjClass.LoggedUser.Uid))
                return Global.ObjClass.LoggedUser.Uid;

            return "";
        }

        #endregion

        #region Business Methods

        public async Task<List<QMS.ViewModels.xPBSOrderManuMainView>?> GetStyle(string line)
        {
            try
            {
                var url = $"{Global.ApiUrls.qmsApiUrl}/qc/buyplan/GetStyleBySewingLine?line={line}";
                var info = await GetFromApi<List<QMS.ViewModels.xPBSOrderManuMainView>>(url);

                if (info != null)
                {
                    // Logic xử lý cắt chuỗi Style giữ nguyên như cũ
                    foreach (var item in info)
                    {
                        if (!string.IsNullOrEmpty(item.Style))
                        {
                            var temp = item.Style;
                            if (item.Style.Contains("-"))
                            {
                                temp = item.Style.Split('-')[0];
                            }

                            if (temp.Length > 8)
                            {
                                temp = temp.Substring(temp.Length - 8, 8);
                            }
                            item.Style = temp;
                        }
                    }
                    return info;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<ButtonColorSize>?> GetColor(string planNo)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/buyplan/GetButtonColor?planno={planNo}";
            return await GetFromApi<List<ButtonColorSize>>(url);
        }

        public async Task<List<ButtonColorSize>?> GetSize(string planNo, string color)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/buyplan/GetButtonSize?planno={planNo}&color={color}";
            return await GetFromApi<List<ButtonColorSize>>(url);
        }

        public async Task<string> PassRFT(string line)
        {
            try
            {
                string uid = GetCurrentUserId();

                xProductionProcess process = new xProductionProcess()
                {
                    WorkNo = "",
                    OriginalFactory = Global.ObjClass.WorkingSite,
                    OperatorFactory = Global.ObjClass.WorkingSite,
                    Floor = Global.ObjClass.WorkingFactory,
                    Customer = Global.ObjClass.Customer,
                    BuyMonth = Global.ObjClass.BuyMonth,
                    Season = Global.ObjClass.Season,
                    OrderNo = Global.ObjClass.QcOrderNo,
                    SewingLine = line,
                    StyleID = 0,
                    Pass = 1,
                    Style = Global.ObjClass.Style,
                    ColorName = Global.ObjClass.ColorName,
                    SizeName = Global.ObjClass.SizeName,
                    Qrcode = DateTime.Now.ToString("yyMMddHHmmssff"),
                    CreateUser = uid,
                    BundleUser = uid,
                    FPass = 1,
                    FDefect = 0,
                    ProdType = Global.ObjClass.ProdType
                };

                var response = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/InsertxProductionProcess", process);
                return response.IsSuccessStatusCode ? "Ok" : "NotFound";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> PassRFTSemi(string line)
        {
            try
            {
                string uid = GetCurrentUserId();

                xProductionProcess process = new xProductionProcess()
                {
                    WorkNo = "",
                    OriginalFactory = Global.ObjClass.WorkingSite,
                    OperatorFactory = Global.ObjClass.WorkingSite,
                    Floor = Global.ObjClass.WorkingFactory,
                    Customer = Global.ObjClass.Customer,
                    BuyMonth = Global.ObjClass.BuyMonth,
                    Season = Global.ObjClass.Season,
                    OrderNo = Global.ObjClass.QcOrderNo,
                    SewingLine = line,
                    StyleID = 0,
                    Pass = 1,
                    Style = Global.ObjClass.Style,
                    ColorName = Global.ObjClass.ColorName,
                    SizeName = Global.ObjClass.SizeName,
                    Qrcode = DateTime.Now.ToString("yyMMddHHmmssff"),
                    CreateUser = uid,
                    BundleUser = uid,
                    FPass = 1,
                    FDefect = 0,
                    ProdType = Global.ObjClass.ProdType
                };

                var response = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/InsertxProductionProcessSemi", process);
                return response.IsSuccessStatusCode ? "Ok" : "NotFound";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> SaveOutsideQty(string line, int sl)
        {
            try
            {
                string uid = GetCurrentUserId();

                xProductionProcess process = new xProductionProcess()
                {
                    WorkNo = "",
                    OriginalFactory = Global.ObjClass.WorkingSite,
                    OperatorFactory = "O",
                    Floor = Global.ObjClass.WorkingFactory,
                    Customer = Global.ObjClass.Customer,
                    BuyMonth = Global.ObjClass.BuyMonth,
                    Season = Global.ObjClass.Season,
                    OrderNo = Global.ObjClass.QcOrderNo,
                    SewingLine = line,
                    StyleID = 0,
                    Pass = 1,
                    Style = Global.ObjClass.Style,
                    ColorName = Global.ObjClass.ColorName,
                    SizeName = Global.ObjClass.SizeName,
                    Qrcode = DateTime.Now.ToString("yyMMddHHmmssff"),
                    CreateUser = uid,
                    BundleUser = uid,
                    FPass = 1,
                    FDefect = 0,
                    ProdType = Global.ObjClass.ProdType
                };

                var response = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/InsertxProductionProcessLoop?sluong={sl}", process);
                return response.IsSuccessStatusCode ? "Ok" : "NotFound";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> ScanDefect(string line, string qrcode, string key)
        {
            try
            {
                // Kiểm tra QR Code tồn tại
                var checkQrUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetDetailQcQrCode/{qrcode}";
                using var checkRes = await _httpClient.GetAsync(checkQrUrl).ConfigureAwait(false);

                if (key == "recheck")
                {
                    if (!checkRes.IsSuccessStatusCode) return "wrongQR";

                    var prodUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetProductionProcess/{qrcode}";
                    var checkDefectStatus = await GetFromApi<xProductionProcess>(prodUrl);

                    if (checkDefectStatus != null)
                    {
                        Global.ObjClass.QcQrCode = qrcode;
                        if (checkDefectStatus.Defect == 1) return "recheck";
                        if (checkDefectStatus.Pass == 1) return "passed";
                        if (checkDefectStatus.Broken == 1) return "broken";
                    }
                    return "recheck";
                }
                else
                {
                    if (!checkRes.IsSuccessStatusCode) return "wrongQR";

                    var prodUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetProductionProcess/{qrcode}";

                    // Gọi API lấy process, đọc full response để check "Not Found" nếu cần
                    using var prodRes = await _httpClient.GetAsync(prodUrl).ConfigureAwait(false);

                    if (prodRes.IsSuccessStatusCode)
                    {
                        using var stream = await prodRes.Content.ReadAsStreamAsync().ConfigureAwait(false);
                        var checkDefectStatus = await JsonSerializer.DeserializeAsync<xProductionProcess>(stream, _jsonOptions).ConfigureAwait(false);

                        if (checkDefectStatus != null)
                        {
                            Global.ObjClass.QcQrCode = qrcode;
                            Global.ObjClass.Pcode = checkDefectStatus.Pcode;
                            if (checkDefectStatus.Defect == 1)
                            {
                                Global.ObjClass.errorMes = $"Tổ: {checkDefectStatus.SewingLine} Mã hàng: {checkDefectStatus.Style} Tháng: {checkDefectStatus.BuyMonth} Màu: {checkDefectStatus.ColorName} Size: {checkDefectStatus.SizeName} Người bắt: {checkDefectStatus.CreateUser}";
                                return "repair";
                            }
                            else
                            {
                                return checkDefectStatus.Qrcode;
                            }
                        }
                    }

                    // Xử lý trường hợp không tìm thấy (Not Found) -> Insert mới
                    if (prodRes.ReasonPhrase == "Not Found" || prodRes.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        Global.ObjClass.QcQrCode = qrcode;
                        string uid = GetCurrentUserId();

                        xProductionProcess process = new xProductionProcess()
                        {
                            WorkNo = "",
                            OriginalFactory = Global.ObjClass.WorkingSite,
                            OperatorFactory = Global.ObjClass.WorkingSite,
                            Floor = Global.ObjClass.WorkingFactory,
                            Customer = Global.ObjClass.Customer,
                            BuyMonth = Global.ObjClass.BuyMonth,
                            Season = Global.ObjClass.Season,
                            OrderNo = Global.ObjClass.QcOrderNo,
                            SewingLine = line,
                            StyleID = 1,
                            Defect = 1,
                            Style = Global.ObjClass.Style,
                            ColorName = Global.ObjClass.ColorName,
                            SizeName = Global.ObjClass.SizeName,
                            Qrcode = Global.ObjClass.QcQrCode,
                            CreateUser = uid,
                            BundleUser = uid,
                            FPass = 1,
                            FDefect = 0,
                            ProdType = Global.ObjClass.ProdType
                        };

                        // Insert ProductionProcess
                        var newRow = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/InsertxProductionProcess", process);

                        if (newRow.IsSuccessStatusCode)
                        {
                            // Đọc Pcode từ kết quả trả về
                            using var rowStream = await newRow.Content.ReadAsStreamAsync().ConfigureAwait(false);
                            var dataNewRow = await JsonSerializer.DeserializeAsync<DetailQcQrCode>(rowStream, _jsonOptions).ConfigureAwait(false);

                            if (dataNewRow != null)
                            {
                                Global.ObjClass.Pcode = int.Parse(dataNewRow.Pcode);
                                DetailQcQrCode qrCode = new DetailQcQrCode()
                                {
                                    Pcode = dataNewRow.Pcode,
                                    QrCode = Global.ObjClass.QcQrCode,
                                    UId = uid,
                                    CreateBy = uid,
                                    Status = "Defect"
                                };

                                // Insert Detail
                                var newDetail = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/DetailQcQrCode", qrCode);
                                return newDetail.IsSuccessStatusCode ? "LinkDefect" : "FailDetail";
                            }
                        }
                        return "Fail";
                    }
                    return "NotFound";
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }

        public async Task<string> ScanDefectSemi(string line, string qrcode, string key)
        {
            try
            {
                // Semi logic không check DetailQcQrCode trước như ScanDefect
                if (key == "recheck-semi")
                {
                    var prodUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetProductionProcessSemi/{qrcode}";
                    var checkDefectStatus = await GetFromApi<xProductionProcess>(prodUrl);

                    if (checkDefectStatus != null)
                    {
                        Global.ObjClass.QcQrCode = qrcode;
                        if (checkDefectStatus.Defect == 1) return "recheck-semi";
                        if (checkDefectStatus.Pass == 1) return "passed";
                        if (checkDefectStatus.Broken == 1) return "broken";
                    }
                    return "recheck-semi";
                }
                else
                {
                    var prodUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetProductionProcessSemi/{qrcode}";
                    using var prodRes = await _httpClient.GetAsync(prodUrl).ConfigureAwait(false);

                    if (prodRes.IsSuccessStatusCode)
                    {
                        using var stream = await prodRes.Content.ReadAsStreamAsync().ConfigureAwait(false);
                        var checkDefectStatus = await JsonSerializer.DeserializeAsync<xProductionProcess>(stream, _jsonOptions).ConfigureAwait(false);

                        if (checkDefectStatus != null)
                        {
                            Global.ObjClass.QcQrCode = qrcode;
                            Global.ObjClass.Pcode = checkDefectStatus.Pcode;
                            if (checkDefectStatus.Defect == 1)
                            {
                                Global.ObjClass.errorMes = $"Tổ: {checkDefectStatus.SewingLine} Mã hàng: {checkDefectStatus.Style} Tháng: {checkDefectStatus.BuyMonth} Màu: {checkDefectStatus.ColorName} Size: {checkDefectStatus.SizeName} Người bắt: {checkDefectStatus.CreateUser}";
                                return "repair";
                            }
                            else { return checkDefectStatus.Qrcode; }
                        }
                    }

                    // Not Found logic for Semi
                    if (prodRes.ReasonPhrase == "Not Found" || prodRes.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        Global.ObjClass.QcQrCode = qrcode;
                        string uid = GetCurrentUserId();

                        xProductionProcess process = new xProductionProcess()
                        {
                            WorkNo = "",
                            OriginalFactory = Global.ObjClass.WorkingSite,
                            OperatorFactory = Global.ObjClass.WorkingSite,
                            Floor = Global.ObjClass.WorkingFactory,
                            Customer = Global.ObjClass.Customer,
                            BuyMonth = Global.ObjClass.BuyMonth,
                            Season = Global.ObjClass.Season,
                            OrderNo = Global.ObjClass.QcOrderNo,
                            SewingLine = line,
                            StyleID = 1,
                            Defect = 1,
                            Style = Global.ObjClass.Style,
                            ColorName = Global.ObjClass.ColorName,
                            SizeName = Global.ObjClass.SizeName,
                            Qrcode = Global.ObjClass.QcQrCode,
                            CreateUser = uid,
                            BundleUser = uid,
                            FPass = 1,
                            FDefect = 0,
                            ProdType = Global.ObjClass.ProdType
                        };

                        // Insert to ProductionProcessQVNSemi
                        var newRow = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/InsertxProductionProcessSemi", process);

                        if (newRow.IsSuccessStatusCode)
                        {
                            using var rowStream = await newRow.Content.ReadAsStreamAsync().ConfigureAwait(false);
                            var dataNewRow = await JsonSerializer.DeserializeAsync<DetailQcQrCode>(rowStream, _jsonOptions).ConfigureAwait(false);

                            if (dataNewRow != null)
                            {
                                Global.ObjClass.Pcode = int.Parse(dataNewRow.Pcode);
                                DetailQcQrCode qrCode = new DetailQcQrCode()
                                {
                                    Pcode = dataNewRow.Pcode,
                                    QrCode = Global.ObjClass.QcQrCode,
                                    UId = uid,
                                    CreateBy = uid,
                                    Status = "Defect"
                                };

                                var newDetail = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/DetailQcQrCode", qrCode);
                                return newDetail.IsSuccessStatusCode ? "LinkDefect" : "FailDetail";
                            }
                        }
                        return "Fail";
                    }
                    return "NotFound";
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }

        public async Task<string> ScanReCheck(string line, string qrcode)
        {
            try
            {
                // Check QR
                var checkQrUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetDetailQcQrCode/{qrcode}";
                using var checkRes = await _httpClient.GetAsync(checkQrUrl).ConfigureAwait(false);

                string uid = GetCurrentUserId();

                if (!checkRes.IsSuccessStatusCode) return "wrongQR";

                var prodUrl = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetProductionProcess/{qrcode}";
                using var prodRes = await _httpClient.GetAsync(prodUrl).ConfigureAwait(false);

                if (prodRes.IsSuccessStatusCode)
                {
                    using var stream = await prodRes.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    var checkDefectStatus = await JsonSerializer.DeserializeAsync<xProductionProcess>(stream, _jsonOptions).ConfigureAwait(false);

                    if (checkDefectStatus != null)
                    {
                        return checkDefectStatus.Defect == 1 ? "repair" : checkDefectStatus.Qrcode;
                    }
                }

                if (prodRes.ReasonPhrase == "Not Found" || prodRes.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Global.ObjClass.QcQrCode = qrcode;
                    xProductionProcess process = new xProductionProcess()
                    {
                        WorkNo = "",
                        OriginalFactory = Global.ObjClass.WorkingSite,
                        OperatorFactory = Global.ObjClass.WorkingSite,
                        Floor = Global.ObjClass.WorkingFactory,
                        Customer = Global.ObjClass.Customer,
                        BuyMonth = Global.ObjClass.BuyMonth,
                        Season = Global.ObjClass.Season,
                        OrderNo = Global.ObjClass.QcOrderNo,
                        SewingLine = line,
                        StyleID = 1,
                        Defect = 1,
                        Style = Global.ObjClass.Style,
                        ColorName = Global.ObjClass.ColorName,
                        SizeName = Global.ObjClass.SizeName,
                        Qrcode = Global.ObjClass.QcQrCode,
                        CreateUser = uid,
                        BundleUser = uid,
                        FPass = 1,
                        FDefect = 0,
                        ProdType = Global.ObjClass.ProdType
                    };

                    var newRow = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/InsertxProductionProcess", process);

                    if (newRow.IsSuccessStatusCode)
                    {
                        using var rowStream = await newRow.Content.ReadAsStreamAsync().ConfigureAwait(false);
                        var dataNewRow = await JsonSerializer.DeserializeAsync<DetailQcQrCode>(rowStream, _jsonOptions).ConfigureAwait(false);

                        if (dataNewRow != null)
                        {
                            Global.ObjClass.Pcode = int.Parse(dataNewRow.Pcode);
                            DetailQcQrCode qrCode = new DetailQcQrCode()
                            {
                                Pcode = dataNewRow.Pcode,
                                QrCode = Global.ObjClass.QcQrCode,
                                UId = uid,
                                CreateBy = uid,
                                Status = "Defect"
                            };

                            var newDetail = await PostToApi($"{Global.ApiUrls.qmsApiUrl}/qc/defect/DetailQcQrCode", qrCode);
                            return newDetail.IsSuccessStatusCode ? "LinkDefect" : "FailDetail";
                        }
                    }
                    return "Fail";
                }
                return "NotFound";
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }

        public async Task<List<buyplanimage>?> GetBPImage(string style)
        {
            try
            {
                var url = $"{Global.ApiUrls.qmsApiUrl}/qc/buyplan/GetBPImage?style={style}";
                var result = await GetFromApi<List<buyplanimage>>(url);
                if (result != null)
                {
                    Global.ObjClass.buyplanimages = result;
                }
                return result;
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }

        public async Task<List<xDefectCause>?> GetParentDefect()
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/GetParentDefect?site=QVN";
            return await GetFromApi<List<xDefectCause>>(url);
        }

        public async Task<string> InsertQcQrCode(string qr)
        {
            try
            {
                var url = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/InsertQcQrCode?qr={qr}";
                using var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
                return response.IsSuccessStatusCode ? "Ok" : "NotFound";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<List<xProductionProcess>?> GetDefectViewsRaw(string? line, string? fd, string? td, string? qr, string? user)
        {
            var url = $"{Global.ApiUrls.qmsApiUrl}/qc/report/DefectViewsRaw?line={line}&fd={fd}&td={td}&qr={qr}&user={user}";
            return await GetFromApi<List<xProductionProcess>>(url);
        }

        // Hàm này logic y hệt ScanDefect, có thể gọi lại ScanDefect hoặc giữ nguyên để tường minh
        public async Task<string> ScanByQrCode(string line, string qrcode, string key)
        {
            return await ScanDefect(line, qrcode, key);
        }

        #endregion
    }
}