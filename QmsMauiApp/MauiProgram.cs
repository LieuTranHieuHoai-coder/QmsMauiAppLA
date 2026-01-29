using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using CurrieTechnologies.Razor.SweetAlert2;
using BarcodeScanner.Mobile;
using QmsMauiApp.Services;
using QmsMauiApp.Models;

namespace QmsMauiApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("MaterialIconsOutlinedRegular.otf", "MaterialIconsOutlinedRegular");
                });

            // Move handler configuration after base setup
            builder.ConfigureMauiHandlers(h =>
            {
                h.AddBarcodeScannerHandler();
            });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // Register services
            builder.Services.AddSingleton<ISettingsService, SettingsService>();
            builder.Services.AddSingleton<IBluetoothPrinterService, BluetoothPrinterService>();
            builder.Services.AddSingleton<IPdfService, PdfService>();
            builder.Services.AddSweetAlert2();

            var app = builder.Build();

            // Initialize AppSettings with SettingsService
            var settingsService = app.Services.GetRequiredService<ISettingsService>();
            AppSettings.Initialize(settingsService);

            return app;
        }
    }
}