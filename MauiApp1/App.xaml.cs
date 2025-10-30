using MauiApp1.Services.Database;

namespace MauiApp1;

public partial class App : Application
{
	public App(DatabaseService databaseService)
	{
		InitializeComponent();

		// Initialize database on app startup
		InitializeDatabaseAsync(databaseService);
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}

	/// <summary>
	/// Initialize the SQLite database
	/// </summary>
	private async void InitializeDatabaseAsync(DatabaseService databaseService)
	{
		await databaseService.InitializeAsync();
	}
}