using System.Text.Json;

namespace QmsMauiApp.Services
{
    public static class QrCodeStorage
    {
        static string filePath = Path.Combine(FileSystem.AppDataDirectory, "qrcode.txt");

        // Lưu mã QR (chuỗi)
        public static async Task SaveQrCodeAsync(string qrCode)
        {
            await File.WriteAllTextAsync(filePath, qrCode);
        }

        // Đọc mã QR (chuỗi)
        public static async Task<string> LoadQrCodeAsync()
        {
            if (!File.Exists(filePath)) return string.Empty;
            return await File.ReadAllTextAsync(filePath);
        }

        // (Tùy chọn) Xoá file QR code
        public static void DeleteQrCode()
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}