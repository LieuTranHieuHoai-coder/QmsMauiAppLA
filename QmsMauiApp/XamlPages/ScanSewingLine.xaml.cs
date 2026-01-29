using BarcodeScanner.Mobile;
using QMS.Models.QcModels;
using QmsMauiApp.Business;

namespace QmsMauiApp.XamlPages;

public partial class ScanSewingLine
{
    public DefectProcessStatus _defect { get; set; }
    public string _key { get; set; }
    public QmsSewingBusiness sewingBusiness = new QmsSewingBusiness();
    public ScanSewingLine()
	{
		InitializeComponent();
	}
    public ScanSewingLine(DefectProcessStatus defect, string key)
    {
        InitializeComponent();
        _defect = defect;
        _key = key;
    }
    private async void barcodeReader_OnDetected(object sender, BarcodeScanner.Mobile.OnDetectedEventArg e)
    {
        var data = e.BarcodeResults[0].DisplayValue;
        if (data!=null)
        {
            if (_key == "SaveWorker")
            {
                var result = await sewingBusiness.ScanSaveWorker(data);
                if (result == null)
                {
                    Close("fail");
                }
                else
                {
                    if (result.Equals("sucess"))
                    {
                        Close("sucess");
                    }
                    else
                    {
                        if (result.Equals("Ok"))
                        {
                            Close("Ok");
                        }
                        else
                        {
                            Close("wrongQr");
                        }

                    }
                }
            }
            else
            {
                var result = await sewingBusiness.ScanSewingLine(data, _defect, _key);
                if (result == null)
                {
                    Close("fail");
                }
                else
                {
                    if (result.Equals("sucess"))
                    {
                        Close("sucess");
                    }
                    else
                    {
                        if (result.Equals("Ok"))
                        {
                            Close("Ok");
                        }
                        else
                        {
                            Close("wrongQr");
                        }

                    }
                }
            }
            
           
        }
        else
        {
            Close("fail");
        }
       
    }
}