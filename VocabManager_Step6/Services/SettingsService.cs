using VocabManager.Data;
namespace VocabManager.Services;

public static class SettingsService
{
    public static string Get(string key, string fallback)
    {
        var rows = Database.Query("SELECT Value FROM Settings WHERE Key=$k", ("$k", key));
        return rows.Count == 0 ? fallback : (string)rows[0][0];
    }

    public static void Set(string key, string value) => Database.Execute(
        "INSERT INTO Settings(Key,Value) VALUES($k,$v) ON CONFLICT(Key) DO UPDATE SET Value=$v",
        ("$k", key), ("$v", value));

    public static string GoalProgress() => Database.Number(
        "SELECT COUNT(DISTINCT WordId) FROM StudyHistory WHERE StudyDate=$d",
        ("$d", DateTime.Today.ToString("yyyy-MM-dd"))) + $" / {Get("Goal", "10")} words today";
}
