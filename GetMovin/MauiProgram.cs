using GetMovin.Services;
using GetMovin.ViewModels;
using GetMovin.Views;
using Microsoft.Extensions.Logging;

namespace GetMovin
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



            // Services
            builder.Services.AddSingleton<IJsonStorageService, JsonStorageService>();
            builder.Services.AddSingleton<IWorkoutService , WorkoutService>();
            builder.Services.AddSingleton<IChallengeService , ChallengeService>();

            // ViewModels
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<AddWorkoutViewModel>();
            builder.Services.AddTransient<ChallengeViewModel>();
            builder.Services.AddTransient<AddChallengeViewModel>();
            builder.Services.AddTransient<TimerViewModel>();

            // Views
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddWorkoutPage>();
            builder.Services.AddTransient<ChallengePage>();
            builder.Services.AddTransient<AddChallengePage>();
            builder.Services.AddTransient<TimerPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}