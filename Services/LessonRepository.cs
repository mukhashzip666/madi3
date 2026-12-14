using KeyMaster.Models;

namespace KeyMaster.Services;

public class LessonRepository
{
    private readonly List<LessonTrack> _tracks;

    public LessonRepository()
    {
        _tracks = new List<LessonTrack>
        {
            new(
                TrackId: "cpp",
                Language: "C++",
                LabelRu: "C++",
                LabelKz: "C++",
                KeyboardMode: "en",
                DescriptionRu: "Указатели, пространства имён, потоки вывода и циклы",
                DescriptionKz: "Көрсеткіштер, атаулар кеңістігі, шығару ағындары және циклдер",
                Lessons: new List<Lesson>
                {
                    new(
                        Id: "cpp-1",
                        Language: "C++",
                        KeyboardMode: "en",
                        TitleRu: "Указатели и потоки вывода (::, <<, *)",
                        TitleKz: "Көрсеткіштер және шығару ағыны (::, <<, *)",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "::", "<<", "*", ";", "&" },
                        Text: "std::cout << *ptr; std::vector<int> v = {1, 2, 3}; auto* p = &v[0]; std::cout << *p << std::endl;"
                    ),
                    new(
                        Id: "cpp-2",
                        Language: "C++",
                        KeyboardMode: "en",
                        TitleRu: "Цикл for и накопление суммы ({}, ++, [])",
                        TitleKz: "for циклі және қосындыны есептеу ({}, ++, [])",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "++", "+=", "[]", "{}", "<" },
                        Text: "int sum = 0; for (int i = 0; i < n; ++i) { sum += arr[i]; } std::cout << \"Sum: \" << sum;"
                    ),
                    new(
                        Id: "cpp-3",
                        Language: "C++",
                        KeyboardMode: "en",
                        TitleRu: "Умные указатели и оператор ->",
                        TitleKz: "Ақылды көрсеткіштер және -> операторы",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "->", "::", "<>", ">>", "&" },
                        Text: "auto node = std::make_unique<Node>(42); node->next = nullptr; std::cin >> value; if (node && node->val > 0) { return node->val; }"
                    )
                }
            ),
            new(
                TrackId: "csharp",
                Language: "C#",
                LabelRu: "C#",
                LabelKz: "C#",
                KeyboardMode: "en",
                DescriptionRu: "Свойства, LINQ-лямбды, null-операторы и асинхронность",
                DescriptionKz: "Қасиеттер, LINQ-лямбдалар, null-операторлар және асинхрондылық",
                Lessons: new List<Lesson>
                {
                    new(
                        Id: "cs-1",
                        Language: "C#",
                        KeyboardMode: "en",
                        TitleRu: "LINQ и лямбда-выражения (=>, ., ;)",
                        TitleKz: "LINQ және лямбда өрнектері (=>, ., ;)",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "=>", ".", ";", "()", "<>" },
                        Text: "var items = list.Where(x => x.IsActive).OrderBy(x => x.Id).ToList();"
                    ),
                    new(
                        Id: "cs-2",
                        Language: "C#",
                        KeyboardMode: "en",
                        TitleRu: "Async/Await и обобщения (Task<T>)",
                        TitleKz: "Async/Await және жалпылау (Task<T>)",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "<>", "()", "{}", ";", "\"" },
                        Text: "public async Task<int> GetCountAsync(string path) { var text = await File.ReadAllTextAsync(path); return text.Length; }"
                    ),
                    new(
                        Id: "cs-3",
                        Language: "C#",
                        KeyboardMode: "en",
                        TitleRu: "Свойства и null-операторы (?., ??)",
                        TitleKz: "Қасиеттер және null-операторлар (?., ??)",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "?.", "??", "{}", ";", "?" },
                        Text: "public string? Name { get; set; } var title = user?.Profile?.Name ?? \"Guest\"; Console.WriteLine($\"Hello, {title}!\");"
                    ),
                    new(
                        Id: "cs-4",
                        Language: "C#",
                        KeyboardMode: "en",
                        TitleRu: "Records и pattern matching (switch)",
                        TitleKz: "Records және pattern matching (switch)",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "=>", "{", "}", "_", ";" },
                        Text: "public record User(string Name, int Score); var rank = user.Score switch { >= 90 => \"S\", >= 70 => \"A\", _ => \"B\" };"
                    )
                }
            ),
            new(
                TrackId: "python",
                Language: "Python",
                LabelRu: "Python",
                LabelKz: "Python",
                KeyboardMode: "en",
                DescriptionRu: "Списковые включения, словари, функции и f-строки",
                DescriptionKz: "Тізім генераторлары, сөздіктер, функциялар және f-жолдар",
                Lessons: new List<Lesson>
                {
                    new(
                        Id: "py-1",
                        Language: "Python",
                        KeyboardMode: "en",
                        TitleRu: "List Comprehension и остаток (%, ==)",
                        TitleKz: "List Comprehension және қалдық (%, ==)",
                        DifficultyRu: "Базовый",
                        DifficultyKz: "Негізгі",
                        FocusSymbols: new[] { "[]", "*", "%", "==", "=" },
                        Text: "squares = [x * x for x in range(10) if x % 2 == 0] data = [x ** 2 for x in range(1, 11) if x % 2 == 0]"
                    ),
                    new(
                        Id: "py-2",
                        Language: "Python",
                        KeyboardMode: "en",
                        TitleRu: "Словари, f-строки и двоеточия (:, {}, _)",
                        TitleKz: "Сөздіктер, f-жолдар және қос нүкте (:, {}, _)",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { ":", "{}", "_", "\"", "'" },
                        Text: "user_map = {\"id\": 101, \"role\": \"dev\"} msg = f\"User #{user_map['id']} [{user_map['role']}]\""
                    ),
                    new(
                        Id: "py-3",
                        Language: "Python",
                        KeyboardMode: "en",
                        TitleRu: "Функции, *args и **kwargs",
                        TitleKz: "Функциялар, *args және **kwargs",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "**", "*", ":", "_", "()" },
                        Text: "def calc_total(base_rate, *args, **kwargs): bonus = kwargs.get(\"bonus\", 0); return base_rate + sum(args) + bonus"
                    )
                }
            ),
            new(
                TrackId: "rust",
                Language: "Rust",
                LabelRu: "Rust",
                LabelKz: "Rust",
                KeyboardMode: "en",
                DescriptionRu: "Владение, изменяемые ссылки, pattern matching и Option/Result",
                DescriptionKz: "Иелену, өзгермелі сілтемелер, pattern matching және Option/Result",
                Lessons: new List<Lesson>
                {
                    new(
                        Id: "rs-1",
                        Language: "Rust",
                        KeyboardMode: "en",
                        TitleRu: "Владение и match с Option (=>, {}, :)",
                        TitleKz: "Иелену және Option-мен match (=>, {}, :)",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "=>", ":", "{}", "+=", ";" },
                        Text: "let mut score: u32 = 0; match item { Some(v) => score += v, None => {} }"
                    ),
                    new(
                        Id: "rs-2",
                        Language: "Rust",
                        KeyboardMode: "en",
                        TitleRu: "Result<T, E> и обработка ошибок (<>, &)",
                        TitleKz: "Result<T, E> және қателерді өңдеу (<>, &)",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "<>", "&", "=>", "::", "\"" },
                        Text: "let res: Result<i32, &str> = match val { Some(n) => Ok(n * 2), None => Err(\"empty\") };"
                    ),
                    new(
                        Id: "rs-3",
                        Language: "Rust",
                        KeyboardMode: "en",
                        TitleRu: "Функции, &mut ссылки и возврат (->)",
                        TitleKz: "Функциялар, &mut сілтемелер және қайтару (->)",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "->", "&mut", "::", "()", ";" },
                        Text: "fn push_item(buf: &mut Vec<String>, s: &str) -> usize { buf.push(String::from(s)); buf.len() }"
                    )
                }
            ),
            new(
                TrackId: "ru",
                Language: "Русский",
                LabelRu: "Русский",
                LabelKz: "Орысша",
                KeyboardMode: "ru",
                DescriptionRu: "Слепой ввод на русском языке (раскладка ЙЦУКЕН) и IT-терминология",
                DescriptionKz: "Орыс тілінде көзсіз теру (ЙЦУКЕН пернетақтасы) және IT терминдері",
                Lessons: new List<Lesson>
                {
                    new(
                        Id: "ru-1",
                        Language: "Русский",
                        KeyboardMode: "ru",
                        TitleRu: "Базовый ряд ЙЦУКЕН (фыва олдж)",
                        TitleKz: "ЙЦУКЕН негізгі қатары (фыва олдж)",
                        DifficultyRu: "Базовый",
                        DifficultyKz: "Негізгі",
                        FocusSymbols: new[] { "ф", "ы", "в", "а", "о", "л", "д", "ж" },
                        Text: "фыва олдж авыф ждло вода лава жажда; флаг зал лад; алфавит и слово."
                    ),
                    new(
                        Id: "ru-2",
                        Language: "Русский",
                        KeyboardMode: "ru",
                        TitleRu: "Разработка и архитектура ПО",
                        TitleKz: "Бағдарламалық жасақтама және архитектура",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { ",", ".", ":", "-", "«" },
                        Text: "Чистый код легко читать и поддерживать. Хороший алгоритм экономит время сервера и память устройства."
                    ),
                    new(
                        Id: "ru-3",
                        Language: "Русский",
                        KeyboardMode: "ru",
                        TitleRu: "Пунктуация, цифры и заглавные буквы",
                        TitleKz: "Тыныс белгілері, сандар және бас әріптер",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "!", "?", ":", ";", "№" },
                        Text: "Задача №104: проверить API, исправить ошибку в 15:30 и запустить тесты! Всё работает стабильно?"
                    ),
                    new(
                        Id: "ru-4",
                        Language: "Русский",
                        KeyboardMode: "ru",
                        TitleRu: "Техническая документация и термины",
                        TitleKz: "Техникалық құжаттама және терминдер",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { ",", ".", "-", ":", ";" },
                        Text: "Сервер обрабатывает запросы асинхронно: сначала проверяется формат данных, затем выполняется расчёт метрик и возвращается ответ."
                    ),
                    new(
                        Id: "ru-5",
                        Language: "Русский",
                        KeyboardMode: "ru",
                        TitleRu: "Скоростной набор: верхний и нижний ряды",
                        TitleKz: "Жылдам теру: жоғарғы және төменгі қатарлар",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "й", "ц", "щ", "ъ", "э", "ю" },
                        Text: "Объёмный отчёт за сентябрь и октябрь готов: интерфейс стал проще, а скорость отклика выросла на 40%."
                    )
                }
            ),
            new(
                TrackId: "kz",
                Language: "Қазақша",
                LabelRu: "Қазақша",
                LabelKz: "Қазақша",
                KeyboardMode: "kz",
                DescriptionRu: "Слепой ввод на казахском языке (ә, і, ң, ғ, ү, ұ, қ, ө, һ)",
                DescriptionKz: "Қазақ тілінде көзсіз теру (ә, і, ң, ғ, ү, ұ, қ, ө, һ төл дыбыстары)",
                Lessons: new List<Lesson>
                {
                    new(
                        Id: "kz-1",
                        Language: "Қазақша",
                        KeyboardMode: "kz",
                        TitleRu: "Казахские специфические буквы (ә, і, ң, ғ, ү, ұ, қ, ө, һ)",
                        TitleKz: "Қазақтың төл дыбыстары (ә, і, ң, ғ, ү, ұ, қ, ө, һ)",
                        DifficultyRu: "Базовый",
                        DifficultyKz: "Негізгі",
                        FocusSymbols: new[] { "ә", "і", "ң", "ғ", "ү", "ұ", "қ", "ө", "һ" },
                        Text: "әлем білім ғылым өнер ұлыс құндылық үлгі жиһаз; қазақ тілі - бай әрі көркем тіл."
                    ),
                    new(
                        Id: "kz-2",
                        Language: "Қазақша",
                        KeyboardMode: "kz",
                        TitleRu: "Бағдарламалау және цифрлық технологиялар",
                        TitleKz: "Бағдарламалау және цифрлық технологиялар",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "қ", "ғ", "ң", "ү", "і", "ө" },
                        Text: "Жылдам әрі қатесіз теру - әрбір бағдарламашы үшін маңызды дағды. Таза код жобаны дамытуды жеңілдетеді."
                    ),
                    new(
                        Id: "kz-3",
                        Language: "Қазақша",
                        KeyboardMode: "kz",
                        TitleRu: "Заглавные буквы и пунктуация на казахском",
                        TitleKz: "Бас әріптер және тыныс белгілері",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "Қ", "Ө", "Ә", "Ұ", ",", ".", ":" },
                        Text: "Қазақстан, Алматы, Астана: жаңа жүйе сәтті іске қосылды! Деректер базасы мен сервер үздіксіз жұмыс істейді."
                    ),
                    new(
                        Id: "kz-4",
                        Language: "Қазақша",
                        KeyboardMode: "kz",
                        TitleRu: "Алгоритмы и разработка на казахском",
                        TitleKz: "Алгоритмдер және бағдарлама әзірлеу",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "ә", "ғ", "қ", "ң", "ө", "ү", "ұ", "і" },
                        Text: "Бағдарламалық жүйені жобалау кезінде қауіпсіздік, өнімділік және қолданушыға ыңғайлы интерфейс өте маңызды."
                    ),
                    new(
                        Id: "kz-5",
                        Language: "Қазақша",
                        KeyboardMode: "kz",
                        TitleRu: "Практика төл дыбыстар (ә, і, ң, ғ, ү, ұ, қ, ө, һ)",
                        TitleKz: "Төл дыбыстарды жылдам теру жаттығуы",
                        DifficultyRu: "Сложный",
                        DifficultyKz: "Күрделі",
                        FocusSymbols: new[] { "Ә", "І", "Ң", "Ғ", "Ү", "Ұ", "Қ", "Ө", "Һ" },
                        Text: "Өркендеу мен білім жолында үздіксіз ізденіс қажет: жаңа өнімдер, ақылды құрылғылар және ұлттық жобалар дамып келеді."
                    )
                }
            ),
            new(
                TrackId: "base",
                Language: "База и NumPad",
                LabelRu: "База",
                LabelKz: "База",
                KeyboardMode: "en",
                DescriptionRu: "Базовый ряд, парные скобки и тренировка цифрового блока NumPad",
                DescriptionKz: "Негізгі қатар, жақшалар және NumPad сандық блогын жаттықтыру",
                Lessons: new List<Lesson>
                {
                    new(
                        Id: "base-1",
                        Language: "База и NumPad",
                        KeyboardMode: "en",
                        TitleRu: "Базовый ряд (Home Row) и точка с запятой",
                        TitleKz: "Негізгі қатар (Home Row) және нүктелі үтір",
                        DifficultyRu: "Базовый",
                        DifficultyKz: "Негізгі",
                        FocusSymbols: new[] { ";", "a", "s", "d", "f", "j", "k", "l" },
                        Text: "asdf jkl; fjdk slaj; ask dad; fall flask; add salad; jkl; asdf;"
                    ),
                    new(
                        Id: "base-2",
                        Language: "База и NumPad",
                        KeyboardMode: "en",
                        TitleRu: "Скобки и спецсимволы программиста",
                        TitleKz: "Жақшалар және бағдарламашы таңбалары",
                        DifficultyRu: "Средний",
                        DifficultyKz: "Орташа",
                        FocusSymbols: new[] { "{}", "[]", "()", "\"", "'", "&", "*" },
                        Text: "{ [ ( ) ] } \"str\" 'c' && || != >= <= += -= *= /= :: -> =>"
                    ),
                    new(
                        Id: "base-3",
                        Language: "База и NumPad",
                        KeyboardMode: "en",
                        TitleRu: "Цифровой блок NumPad и операторы",
                        TitleKz: "NumPad сандық блогы және операторлар",
                        DifficultyRu: "Базовый",
                        DifficultyKz: "Негізгі",
                        FocusSymbols: new[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "+", "-", "*", "/" },
                        Text: "1024 + 2048 = 3072; 4096 / 64 = 64; 98.5 - 12.75 = 85.75; 7 * 8 * 9 = 504;"
                    )
                }
            )
        };
    }

    public IReadOnlyList<LessonTrack> GetAllTracks() => _tracks;

    public Lesson? FindLessonById(string lessonId)
    {
        return _tracks
            .SelectMany(t => t.Lessons)
            .FirstOrDefault(l => string.Equals(l.Id, lessonId, StringComparison.OrdinalIgnoreCase));
    }
}
