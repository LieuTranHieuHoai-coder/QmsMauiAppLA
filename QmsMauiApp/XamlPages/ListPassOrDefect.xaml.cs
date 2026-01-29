using Newtonsoft.Json;
using System.Data;

namespace QmsMauiApp.XamlPages;

public partial class ListPassOrDefect : ContentPage
{
    public ListPassOrDefect()
    {
        InitializeComponent();
    }
    public ListPassOrDefect(DateTime fdate, DateTime tdate, string line)
    {
        InitializeComponent();
        getdata(fdate, tdate, line);
    }
    public async void getdata(DateTime fdate, DateTime tdate, string SLine)
    {
        try
        {
            DataViewer.ItemsSource = null;

            if (fdate <= tdate)
            {
                using (var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                {
                    var apiQty = $"/qc/report/ListPassOrDefect?fromdate={fdate:yyyy-MM-dd}&todate={tdate:yyyy-MM-dd}&sew={SLine}&floor={SLine}";
                    var response = await client.GetAsync(apiQty);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrWhiteSpace(content))
                        {
                            var data = JsonConvert.DeserializeObject<List<ListPassOrDefect>>(content);

                            DataViewer.ItemsSource = data;

                        }
                    }
                }
            }
            else
            {
                await DisplayAlert("Thông báo", "Không có dữ liệu", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(ex.Source, ex.Message, "OK");
        }

    }

    private async void back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}