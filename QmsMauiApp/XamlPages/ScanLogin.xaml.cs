using BarcodeScanner.Mobile;
using CommunityToolkit.Maui.Views;
using QmsMauiApp.Business;

namespace QmsMauiApp.XamlPages;

public partial class ScanLogin
{
    private bool isProcessing = false;

    public ScanLogin()
    {
        InitializeComponent();
        InitializeCamera();
    }

    private void InitializeCamera()
    {
        // Mặc định sử dụng camera trước cho đăng nhập
        barcodeReader.CameraFacing = CameraFacing.Front;
        UpdateCameraButtonStyles(isFrontCamera: true);
        UpdateStatus("Sẵn sàng quét mã đăng nhập với camera trước...");
    }

    private void OnFrontCameraClicked(object sender, EventArgs e)
    {
        if (isProcessing) return;

        barcodeReader.CameraFacing = CameraFacing.Front;
        UpdateCameraButtonStyles(isFrontCamera: true);
        UpdateStatus("Đã chuyển sang camera trước");
        RestartScanning();
    }

    private void OnBackCameraClicked(object sender, EventArgs e)
    {
        if (isProcessing) return;

        barcodeReader.CameraFacing = CameraFacing.Back;
        UpdateCameraButtonStyles(isFrontCamera: false);
        UpdateStatus("Đã chuyển sang camera sau");
        RestartScanning();
    }

    private void UpdateCameraButtonStyles(bool isFrontCamera)
    {
        if (isFrontCamera)
        {
            // Camera trước được chọn
            btnFrontCamera.BackgroundColor = Color.FromArgb("#4CAF50");
            btnFrontCamera.TextColor = Colors.White;
            btnBackCamera.BackgroundColor = Colors.LightGray;
            btnBackCamera.TextColor = Colors.Black;
        }
        else
        {
            // Camera sau được chọn
            btnBackCamera.BackgroundColor = Color.FromArgb("#4CAF50");
            btnBackCamera.TextColor = Colors.White;
            btnFrontCamera.BackgroundColor = Colors.LightGray;
            btnFrontCamera.TextColor = Colors.Black;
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

    private void ShowLoading(bool show)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            activityIndicator.IsRunning = show;
            activityIndicator.IsVisible = show;
        });
    }

    private async void barcodeReader_OnDetected(object sender, BarcodeScanner.Mobile.OnDetectedEventArg e)
    {
        if (isProcessing) return;

        isProcessing = true;
        barcodeReader.IsScanning = false;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            UpdateStatus("Đang xác thực...");
            ShowLoading(true);
        });

        try
        {
            var code = e.BarcodeResults[0].DisplayValue;

            if (string.IsNullOrEmpty(code))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    UpdateStatus("Mã QR không hợp lệ!");
                    ShowLoading(false);
                });
                await Task.Delay(1500);
                Close("fail");
                return;
            }

            QmsLoginBusiness loginBusiness = new QmsLoginBusiness();
            var result = await loginBusiness.Login(code);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ShowLoading(false);
            });

            if (result == null)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    UpdateStatus("❌ Đăng nhập thất bại!");
                });
                await Task.Delay(1500);
                Close("fail");
                return;
            }

            if (result.Equals("Ok"))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    UpdateStatus("✅ Đăng nhập thành công!");
                });
                await Task.Delay(1000);
                Close("Ok");
            }
            else
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    UpdateStatus($"⚠️ {result}");
                });
                await Task.Delay(2000);
                Close(result.ToString());
            }
        }
        catch (Exception ex)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                UpdateStatus($"❌ Lỗi: {ex.Message}");
                ShowLoading(false);
            });
            await Task.Delay(2000);
            isProcessing = false;
            RestartScanning();
        }
    }
}