using Microsoft.Extensions.Logging;
using MauiApp1.Services.Database;

namespace MauiApp1;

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

		// Register Services
		RegisterServices(builder.Services);

		return builder.Build();
	}

	/// <summary>
	/// Register all application services for dependency injection
	/// 
	/// React Equivalent: This is like setting up Context Providers
	/// Services registered here can be injected into ViewModels and Pages
	/// </summary>
	private static void RegisterServices(IServiceCollection services)
	{
		// DATABASE
		services.AddSingleton<DatabaseService>();

		// REPOSITORIES
		// Phase 1: services.AddSingleton<ITaskRepository, TaskRepository>();
		// Phase 2: services.AddSingleton<INoteRepository, NoteRepository>();
		// Phase 5: services.AddSingleton<IVoiceMemoRepository, VoiceMemoRepository>();

		// SERVICES
		// Phase 3: services.AddSingleton<IWeatherService, WeatherService>();
		// Phase 3: services.AddSingleton<ILocationService, LocationService>();
		// Phase 4: services.AddSingleton<IThemeService, ThemeService>();

		// VIEW MODELS
		// Phase 1: services.AddTransient<TaskListViewModel>();
		// Phase 1: services.AddTransient<TaskDetailViewModel>();

		// VIEWS
		// Phase 1: services.AddTransient<TaskListPage>();
		// Phase 1: services.AddTransient<TaskDetailPage>();
	}
}
