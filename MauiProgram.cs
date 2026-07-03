using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CRUDMaui.Data;
using CRUDMaui.View;

namespace CRUDMaui
{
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

            string server;

#if ANDROID
                server = "10.0.2.2"; // Emulador
#else
            server = "FRANCO";   // Windows
#endif

            builder.Services.AddDbContext<appContext>(options =>
                options.UseSqlServer(
                    $"Server={server};Database=MauiDB;" +
                    "User Id=efranco29;Password=Hon12azx;" +
                    "TrustServerCertificate=True;"
                )
            );

            builder.Services.AddSingleton<App>();
            builder.Services.AddTransient<ProductosPage>();
            builder.Services.AddTransient<EditProductPage>();
            builder.Services.AddTransient<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
