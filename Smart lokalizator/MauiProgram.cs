using Microsoft.Extensions.Logging;
using SmartLokalizator;
using SmartLokalizator.Services;


namespace Smart_lokalizator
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddHttpClient<ItemsApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7227/");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();
            builder.Services.AddHttpClient<RoomsApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7227/");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();
            builder.Services.AddHttpClient<FurnitureApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7227/");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();
            builder.Services.AddHttpClient<ShelvesApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7227/");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();
            builder.Services.AddHttpClient<ShelfItemsApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7227/");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();
            builder.Services.AddSingleton<AuthTokenService>();

            builder.Services.AddHttpClient<AuthApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7227/");
            });
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<RoomsPage>();
            builder.Services.AddTransient<FurniturePage>();
            builder.Services.AddTransient<ShelvesPage>();
            builder.Services.AddTransient<ItemsPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddTransient<AuthHeaderHandler>();
            builder.Services.AddSingleton<AuthTokenService>();
            builder.Services.AddTransient<LogoutPage>();
            return builder.Build();
        }
    }
}
