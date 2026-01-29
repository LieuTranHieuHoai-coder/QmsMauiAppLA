using BarcodeScanner.Mobile;
using QmsMauiApp.Business;

namespace QmsMauiApp.XamlPages;

public partial class ScanRecheckQR
{
    public ScanRecheckQR()
    {
        InitializeComponent();
    }

    private void barcodeReader_OnDetected(object sender, BarcodeScanner.Mobile.OnDetectedEventArg e)
    {
        var code = e.BarcodeResults[0].DisplayValue.ToString();
        Global.ObjClass.QrRecheck = code;
        Close(code);
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Close();
    }

    private void OnSwitchCameraClicked(object sender, EventArgs e)
    {
        barcodeReader.CameraFacing = barcodeReader.CameraFacing == CameraFacing.Front
            ? CameraFacing.Back
            : CameraFacing.Front;
    }
}