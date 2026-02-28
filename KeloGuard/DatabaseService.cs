using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Text;

namespace KeloGuard;

public class DatabaseService
{
    private readonly string dbPath;
    private const string EncryptionKey = "KeloGuard_SecureKey_2024!@#$";

    public DatabaseService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "KeloGuard"
        );
        Directory.CreateDirectory(appDataPath);
        dbPath = Path.Combine(appDataPath, "keloguard.db");
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Settings (
                Key TEXT PRIMARY KEY,
                Value TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS BlockedTerms (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Term TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS BlockedUrls (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Url TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS ViolationLogs (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp TEXT NOT NULL,
                TriggerType TEXT NOT NULL,
                TriggerValue TEXT NOT NULL,
                BrowserName TEXT,
                WindowTitle TEXT
            );
        ";
        command.ExecuteNonQuery();
    }

    private static string EncryptPassword(string password)
    {
        using var aes = Aes.Create();
        var key = SHA256.HashData(Encoding.UTF8.GetBytes(EncryptionKey));
        aes.Key = key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(password);
        var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        var result = new byte[aes.IV.Length + encryptedBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
        Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length);

        return Convert.ToBase64String(result);
    }

    private static string DecryptPassword(string encryptedPassword)
    {
        var fullData = Convert.FromBase64String(encryptedPassword);
        using var aes = Aes.Create();
        var key = SHA256.HashData(Encoding.UTF8.GetBytes(EncryptionKey));
        aes.Key = key;

        var iv = new byte[aes.IV.Length];
        var encryptedBytes = new byte[fullData.Length - iv.Length];
        Buffer.BlockCopy(fullData, 0, iv, 0, iv.Length);
        Buffer.BlockCopy(fullData, iv.Length, encryptedBytes, 0, encryptedBytes.Length);
        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor();
        var decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
        return Encoding.UTF8.GetString(decryptedBytes);
    }

    public bool HasPassword()
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Settings WHERE Key = 'Password'";
        var count = (long?)command.ExecuteScalar() ?? 0;
        return count > 0;
    }

    public void SetPassword(string password)
    {
        var encrypted = EncryptPassword(password);
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "INSERT OR REPLACE INTO Settings (Key, Value) VALUES ('Password', @value)";
        command.Parameters.AddWithValue("@value", encrypted);
        command.ExecuteNonQuery();
    }

    public bool VerifyPassword(string password)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Value FROM Settings WHERE Key = 'Password'";
        var encrypted = command.ExecuteScalar()?.ToString();

        if (string.IsNullOrEmpty(encrypted))
            return false;

        try
        {
            var decrypted = DecryptPassword(encrypted);
            return decrypted == password;
        }
        catch
        {
            return false;
        }
    }

    public void AddBlockedTerm(string term)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "INSERT OR IGNORE INTO BlockedTerms (Term) VALUES (@term)";
        command.Parameters.AddWithValue("@term", term.ToLower());
        command.ExecuteNonQuery();
    }

    public void RemoveBlockedTerm(string term)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM BlockedTerms WHERE Term = @term";
        command.Parameters.AddWithValue("@term", term.ToLower());
        command.ExecuteNonQuery();
    }

    public List<string> GetBlockedTerms()
    {
        var terms = new List<string>();
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Term FROM BlockedTerms ORDER BY Term";
        using var reader = command.ExecuteReader();
        while (reader.Read())
            terms.Add(reader.GetString(0));

        return terms;
    }

    public void AddBlockedUrl(string url)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "INSERT OR IGNORE INTO BlockedUrls (Url) VALUES (@url)";
        command.Parameters.AddWithValue("@url", url.ToLower());
        command.ExecuteNonQuery();
    }

    public void RemoveBlockedUrl(string url)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM BlockedUrls WHERE Url = @url";
        command.Parameters.AddWithValue("@url", url.ToLower());
        command.ExecuteNonQuery();
    }

    public List<string> GetBlockedUrls()
    {
        var urls = new List<string>();
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Url FROM BlockedUrls ORDER BY Url";
        using var reader = command.ExecuteReader();
        while (reader.Read())
            urls.Add(reader.GetString(0));

        return urls;
    }

    public void SeedDefaultData()
    {
        // Seed default blocked terms
        var defaultTerms = new[]
        {
            "shit", "fuck", "damn", "hell", "ass", "bastard", "bitch", "crap",
            "piss", "dick", "cock", "pussy", "slut", "whore", "fag", "retard",
            "nigger", "nigga", "sex", "porn", "xxx", "nude", "naked", "violence",
            "gore", "kill", "murder", "death", "suicide", "rape", "drug", "cocaine",
            "heroin", "meth", "weed", "marijuana", "gambling", "casino", "scam",
            "vape", "vaping", "vapes", "vaper", "vaporizer", "vaperizer", "vaeresso", "cigarates",
            "vapers", "vapefly", "e-juice", "e-liquid", "e-joint", "tobacco", "tobbaco", "cigarretes",
            "cigars", "cigarette", "cigarettes", "cigarate", "cigarrets", "marijguana", "cigar",
            "dagga", "marijuana", "thc", "e-ciggies", "ciagar", "chga", "sagar", "cigares", "cigarrete",
            "cbd", "smoking", "smoke", "cigertte", "cigarteee", "ciggare", "cigerttes", "cigarettea",
            "cigaret", "cigarrettes", "cigarrette", "cigarclub", "smoker", "weed", "cig", "tobba",
            "tobbacco", "tobbcap", "shisha", "nicotine", "nicotene", "puffer", "hookah", "tobaco",
            "tobacc0", "cigarrettea", "betway", "lotto", "gambling", "hollywoodbets", "betting", "bets"
        };

        foreach (var term in defaultTerms)
            AddBlockedTerm(term);

        // Seed default blocked URLs
        var defaultUrls = new[]
        {
            "pornhub.com", "8tube.xxx", "redtube.com", "kink.com", "youjizz.com", "xvideos.com",
            "youporn.com", "brazzers.com", "omegle.com", "paltalk.com", "talkwithstranger.com",
            "chatroulette.com", "chat-avenue.com", "chatango.com", "teenchat.com", "wireclub.com",
            "chathour.com", "chatzy.com", "chatib.us", "e-chat.co", "4chan.org", "reddit.com",
            "somethingawful.com", "topix.com", "stormfront.org", "bodybuilding.com", "kiwifarms.net",
            "voat.co", "8kun.top", "incels.me", "tinder.com", "match.com", "bumble.com", "meetme.com",
            "okcupid.com", "pof.com", "eharmony.com", "zoosk.com", "hinge.co", "grindr.com",
            "ashleymadison.com", "adultfriendfinder.com", "betonline.ag", "freespin.com", "bovada.lv",
            "slotocash.im", "royalacecasino.com", "pokerstars.com", "888casino.com", "sportsbetting.ag",
            "betway.com", "betway.co.za", "liveleak.com", "bestgore.com", "theync.com",
            "documentingreality.com", "ogrish.tv", "hackthissite.org", "thepiratebay.org",
            "wikileaks.org", "darkweblinks.net", "illegalhack.com", "stormfront.org", "4chan.org",
            "gab.com", "nationalvanguard.org", "dailystormer.su", "cumtree.com", "cumtree.co.za",
            "x.com", "facebook.com", "lottoland.co.za", "lottostar.co.za", "hollywoodbets.net",
            "hollywoodbets.co.za"
        };

        foreach (var url in defaultUrls)
            AddBlockedUrl(url);
    }

    public void LogViolation(string triggerType, string triggerValue, string? browserName = null, string? windowTitle = null)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO ViolationLogs (Timestamp, TriggerType, TriggerValue, BrowserName, WindowTitle)
            VALUES (@timestamp, @triggerType, @triggerValue, @browserName, @windowTitle)
        ";
        command.Parameters.AddWithValue("@timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("@triggerType", triggerType);
        command.Parameters.AddWithValue("@triggerValue", triggerValue);
        command.Parameters.AddWithValue("@browserName", browserName ?? "");
        command.Parameters.AddWithValue("@windowTitle", windowTitle ?? "");
        command.ExecuteNonQuery();
    }

    public List<ViolationLog> GetViolationLogs(int limit = 1000)
    {
        var logs = new List<ViolationLog>();
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, Timestamp, TriggerType, TriggerValue, BrowserName, WindowTitle
            FROM ViolationLogs
            ORDER BY Id DESC
            LIMIT @limit
        ";
        command.Parameters.AddWithValue("@limit", limit);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            logs.Add(new ViolationLog
            {
                Id = reader.GetInt32(0),
                Timestamp = reader.GetString(1),
                TriggerType = reader.GetString(2),
                TriggerValue = reader.GetString(3),
                BrowserName = reader.IsDBNull(4) ? "" : reader.GetString(4),
                WindowTitle = reader.IsDBNull(5) ? "" : reader.GetString(5)
            });
        }

        return logs;
    }

    public void ClearViolationLogs()
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM ViolationLogs";
        command.ExecuteNonQuery();
    }
}

public class ViolationLog
{
    public int Id { get; set; }
    public string Timestamp { get; set; } = "";
    public string TriggerType { get; set; } = "";
    public string TriggerValue { get; set; } = "";
    public string BrowserName { get; set; } = "";
    public string WindowTitle { get; set; } = "";
}
