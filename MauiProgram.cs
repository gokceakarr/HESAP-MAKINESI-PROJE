// Dosya: MauiHesapMakinesi/MauiProgram.cs
// --- DÜZELTİLMİŞ TAM SÜRÜM ---

using MauiHesapMakinesi.Services;
using MauiHesapMakinesi.ViewModels;
using MauiHesapMakinesi.Views;

namespace MauiHesapMakinesi;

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

        // Servis, ViewModel ve View'ların kaydedilmesi
        builder.Services.AddSingleton<CalculatorService>();
        builder.Services.AddSingleton<CalculatorViewModel>();

        builder.Services.AddSingleton<StandardCalculatorPage>();
        
        // HATANIN OLDUĞU SATIRIN DÜZELTİLMİŞ HALİ BURADA
        builder.Services.AddSingleton<ScientificCalculatorPage>();

        return builder.Build();
    }
}