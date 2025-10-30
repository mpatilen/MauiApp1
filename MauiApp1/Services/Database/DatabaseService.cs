using MauiApp1.Helpers;
using SQLite;

namespace MauiApp1.Services.Database;

/// <summary>
/// SQLite database initialization and management service
/// 
/// React Equivalent: Like a database connection manager/utility
/// This handles the initial setup of the SQLite database
/// </summary>
public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    /// <summary>
    /// Initialize the database connection
    /// Creates the database file if it doesn't exist
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(Constants.DatabasePath, SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);

        // Tables will be created here as we build each phase
        // Phase 1: await _database.CreateTableAsync<TodoTask>();
        // Phase 2: await _database.CreateTableAsync<Note>();
        // Phase 5: await _database.CreateTableAsync<VoiceMemo>();
    }

    /// <summary>
    /// Get the database connection
    /// Initializes if not already initialized
    /// </summary>
    public async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is null)
            await InitializeAsync();

        return _database!;
    }

    /// <summary>
    /// Close the database connection
    /// </summary>
    public async Task CloseAsync()
    {
        if (_database is not null)
            await _database.CloseAsync();
    }
}

