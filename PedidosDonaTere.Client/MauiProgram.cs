using Microsoft.Extensions.Logging;
using PedidosDonaTere.Client.Services;
using PedidosDonaTere.Client.ViewModels;

namespace PedidosDonaTere.Client;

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

        builder.Services.AddSingleton(_ => new ApiService(ApiConfig.BaseUrl));
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPageMovil>();

        return builder.Build();
    }
}
