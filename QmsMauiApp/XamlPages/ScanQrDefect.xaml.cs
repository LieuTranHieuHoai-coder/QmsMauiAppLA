using BarcodeScanner.Mobile;
using CommunityToolkit.Maui.Views;
using QmsMauiApp.Business;

namespace QmsMauiApp.XamlPages;

public partial class ScanQrDefect
{
    public QmsQcJobBusiness qcJobBusiness = new QmsQcJobBusiness();
    public string key = "";
    private bool isProcessing = false;

    public ScanQrDefect()
    {
        InitializeComponent();
        InitializeCamera();
    }

    public ScanQrDefect(string _key)
    {
        InitializeComponent();
        key = _key;
        InitializeCamera();
    }

    private void InitializeCamera()
    {
        // Mặc định sử dụng camera sau
        barcodeReader.CameraFacing = CameraFacing.Front;
        UpdateCameraButtonStyles(isBackCamera: false);
        UpdateStatus("Sẵn sàng quét với camera trước...");
    }

    private void OnFrontCameraClicked(object sender, EventArgs e)
    {
        if (isProcessing) return;

        barcodeReader.CameraFacing = CameraFacing.Front;
        UpdateCameraButtonStyles(isBackCamera: true);
        UpdateStatus("Đã chuyển sang camera sau");
        RestartScanning();
    }

    private void OnBackCameraClicked(object sender, EventArgs e)
    {
        if (isProcessing) return;

        barcodeReader.CameraFacing = CameraFacing.Back;
        UpdateCameraButtonStyles(isBackCamera: true);
        UpdateStatus("Đã chuyển sang camera sau");
        RestartScanning();
    }

    private void UpdateCameraButtonStyles(bool isBackCamera)
    {
        if (isBackCamera)
        {
            // Camera sau được chọn
            btnBackCamera.BackgroundColor = Color.FromArgb("#2196F3");
            btnBackCamera.TextColor = Colors.White;
            btnFrontCamera.BackgroundColor = Colors.LightGray;
            btnFrontCamera.TextColor = Colors.Black;
        }
        else
        {
            // Camera trước được chọn
            btnFrontCamera.BackgroundColor = Color.FromArgb("#2196F3");
            btnFrontCamera.TextColor = Colors.White;
            btnBackCamera.BackgroundColor = Colors.LightGray;
            btnBackCamera.TextColor = Colors.Black;
        }
    }

    private void RestartScanning()
    {
        barcodeReader.IsScanning = false;
        Task.Run(async () =>
        {
            await Task.Delay(100);
            MainThread.BeginInvokeOnMainThread(() =>
            {
                barcodeReader.IsScanning = true;
            });
        });
    }

    private void UpdateStatus(string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            lblStatus.Text = message;
        });
    }

    private async void barcodeReader_OnDetected(object sender, BarcodeScanner.Mobile.OnDetectedEventArg e)
    {
        if (isProcessing) return;

        isProcessing = true;
        barcodeReader.IsScanning = false;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            UpdateStatus("Đang xử lý mã QR...");
        });

        var result = e.BarcodeResults[0].DisplayValue;

        if (string.IsNullOrEmpty(result))
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                UpdateStatus("Mã QR không hợp lệ!");
            });
            await Task.Delay(1500);
            Close("wrongQR");
            return;
        }

        Global.ObjClass.QcQrCode = result;

        try
        {
            // Gọi phương thức phù hợp dựa trên key
            string data;
            if (key == "recheck-semi")
            {
                data = await qcJobBusiness.ScanDefectSemi(Global.ObjClass.SelectedLine, result, key);
            }
            else
            {
                data = await qcJobBusiness.ScanDefect(Global.ObjClass.SelectedLine, result, key);
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                UpdateStatus($"Kết quả: {data}");
            });

            await Task.Delay(500);

            // Xử lý các trường hợp
            switch (data)
            {
                case "LinkDefect":
                case "wrongQR":
                case "repair":
                case "recheck":
                case "recheck-semi":
                case "FailDetail":
                case "NotFound":
                    Close(data);
                    break;
                default:
                    Close(Global.ObjClass.errorMes);
                    break;
            }
        }
        catch (Exception ex)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                UpdateStatus($"Lỗi: {ex.Message}");
            });
            await Task.Delay(2000);
            isProcessing = false;
            RestartScanning();
        }
    }
}