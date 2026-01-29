using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QmsMauiApp.Services
{
    public interface IBluetoothPrinterService
    {
        Task PrintAsync(string text);
        Task PrintHeaderAsync(string text);
        Task PrintQrCodeAsync(string data);
        Task PrintBottomAsync(string text);
        Task PrintInfoAsync(string text);
        Task<bool> IsConnectedAsync();
        Task<bool> CheckBluetoothPermissionsAsync();
        Task PrintTextAsImageAsync(string text);

    }

    public interface IPdfService
    {
        Task<string> CreatePdfAsync(string content, string fileName = null);
        Task<bool> PrintPdfAsync(string pdfPath);
        Task<string> CreateReceiptPdfAsync(string header, string content, string qrData, string bottom, string info);
        Task<string> ConvertPdfToPngAsync(string header, string content, string qrData, string bottom, string info);
        Task<bool> PrintPngAsync(string pngPath);
    }
}