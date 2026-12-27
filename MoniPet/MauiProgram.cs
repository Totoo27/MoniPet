using Microsoft.Extensions.Logging;
using MoniPet.ViewModels;

namespace MoniPet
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

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainViewModel>();

            builder.Services.AddTransient<HousePage>();
            builder.Services.AddTransient<HouseViewModel>();

            builder.Services.AddTransient<PetPage>();
            builder.Services.AddTransient<PetViewModel>();

            return builder.Build();
        }
    }
}
