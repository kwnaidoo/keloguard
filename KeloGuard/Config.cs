namespace KeloGuard;

public static class Config
{
    private static DatabaseService? _database;
    private static DatabaseService Database => _database ??= new DatabaseService();

    public static string[] BlockedTerms => Database.GetBlockedTerms().ToArray();
    public static string[] BlockedUrls => Database.GetBlockedUrls().ToArray();

    public static readonly string[] Browsers = new[]
    {
        "chrome", "firefox", "msedge", "opera", "brave", "vivaldi", "iexplore",
        "chromium", "edge", "internet explorer"
    };

    public const string HostsPath = @"C:\Windows\System32\drivers\etc\hosts";
    public const string HostsMarker = "# KeloGuard";

    public static void InitializeDatabase()
    {
        _database = new DatabaseService();
    }

    public static DatabaseService GetDatabase()
    {
        return Database;
    }
}
