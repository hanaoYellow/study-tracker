using StudyTracker.Models;

namespace StudyTracker.Services;

public class StudyDataService
{
    private int _nextId = 1;
    private readonly List<StudyRecord> _records = new();

    public StudyDataService()
    {
        // サンプルデータ（インメモリ）
        var sampleData = new List<(string subject, int minutes, int score, int daysAgo)>
        {
            ("国語",  90,  72, 10),
            ("数学", 120,  55, 10),
            ("英語",  60,  88, 10),
            ("理科",  45,  63, 10),
            ("社会",  75,  79, 10),
            ("国語",  60,  75,  3),
            ("数学", 150,  60,  3),
            ("英語",  90,  91,  3),
            ("理科",  60,  68,  3),
            ("社会",  30,  82,  3),
        };

        foreach (var (subject, minutes, score, daysAgo) in sampleData)
        {
            _records.Add(new StudyRecord
            {
                Id          = _nextId++,
                Subject     = subject,
                StudyMinutes = minutes,
                Score       = score,
                StudyDate   = DateOnly.FromDateTime(DateTime.Today.AddDays(-daysAgo)),
            });
        }
    }

    public List<StudyRecord> GetAll() => _records.ToList();

    public void Add(StudyRecord record)
    {
        record.Id = _nextId++;
        _records.Add(record);
    }

    /// <summary>教科ごとの最新スコアを返す</summary>
    public Dictionary<string, int> GetLatestScoresBySubject()
    {
        return _records
            .Where(r => r.Score.HasValue)
            .GroupBy(r => r.Subject)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(r => r.StudyDate).First().Score!.Value
            );
    }

    /// <summary>教科ごとの合計学習時間（分）を返す</summary>
    public Dictionary<string, int> GetTotalMinutesBySubject()
    {
        return _records
            .GroupBy(r => r.Subject)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(r => r.StudyMinutes)
            );
    }
}
