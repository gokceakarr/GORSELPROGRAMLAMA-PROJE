using gokcemaui.ViewModels;
using gokcemaui.Views;
using Microsoft.Extensions.Logging;

namespace gokcemaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Bağımlılık Enjeksiyonu (Dependency Injection)
        // ViewModelleri ve Sayfaları kaydediyoruz.
        
        // ViewModels
        builder.Services.AddSingleton<HomePageViewModel>();
        builder.Services.AddSingleton<CreditCalculatorViewModel>();
        builder.Services.AddSingleton<BmiCalculatorViewModel>();
        builder.Services.AddSingleton<ColorPickerViewModel>();

        // Views (Pages)
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<CreditCalculatorPage>();
        builder.Services.AddSingleton<BmiCalculatorPage>();
        builder.Services.AddSingleton<ColorPickerPage>();


        return builder.Build();
    }
}