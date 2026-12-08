using VocabManager.Data;
using VocabManager.Models;
namespace VocabManager.Services;

public static class VocabularyService
{
    static string Day(int offset = 0) => DateTime.Today.AddDays(offset).ToString("yyyy-MM-dd");

    public static List<Category> Categories() =>
        Database.Query("SELECT Id, Name FROM Categories ORDER BY Id")
            .Select(r => new Category((long)r[0], (string)r[1])).ToList();

    public static bool Exists(string english) =>
        Database.Number("SELECT COUNT(*) FROM Words WHERE English=$e", ("$e", english)) > 0;

    // One command text, one transaction: the word and its first review are saved together.
    public static void Add(Word w) => Database.Execute("""
        BEGIN;
        INSERT INTO Words(English,Khmer,Pronunciation,PartOfSpeech,Example,CategoryId,Difficulty,Notes,CreatedDate)
        VALUES($e,$k,$p,$s,$x,$c,$d,$n,$today);
        INSERT INTO ReviewSchedule(WordId,DueDate) VALUES(last_insert_rowid(),$due);
        COMMIT;
        """,
        ("$e", w.English), ("$k", w.Khmer), ("$p", w.Pronunciation), ("$s", w.PartOfSpeech),
        ("$x", w.Example), ("$c", w.CategoryId), ("$d", w.Difficulty), ("$n", w.Notes),
        ("$today", Day()), ("$due", Day(1)));

    public static int Total() => Database.Number("SELECT COUNT(*) FROM Words");
    public static int Learned() => Database.Number("SELECT COUNT(*) FROM ReviewSchedule WHERE Stage>0");
    public static int Due() =>
        Database.Number("SELECT COUNT(*) FROM ReviewSchedule WHERE DueDate<=$d", ("$d", Day()));
    public static int MinutesToday() => Database.Number(
        "SELECT COALESCE(SUM(Seconds),0)/60 FROM StudyHistory WHERE StudyDate=$d", ("$d", Day()));

    public static int Streak()
    {
        var days = Database.Query("SELECT DISTINCT StudyDate FROM StudyHistory")
            .Select(r => (string)r[0]).ToHashSet();
        int offset = days.Contains(Day()) ? 0 : -1, streak = 0;
        while (days.Contains(Day(offset - streak))) streak++;
        return streak;
    }

    public static List<object[]> Recent() => Database.Query(
        "SELECT English,Khmer,Example,Difficulty FROM Words ORDER BY Id DESC LIMIT 8");

    public static List<object[]> TopCategories() => Database.Query("""
        SELECT c.Name, COUNT(*) FROM Words w JOIN Categories c ON c.Id=w.CategoryId
        GROUP BY c.Id ORDER BY COUNT(*) DESC LIMIT 4
        """);

    public static int[] AddedLast30Days() => Enumerable.Range(0, 30).Select(i =>
        Database.Number("SELECT COUNT(*) FROM Words WHERE CreatedDate=$d", ("$d", Day(i - 29)))).ToArray();

    public static List<object[]> PracticeQueue(bool all = false) => Database.Query("""
        SELECT w.Id,w.English,w.Pronunciation,w.Khmer,w.Example FROM Words w
        JOIN ReviewSchedule s ON s.WordId=w.Id
        WHERE $all=1 OR s.DueDate<=$d
        ORDER BY (SELECT COUNT(*) FROM StudyHistory h WHERE h.WordId=w.Id AND h.StudyDate=$d), s.DueDate, w.Id
        """, ("$d", Day()), ("$all", all ? 1 : 0));

    public static void Answer(long id, string result, int seconds)
    {
        int stage = Database.Number("SELECT Stage FROM ReviewSchedule WHERE WordId=$i", ("$i", id));
        int[] gaps = [1, 3, 7, 14, 30];
        stage = result == "Know" ? stage + 1 : result == "Forgot" ? 0 : stage;
        int days = result == "Know" ? gaps[Math.Min(stage, 4)] : result == "Review" ? 1 : 0;
        bool early = result == "Know" && Database.Number("SELECT COUNT(*) FROM ReviewSchedule s WHERE WordId=$i " +
            "AND DueDate>$d AND EXISTS(SELECT 1 FROM StudyHistory WHERE WordId=$i)", ("$i", id), ("$d", Day())) > 0;
        Database.Execute("""
            BEGIN;
            UPDATE ReviewSchedule SET Stage=$s, DueDate=$due WHERE WordId=$i AND $early=0;
            INSERT INTO StudyHistory(WordId,Result,Seconds,StudyDate) VALUES($i,$r,$sec,$d);
            COMMIT;
            """, ("$s", stage), ("$due", Day(days)), ("$i", id), ("$r", result), ("$sec", seconds), ("$d", Day()), ("$early", early ? 1 : 0));
    }

