namespace KeyMaster.Models;

public record Lesson(
    string Id,
    string Language,
    string KeyboardMode, // "en" | "ru" | "kz"
    string TitleRu,
    string TitleKz,
    string DifficultyRu,
    string DifficultyKz,
    string[] FocusSymbols,
    string Text
);

public record LessonTrack(
    string TrackId,
    string Language,
    string LabelRu,
    string LabelKz,
    string KeyboardMode,
    string DescriptionRu,
    string DescriptionKz,
    List<Lesson> Lessons
);

public record KeyDefinition(
    string Code,
    string Main,
    string Shift = "",
    double Width = 1.0,
    bool IsModifier = false,
    bool IsFunction = false,
    string ExtraClass = ""
);

public record CharKeyMapping(
    string Code,
    bool Shift,
    string? NumpadCode,
    string ShiftSide
);

public record KeyboardLayoutResponse(
    string Mode,
    string Os,
    List<KeyDefinition> FunctionRow,
    List<List<KeyDefinition>> MainRows,
    List<KeyDefinition> NavTopRow,
    List<KeyDefinition> NavUpperRow,
    List<KeyDefinition> NavLowerRow,
    List<KeyDefinition> ArrowTopRow,
    List<KeyDefinition> ArrowBottomRow,
    List<KeyDefinition> NumpadKeys,
    Dictionary<string, CharKeyMapping> CharMap
);

public record SessionEvaluationRequest(
    string LessonId,
    string Language,
    int TotalKeystrokes,
    int CorrectKeystrokes,
    int ErrorCount,
    double ElapsedSeconds,
    Dictionary<string, int> WeakSymbols
);

public record WeakSymbolStat(
    string Symbol,
    int Count
);

public record SessionEvaluationResponse(
    string LessonId,
    string Language,
    int Wpm,
    int Accuracy,
    string FormattedTime,
    int ErrorCount,
    string GradeRu,
    string GradeKz,
    List<WeakSymbolStat> TopWeakSymbols,
    DateTime CompletedAtUtc
);

public record OverallStatsResponse(
    int CompletedSessions,
    int BestWpm,
    int AverageAccuracy,
    List<WeakSymbolStat> GlobalWeakSymbols
);

public record UiLocalization(
    string Lang,
    Dictionary<string, string> Strings
);
