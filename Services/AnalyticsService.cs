using System.Collections.Concurrent;
using KeyMaster.Models;

namespace KeyMaster.Services;

public class AnalyticsService
{
    private readonly ConcurrentBag<SessionEvaluationResponse> _history = new();
    private readonly ConcurrentDictionary<string, int> _globalWeakSymbols = new(StringComparer.Ordinal);

    public SessionEvaluationResponse EvaluateSession(SessionEvaluationRequest request)
    {
        var elapsed = Math.Max(0.1, request.ElapsedSeconds);
        var wpm = elapsed < 0.5 || request.CorrectKeystrokes <= 0
            ? 0
            : (int)Math.Round((request.CorrectKeystrokes / 5.0) / (elapsed / 60.0));

        var accuracy = request.TotalKeystrokes <= 0
            ? 100
            : Math.Max(0, (int)Math.Round(((double)(request.TotalKeystrokes - request.ErrorCount) / request.TotalKeystrokes) * 100.0));

        var secs = (int)Math.Floor(request.ElapsedSeconds);
        var formattedTime = $"{secs / 60:00}:{secs % 60:00}";

        var (gradeRu, gradeKz) = CalculateGrade(wpm, accuracy);

        var weakList = (request.WeakSymbols ?? new Dictionary<string, int>())
            .Where(kv => kv.Value > 0)
            .OrderByDescending(kv => kv.Value)
            .Take(12)
            .Select(kv => new WeakSymbolStat(FormatSymbol(kv.Key), kv.Value))
            .ToList();

        foreach (var item in weakList)
        {
            _globalWeakSymbols.AddOrUpdate(item.Symbol, item.Count, (_, existing) => existing + item.Count);
        }

        var response = new SessionEvaluationResponse(
            LessonId: request.LessonId,
            Language: request.Language,
            Wpm: wpm,
            Accuracy: accuracy,
            FormattedTime: formattedTime,
            ErrorCount: request.ErrorCount,
            GradeRu: gradeRu,
            GradeKz: gradeKz,
            TopWeakSymbols: weakList,
            CompletedAtUtc: DateTime.UtcNow
        );

        _history.Add(response);
        return response;
    }

    public OverallStatsResponse GetOverallStats()
    {
        var sessions = _history.ToList();
        if (sessions.Count == 0)
        {
            return new OverallStatsResponse(0, 0, 100, new List<WeakSymbolStat>());
        }

        var bestWpm = sessions.Max(s => s.Wpm);
        var avgAcc = (int)Math.Round(sessions.Average(s => s.Accuracy));
        var topWeak = _globalWeakSymbols
            .OrderByDescending(kv => kv.Value)
            .Take(10)
            .Select(kv => new WeakSymbolStat(kv.Key, kv.Value))
            .ToList();

        return new OverallStatsResponse(sessions.Count, bestWpm, avgAcc, topWeak);
    }

    private static (string GradeRu, string GradeKz) CalculateGrade(int wpm, int accuracy)
    {
        if (accuracy >= 98 && wpm >= 60)
            return ("Мастер слепой печати!", "Көзсіз теру шебері!");
        if (accuracy >= 95 && wpm >= 40)
            return ("Отличный темп и точность!", "Тамаша жылдамдық пен дәлдік!");
        if (accuracy >= 90)
            return ("Хорошая работа!", "Жақсы нәтиже!");
        return ("Есть над чем поработать — тренируйте сложные символы.", "Жаттығуды жалғастырыңыз — қиын таңбаларға назар аударыңыз.");
    }

    private static string FormatSymbol(string raw)
    {
        return raw switch
        {
            " " => "SPACE",
            "\n" => "ENTER",
            "\t" => "TAB",
            _ => raw
        };
    }
}
