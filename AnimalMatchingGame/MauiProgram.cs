using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using AnimalMatchingGame.Core;
using AnimalMatchingGame.Presenter;

namespace AnimalMatchingGame;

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
		builder.Logging.AddDebug();   // routes to Debug/Logcat/Console.app appropriately
#endif

		// Dependency injection registrations

        // When someone asks for IAnimalMatchingGamePresenter, create an AnimalMatchingGamePresenter
        builder.Services.AddTransient<IAnimalMatchingGamePresenter, AnimalMatchingGamePresenter>();

        // Tell DI how to construct MainPage (it already knows ILogger<MainPage>)
        builder.Services.AddTransient<MainPage>();

        // When someone asks for IMatchingGame, create a Game
        builder.Services.AddTransient<IMatchingGame, Game>();

		return builder.Build();
	}
}
