namespace MauiApp1.Helpers;

/// <summary>
/// Application-wide constants
/// 
/// React Equivalent: Like a constants.ts or config.ts file
/// </summary>
public static class Constants
{
    // Database
    public const string DatabaseFilename = "PersonalHub.db3";
    public static readonly string DatabasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

    // API Keys (will be added in Phase 3)
    public const string WeatherApiKey = ""; // Add your OpenWeatherMap API key here

    // App Settings Keys
    public const string SettingsKeyTheme = "app_theme";
    public const string SettingsKeyNotifications = "notifications_enabled";
    public const string SettingsKeyLanguage = "app_language";
    public const string SettingsKeyRefreshInterval = "refresh_interval";

    // Default Values
    public const int DefaultRefreshIntervalMinutes = 30;
    public const string DefaultLanguage = "en";

    // Navigation Routes (will be populated as we build features)
    public static class Routes
    {
        public const string TaskList = "tasks";
        public const string TaskDetail = "taskdetail";
        public const string NoteList = "notes";
        public const string NoteDetail = "notedetail";
        public const string Weather = "weather";
        public const string Settings = "settings";
        public const string VoiceMemos = "voicememos";
        public const string RecordMemo = "recordmemo";
        public const string Dashboard = "dashboard";
    }
}

