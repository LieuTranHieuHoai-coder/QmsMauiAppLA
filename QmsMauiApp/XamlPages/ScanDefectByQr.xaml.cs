using BarcodeScanner.Mobile;
using CommunityToolkit.Maui.Views;
using QmsMauiApp.ViewModels;
using System.Text.Json;

namespace QmsMauiApp.XamlPages;

public partial class ScanDefectByQr : CommunityToolkit.Maui.Views.Popup
{
    private bool isProcessing = false;

    public ScanDefectByQr()
    {
        InitializeComponent();
        InitializeCamera();
    }

    private void InitializeCamera()
    {
        // --- SỬA Ở ĐÂY: Mặc định sử dụng camera SAU ---
        barcodeReader.CameraFacing = CameraFacing.Back;
        UpdateCameraButtonStyles(isBackCamera: true);
        UpdateStatus("Sẵn sàng quét với camera sau...");
    }

    private void OnFrontCameraClicked(object sender, EventArgs e)
    {
        if (isProcessing) return;

        barcodeReader.CameraFacing = CameraFacing.Front;
        UpdateCameraButtonStyles(isBackCamera: false);
        UpdateStatus("Đã chuyển sang camera trước");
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
            UpdateStatus("Đang xử lý dữ liệu...");
        });

        var resultJson = e.BarcodeResults[0].DisplayValue;

        if (string.IsNullOrEmpty(resultJson))
        {
            HandleError("Không đọc được mã QR!");
            return;
        }

        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            QRCodeInfo? qrInfo = JsonSerializer.Deserialize<QRCodeInfo>(resultJson, options);

            if (qrInfo != null)
            {
                Global.ObjClass.WorkingLine = qrInfo.Ln;
                Global.ObjClass.PlanNo = qrInfo.PlanNo;
                Global.ObjClass.SelectedLine = qrInfo.Ln;
                Global.ObjClass.Style = qrInfo.St;
                Global.ObjClass.Customer = qrInfo.C;
                Global.ObjClass.BuyMonth = qrInfo.BM;
                Global.ObjClass.Season = qrInfo.Sea;
                Global.ObjClass.ColorName = qrInfo.Col;
                Global.ObjClass.SizeName = qrInfo.Sz;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    UpdateStatus($"Đã chọn: Line {qrInfo.Ln} - Style {qrInfo.St}");
                });

                await Task.Delay(500);
                Close("OK");
            }
            else
            {
                HandleError("Dữ liệu QR trống hoặc sai định dạng.");
            }
        }
        catch (JsonException)
        {
            HandleError("QR Code không đúng định dạng JSON yêu cầu.");
        }
        catch (Exception ex)
        {
            HandleError($"Lỗi hệ thống: {ex.Message}");
        }
    }

    private async void HandleError(string errorMsg)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            UpdateStatus(errorMsg);
        });

        await Task.Delay(2000);
        isProcessing = false;
        RestartScanning();
    }
}