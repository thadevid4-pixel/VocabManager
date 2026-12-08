using Microsoft.Data.Sqlite;
namespace VocabManager.Data;

public static class Database
{
    static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VocabManager");
    static readonly string ConnectionString =
        $"Data Source={Path.Combine(Folder, "vocab.db")};Foreign Keys=True";

    static SqliteCommand Command(SqliteConnection c, string sql, (string, object)[] args)
    {
        c.Open();
        var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }

    public static void Execute(string sql, params (string, object)[] args)
    {
        using var c = new SqliteConnection(ConnectionString);
        using var cmd = Command(c, sql, args);
        cmd.ExecuteNonQuery();
    }

    public static List<object[]> Query(string sql, params (string, object)[] args)
    {
        using var c = new SqliteConnection(ConnectionString);
        using var cmd = Command(c, sql, args);
        using var r = cmd.ExecuteReader();
        var rows = new List<object[]>();
        while (r.Read())
        {
            var row = new object[r.FieldCount];
            r.GetValues(row);
            rows.Add(row);
        }
        return rows;
    }

    public static int Number(string sql, params (string, object)[] args) =>
        Convert.ToInt32(Query(sql, args)[0][0]);

    static string LivePath => Path.Combine(Folder, "vocab.db");

    static void Copy(string from, string to)
    {
        using var source = new SqliteConnection($"Data Source={from};Pooling=False");
        using var target = new SqliteConnection($"Data Source={to};Pooling=False");
        source.Open();
        target.Open();
        source.BackupDatabase(target);
    }

    static void RejectLive(string path)
    {
        if (string.Equals(Path.GetFullPath(path), LivePath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Choose a file other than the live database.");
    }

    public static void Backup(string path)
    {
        RejectLive(path);
        File.Delete(path);
        Copy(LivePath, path);
    }

    public static void Restore(string path)
    {
        RejectLive(path);
        using (var check = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False"))
        {
            check.Open();
            using var cmd = check.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name IN " +
                "('Words','Categories','StudyHistory','ReviewSchedule','Settings')";
            if (Convert.ToInt32(cmd.ExecuteScalar()) != 5)
                throw new InvalidOperationException("This file is not a vocabulary backup.");
        }
        Copy(LivePath, Path.Combine(Folder, "before-restore.db"));
        Copy(path, LivePath);
    }

    public static void Initialize()
    {
        Directory.CreateDirectory(Folder);
        Execute("""
            CREATE TABLE IF NOT EXISTS Categories(
              Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE COLLATE NOCASE);
            CREATE TABLE IF NOT EXISTS Words(
              Id INTEGER PRIMARY KEY, English TEXT NOT NULL UNIQUE COLLATE NOCASE,
              Khmer TEXT NOT NULL, Pronunciation TEXT, PartOfSpeech TEXT, Example TEXT,
              CategoryId INTEGER NOT NULL REFERENCES Categories(Id),
              Difficulty TEXT NOT NULL, Notes TEXT, CreatedDate TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS StudyHistory(
              Id INTEGER PRIMARY KEY, WordId INTEGER NOT NULL REFERENCES Words(Id) ON DELETE CASCADE,
              Result TEXT NOT NULL, Seconds INTEGER NOT NULL, StudyDate TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS ReviewSchedule(
              WordId INTEGER PRIMARY KEY REFERENCES Words(Id) ON DELETE CASCADE,
              Stage INTEGER NOT NULL DEFAULT 0, DueDate TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS Settings(Key TEXT PRIMARY KEY, Value TEXT NOT NULL);
            INSERT OR IGNORE INTO Categories(Name) VALUES ('Daily Life'),('Education'),
              ('Technology'),('Emotions'),('Conversation'),('Grammar & Phrases'),('Others');
            """);
    }
}
