using KeyMaster.Models;

namespace KeyMaster.Services;

public class LocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _bundles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ru"] = new Dictionary<string, string>
        {
            ["appTitle"] = "KeyMaster — Тренажёр слепой печати кода",
            ["wpm"] = "WPM",
            ["accuracy"] = "Точность",
            ["time"] = "Время",
            ["errors"] = "Ошибки",
            ["uiLanguage"] = "Язык интерфейса",
            ["keyboardOs"] = "ОС клавиатуры",
            ["keyboardSize"] = "Размер",
            ["numpad"] = "NumPad",
            ["yes"] = "Есть",
            ["no"] = "Нет",
            ["weakSymbols"] = "Сложные символы",
            ["weakEmpty"] = "Пока нет",
            ["allTracks"] = "Все",
            ["resetTitle"] = "Сбросить урок",
            ["lessonComplete"] = "Урок завершён",
            ["greatJob"] = "Отличная работа!",
            ["retry"] = "Пройти заново",
            ["nextLesson"] = "Следующий урок →",
            ["menuAria"] = "Настройки и аналитика",
            ["selectLessonAria"] = "Выбор урока",
            ["typingStageAria"] = "Окно набора текста",
            ["keyboardAria"] = "Визуальная клавиатура"
        },
        ["kz"] = new Dictionary<string, string>
        {
            ["appTitle"] = "KeyMaster — Көзсіз жылдам теру тренажёрі",
            ["wpm"] = "WPM",
            ["accuracy"] = "Дәлдік",
            ["time"] = "Уақыт",
            ["errors"] = "Қателер",
            ["uiLanguage"] = "Интерфейс тілі",
            ["keyboardOs"] = "Пернетақта ОС",
            ["keyboardSize"] = "Өлшемі",
            ["numpad"] = "NumPad",
            ["yes"] = "Бар",
            ["no"] = "Жоқ",
            ["weakSymbols"] = "Қиын таңбалар",
            ["weakEmpty"] = "Әзірге жоқ",
            ["allTracks"] = "Барлығы",
            ["resetTitle"] = "Сабақты қайта бастау",
            ["lessonComplete"] = "Сабақ аяқталды",
            ["greatJob"] = "Тамаша нәтиже!",
            ["retry"] = "Қайта өту",
            ["nextLesson"] = "Келесі сабақ →",
            ["menuAria"] = "Баптаулар мен талдау",
            ["selectLessonAria"] = "Сабақты таңдау",
            ["typingStageAria"] = "Мәтін теру аймағы",
            ["keyboardAria"] = "Визуалды пернетақта"
        }
    };

    public UiLocalization GetLocalization(string? lang)
    {
        var normalized = string.Equals(lang, "kz", StringComparison.OrdinalIgnoreCase) ? "kz" : "ru";
        return new UiLocalization(normalized, _bundles[normalized]);
    }

    public Dictionary<string, UiLocalization> GetAllLocalizations()
    {
        return new Dictionary<string, UiLocalization>
        {
            ["ru"] = GetLocalization("ru"),
            ["kz"] = GetLocalization("kz")
        };
    }
}