    public static string Schedule() => string.Join("\n\n",
        new[] { ("Today", -3650, 0), ("Tomorrow", 1, 1), ("In 2–7 days", 2, 7), ("Later", 8, 3650) }
        .Select(p => $"●  {p.Item1}: " + Database.Number(
            "SELECT COUNT(*) FROM ReviewSchedule WHERE DueDate BETWEEN $a AND $b",
            ("$a", Day(p.Item2)), ("$b", Day(p.Item3))) + " words"));

    public static List<object[]> Search(string q, long category, string level) => Database.Query("""
        SELECT w.Id,w.English,w.Khmer,c.Name,w.Difficulty,
          CASE WHEN s.Stage>0 THEN 'Learned'
               WHEN EXISTS(SELECT 1 FROM StudyHistory h WHERE h.WordId=w.Id) THEN 'Review' ELSE 'New' END
        FROM Words w JOIN Categories c ON c.Id=w.CategoryId JOIN ReviewSchedule s ON s.WordId=w.Id
        WHERE ($q='' OR instr(lower(w.English),lower($q))>0 OR instr(w.Khmer,$q)>0)
          AND ($c=0 OR w.CategoryId=$c) AND ($l='' OR w.Difficulty=$l)
        ORDER BY w.English COLLATE NOCASE
        """, ("$q", q), ("$c", category), ("$l", level));

    public static Word Get(long id)
    {
        var r = Database.Query("SELECT English,Khmer,Pronunciation,PartOfSpeech,Example,CategoryId," +
            "Difficulty,Notes FROM Words WHERE Id=$i", ("$i", id))[0];
        return new Word($"{r[0]}", $"{r[1]}", $"{r[2]}", $"{r[3]}", $"{r[4]}", (long)r[5], $"{r[6]}", $"{r[7]}");
    }

    public static void Update(long id, Word w) => Database.Execute(
        "UPDATE Words SET English=$e,Khmer=$k,Pronunciation=$p,PartOfSpeech=$s,Example=$x," +
        "CategoryId=$c,Difficulty=$d,Notes=$n WHERE Id=$i",
        ("$e", w.English), ("$k", w.Khmer), ("$p", w.Pronunciation), ("$s", w.PartOfSpeech),
        ("$x", w.Example), ("$c", w.CategoryId), ("$d", w.Difficulty), ("$n", w.Notes), ("$i", id));

    public static void Delete(long id) => Database.Execute("DELETE FROM Words WHERE Id=$i", ("$i", id));

    public static List<object[]> DueBetween(int from, int to) => Database.Query(
        "SELECT w.English,s.DueDate FROM Words w JOIN ReviewSchedule s ON s.WordId=w.Id " +
        "WHERE s.DueDate BETWEEN $a AND $b ORDER BY s.DueDate", ("$a", Day(from)), ("$b", Day(to)));

    public static string SuccessRate()
    {
        int all = Database.Number("SELECT COUNT(*) FROM StudyHistory");
        int known = Database.Number("SELECT COUNT(*) FROM StudyHistory WHERE Result='Know'");
        return all == 0 ? "no answers yet" : $"{known * 100 / all}%";
    }

    public static List<(string, int)> Activity(int days) => Enumerable.Range(0, days).Select(i =>
        (DateTime.Today.AddDays(i - days + 1).ToString("MM/dd"), Database.Number(
            "SELECT COUNT(*) FROM StudyHistory WHERE StudyDate=$d", ("$d", Day(i - days + 1))))).ToList();

    public static List<(string, int)> Distribution() => Database.Query(
        "SELECT c.Name,COUNT(w.Id) FROM Categories c LEFT JOIN Words w ON w.CategoryId=c.Id GROUP BY c.Id")
        .Select(r => ((string)r[0], Convert.ToInt32(r[1]))).ToList();
}
