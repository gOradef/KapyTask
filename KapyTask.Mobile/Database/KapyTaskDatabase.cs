using SQLite;
using KapyTask.Mobile.Database.Tables;

namespace KapyTask.Mobile.Database;

public partial class KapyTaskDatabase
{
    private static readonly Lazy<KapyTaskDatabase> _instance = new(() => new KapyTaskDatabase());
    public static KapyTaskDatabase Instance => _instance.Value;

    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _isInitialized;

    protected internal SQLiteAsyncConnection Db { get; private set; }

    public KapyTaskDatabase() { }

    protected internal async Task EnsureInitialized()
    {
        if (_isInitialized)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_isInitialized)
                return;

            var connection = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            await connection.CreateTableAsync<KDiscipline>();
            await connection.CreateTableAsync<KTask>();
            await connection.CreateTableAsync<ArchivedKTask>();
            await connection.CreateTableAsync<KSchedule>();
            await connection.CreateTableAsync<KAttachmentItem>();

            Db = connection;
            _isInitialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }
}