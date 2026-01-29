using Microsoft.Maui.Storage;

namespace QmsMauiApp.Global
{
    public class ApiUrls
    {
        // --- CONSTANTS: GIÁ TRỊ MẶC ĐỊNH (Hardcoded) ---
        public const string DEFAULT_QMS_API = "http://eip.qve.com.vn:9999";
        public const string DEFAULT_API_LOCAL = "http://cloud.qve.com.vn:7070/api";
        public const string DEFAULT_API_LOCAL_LA = "http://192.168.1.10:5050/api";

        // --- KEYS: KHÓA ĐỂ LƯU TRONG PREFERENCES ---
        public const string KEY_QMS_URL = "config_qms_url";
        public const string KEY_API_LOCAL = "config_api_local";
        public const string KEY_API_LOCAL_LA = "config_api_local_la";

        // --- PROPERTIES: TỰ ĐỘNG LẤY GIÁ TRỊ LƯU HOẶC MẶC ĐỊNH ---

        // 1. QMS API URL (EIP)
        public static string qmsApiUrl
        {
            get => Preferences.Get(KEY_QMS_URL, DEFAULT_QMS_API);
            set => Preferences.Set(KEY_QMS_URL, value);
        }

        // 2. API Local (QVN)
        public static string apiLocal
        {
            get => Preferences.Get(KEY_API_LOCAL, DEFAULT_API_LOCAL);
            set => Preferences.Set(KEY_API_LOCAL, value);
        }

        // 3. API Local LA (QVL)
        public static string apiLocalLA
        {
            get => Preferences.Get(KEY_API_LOCAL_LA, DEFAULT_API_LOCAL_LA);
            set => Preferences.Set(KEY_API_LOCAL_LA, value);
        }

        // --- HELPER: XÓA CẤU HÌNH ĐỂ VỀ MẶC ĐỊNH ---
        public static void ResetToDefaults()
        {
            Preferences.Remove(KEY_QMS_URL);
            Preferences.Remove(KEY_API_LOCAL);
            Preferences.Remove(KEY_API_LOCAL_LA);
        }
    }
}