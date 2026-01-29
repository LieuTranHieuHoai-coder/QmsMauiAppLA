using QmsMauiApp.Business;

namespace QmsMauiApp.XamlPages;

public partial class ShowImage 
{
    public QmsDefectBusiness qmsDefect = new QmsDefectBusiness();
    public ShowImage()
    {
        InitializeComponent();
        GetImage();
    }
    public ShowImage(byte[] imgByte)
	{
		InitializeComponent();
        MyImage.Source = showImageAPI(imgByte);
    }
    public ImageSource showImageAPI(byte[] src)
    {
        Image image = new Image
        {
            Source = ImageSource.FromStream(() => new MemoryStream(src))
        };
        return ImageSource.FromStream(() => new MemoryStream(src));
    }
    public async void GetImage()
    {
        await qmsDefect.GetImage(Global.ObjClass.DPID);
        MyImage.Source = showImageAPI(Global.ObjClass.xDefectImage.ImgBytes);
    }
    private void backbtn_Clicked(object sender, EventArgs e)
    {
        Close();
    }

    
}