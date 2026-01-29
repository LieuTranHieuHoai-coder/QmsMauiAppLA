using QMS.Models.QcModels;

namespace QmsMauiApp.XamlPages;

public partial class PopupTotalDefect
{
    public PopupTotalDefect()
    {
        InitializeComponent();
        listTotalDefect.BindingContext = new TotalDefectView();
    }
    public PopupTotalDefect(string fd, string td, string sew)
    {
        InitializeComponent();
        listTotalDefect.BindingContext = new TotalDefectView(fd, td, sew);
    }
    private async void close_Clicked(object sender, EventArgs e)
    {
        Close();
    }
}