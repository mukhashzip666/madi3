using KeyMaster.Models;

namespace KeyMaster.Services;

public class KeyboardLayoutService
{
    private static readonly HashSet<string> LeftHandCodes = new(StringComparer.Ordinal)
    {
        "Backquote", "Digit1", "Digit2", "Digit3", "Digit4", "Digit5",
        "KeyQ", "KeyW", "KeyE", "KeyR", "KeyT",
        "KeyA", "KeyS", "KeyD", "KeyF", "KeyG",
        "KeyZ", "KeyX", "KeyC", "KeyV", "KeyB"
    };

    public KeyboardLayoutResponse BuildLayout(string? mode, string? os)
    {
        var normalizedMode = NormalizeMode(mode);
        var normalizedOs = string.Equals(os, "macos", StringComparison.OrdinalIgnoreCase) ? "macos" : "windows";

        var functionRow = BuildFunctionRow();
        var mainRows = BuildMainRows(normalizedMode, normalizedOs);
        var navTop = new List<KeyDefinition>
        {
            new("PrintScreen", "PrtSc", IsModifier: true, IsFunction: true),
            new("ScrollLock", "ScrLk", IsModifier: true, IsFunction: true),
            new("Pause", "Pause", IsModifier: true, IsFunction: true)
        };
        var navUpper = new List<KeyDefinition>
        {
            new("Insert", "Ins", IsModifier: true),
            new("Home", "Home", IsModifier: true),
            new("PageUp", "PgUp", IsModifier: true)
        };
        var navLower = new List<KeyDefinition>
        {
            new("Delete", "Del", IsModifier: true),
            new("End", "End", IsModifier: true),
            new("PageDown", "PgDn", IsModifier: true)
        };
        var arrowTop = new List<KeyDefinition>
        {
            new("ArrowUp", "↑", IsModifier: true)
        };
        var arrowBottom = new List<KeyDefinition>
        {
            new("ArrowLeft", "←", IsModifier: true),
            new("ArrowDown", "↓", IsModifier: true),
            new("ArrowRight", "→", IsModifier: true)
        };
        var numpadKeys = BuildNumpadKeys();
        var charMap = BuildCharMap(normalizedMode);

        return new KeyboardLayoutResponse(
            Mode: normalizedMode,
            Os: normalizedOs,
            FunctionRow: functionRow,
            MainRows: mainRows,
            NavTopRow: navTop,
            NavUpperRow: navUpper,
            NavLowerRow: navLower,
            ArrowTopRow: arrowTop,
            ArrowBottomRow: arrowBottom,
            NumpadKeys: numpadKeys,
            CharMap: charMap
        );
    }

    private static string NormalizeMode(string? mode)
    {
        return mode?.ToLowerInvariant() switch
        {
            "ru" => "ru",
            "kz" => "kz",
            _ => "en"
        };
    }

    private static List<KeyDefinition> BuildFunctionRow()
    {
        var row = new List<KeyDefinition>
        {
            new("Escape", "Esc", IsModifier: true, IsFunction: true)
        };
        for (var i = 1; i <= 12; i++)
        {
            row.Add(new KeyDefinition($"F{i}", $"F{i}", IsModifier: true, IsFunction: true));
        }
        return row;
    }

    private static List<List<KeyDefinition>> BuildMainRows(string mode, string os)
    {
        var row1 = mode switch
        {
            "ru" => new List<KeyDefinition>
            {
                new("Backquote", "ё", "Ё"),
                new("Digit1", "1", "!"), new("Digit2", "2", "\""), new("Digit3", "3", "№"),
                new("Digit4", "4", ";"), new("Digit5", "5", "%"), new("Digit6", "6", ":"),
                new("Digit7", "7", "?"), new("Digit8", "8", "*"), new("Digit9", "9", "("),
                new("Digit0", "0", ")"), new("Minus", "-", "_"), new("Equal", "=", "+")
            },
            "kz" => new List<KeyDefinition>
            {
                new("Backquote", "(", ")"),
                new("Digit1", "\"", "!"), new("Digit2", "ә", "Ә"), new("Digit3", "і", "І"),
                new("Digit4", "ң", "Ң"), new("Digit5", "ғ", "Ғ"), new("Digit6", ",", ";"),
                new("Digit7", ".", ":"), new("Digit8", "ү", "Ү"), new("Digit9", "ұ", "Ұ"),
                new("Digit0", "қ", "Қ"), new("Minus", "ө", "Ө"), new("Equal", "һ", "Һ")
            },
            _ => new List<KeyDefinition>
            {
                new("Backquote", "`", "~"),
                new("Digit1", "1", "!"), new("Digit2", "2", "@"), new("Digit3", "3", "#"),
                new("Digit4", "4", "$"), new("Digit5", "5", "%"), new("Digit6", "6", "^"),
                new("Digit7", "7", "&"), new("Digit8", "8", "*"), new("Digit9", "9", "("),
                new("Digit0", "0", ")"), new("Minus", "-", "_"), new("Equal", "=", "+")
            }
        };
        row1.Add(new KeyDefinition("Backspace", os == "macos" ? "Delete" : "Backspace", Width: 2.0, IsModifier: true));

        var row2 = new List<KeyDefinition> { new("Tab", "Tab", Width: 1.5, IsModifier: true) };
        if (mode is "ru" or "kz")
        {
            var letters = new (string Code, string Main)[]
            {
                ("KeyQ", "Й"), ("KeyW", "Ц"), ("KeyE", "У"), ("KeyR", "К"), ("KeyT", "Е"),
                ("KeyY", "Н"), ("KeyU", "Г"), ("KeyI", "Ш"), ("KeyO", "Щ"), ("KeyP", "З"),
                ("BracketLeft", "Х"), ("BracketRight", "Ъ")
            };
            foreach (var (code, main) in letters)
            {
                row2.Add(new KeyDefinition(code, main));
            }
            row2.Add(new KeyDefinition("Backslash", "\\", "/", Width: 1.5));
        }
        else
        {
            foreach (var ch in "QWERTYUIOP")
            {
                row2.Add(new KeyDefinition($"Key{ch}", ch.ToString()));
            }
            row2.Add(new KeyDefinition("BracketLeft", "[", "{"));
            row2.Add(new KeyDefinition("BracketRight", "]", "}"));
            row2.Add(new KeyDefinition("Backslash", "\\", "|", Width: 1.5));
        }

        var row3 = new List<KeyDefinition> { new("CapsLock", "Caps", Width: 1.75, IsModifier: true) };
        if (mode is "ru" or "kz")
        {
            var letters = new (string Code, string Main)[]
            {
                ("KeyA", "Ф"), ("KeyS", "Ы"), ("KeyD", "В"), ("KeyF", "А"), ("KeyG", "П"),
                ("KeyH", "Р"), ("KeyJ", "О"), ("KeyK", "Л"), ("KeyL", "Д"),
                ("Semicolon", "Ж"), ("Quote", "Э")
            };
            foreach (var (code, main) in letters)
            {
                row3.Add(new KeyDefinition(code, main));
            }
        }
        else
        {
            foreach (var ch in "ASDFGHJKL")
            {
                row3.Add(new KeyDefinition($"Key{ch}", ch.ToString()));
            }
            row3.Add(new KeyDefinition("Semicolon", ";", ":"));
            row3.Add(new KeyDefinition("Quote", "'", "\""));
        }
        row3.Add(new KeyDefinition("Enter", os == "macos" ? "Return ↵" : "Enter ↵", Width: 2.25, IsModifier: true));

        var row4 = new List<KeyDefinition> { new("ShiftLeft", "Shift ⇧", Width: 2.25, IsModifier: true) };
        if (mode is "ru" or "kz")
        {
            var letters = new (string Code, string Main)[]
            {
                ("KeyZ", "Я"), ("KeyX", "Ч"), ("KeyC", "С"), ("KeyV", "М"), ("KeyB", "И"),
                ("KeyN", "Т"), ("KeyM", "Ь"), ("Comma", "Б"), ("Period", "Ю")
            };
            foreach (var (code, main) in letters)
            {
                row4.Add(new KeyDefinition(code, main));
            }
            row4.Add(mode == "kz"
                ? new KeyDefinition("Slash", "№", "?")
                : new KeyDefinition("Slash", ".", ","));
        }
        else
        {
            foreach (var ch in "ZXCVBNM")
            {
                row4.Add(new KeyDefinition($"Key{ch}", ch.ToString()));
            }
            row4.Add(new KeyDefinition("Comma", ",", "<"));
            row4.Add(new KeyDefinition("Period", ".", ">"));
            row4.Add(new KeyDefinition("Slash", "/", "?"));
        }
        row4.Add(new KeyDefinition("ShiftRight", "Shift ⇧", Width: 2.75, IsModifier: true));

        var row5 = BuildBottomRow(os);

        return new List<List<KeyDefinition>> { row1, row2, row3, row4, row5 };
    }

    private static List<KeyDefinition> BuildBottomRow(string os)
    {
        if (os == "macos")
        {
            return new List<KeyDefinition>
            {
                new("ControlLeft", "Ctrl", Width: 1.25, IsModifier: true),
                new("AltLeft", "Opt ⌥", Width: 1.25, IsModifier: true),
                new("MetaLeft", "Cmd ⌘", Width: 1.5, IsModifier: true),
                new("Space", "Space", Width: 6.0, IsModifier: true),
                new("MetaRight", "Cmd ⌘", Width: 1.5, IsModifier: true),
                new("AltRight", "Opt ⌥", Width: 1.25, IsModifier: true),
                new("ControlRight", "Ctrl", Width: 1.25, IsModifier: true)
            };
        }

        return new List<KeyDefinition>
        {
            new("ControlLeft", "Ctrl", Width: 1.25, IsModifier: true),
            new("MetaLeft", "Win", Width: 1.25, IsModifier: true),
            new("AltLeft", "Alt", Width: 1.25, IsModifier: true),
            new("Space", "Space", Width: 5.25, IsModifier: true),
            new("AltRight", "Alt", Width: 1.25, IsModifier: true),
            new("MetaRight", "Win", Width: 1.25, IsModifier: true),
            new("ContextMenu", "Menu", Width: 1.25, IsModifier: true),
            new("ControlRight", "Ctrl", Width: 1.25, IsModifier: true)
        };
    }

    private static List<KeyDefinition> BuildNumpadKeys()
    {
        return new List<KeyDefinition>
        {
            new("NumLock", "Num", IsModifier: true),
            new("NumpadDivide", "/", IsModifier: true),
            new("NumpadMultiply", "*", IsModifier: true),
            new("NumpadSubtract", "-", IsModifier: true),

            new("Numpad7", "7"),
            new("Numpad8", "8"),
            new("Numpad9", "9"),
            new("NumpadAdd", "+", IsModifier: true, ExtraClass: "numpad-tall"),

            new("Numpad4", "4"),
            new("Numpad5", "5"),
            new("Numpad6", "6"),

            new("Numpad1", "1"),
            new("Numpad2", "2"),
            new("Numpad3", "3"),
            new("NumpadEnter", "↵", IsModifier: true, ExtraClass: "numpad-tall"),

            new("Numpad0", "0", ExtraClass: "numpad-wide"),
            new("NumpadDecimal", ".")
        };
    }

    private static Dictionary<string, CharKeyMapping> BuildCharMap(string mode)
    {
        var map = new Dictionary<string, CharKeyMapping>(StringComparer.Ordinal);

        void Add(string ch, string code, bool shift = false, string? numpad = null)
        {
            var shiftSide = LeftHandCodes.Contains(code) ? "ShiftRight" : "ShiftLeft";
            map[ch] = new CharKeyMapping(code, shift, numpad, shiftSide);
        }

        void AddPair(string lower, string upper, string code, string? numpadBase = null, string? numpadShift = null)
        {
            Add(lower, code, false, numpadBase);
            Add(upper, code, true, numpadShift);
        }

        if (mode is "ru" or "kz")
        {
            var cyrillicMap = new (string Lower, string Upper, string Code)[]
            {
                ("й", "Й", "KeyQ"), ("ц", "Ц", "KeyW"), ("у", "У", "KeyE"), ("к", "К", "KeyR"), ("е", "Е", "KeyT"),
                ("н", "Н", "KeyY"), ("г", "Г", "KeyU"), ("ш", "Ш", "KeyI"), ("щ", "Щ", "KeyO"), ("з", "З", "KeyP"),
                ("х", "Х", "BracketLeft"), ("ъ", "Ъ", "BracketRight"),
                ("ф", "Ф", "KeyA"), ("ы", "Ы", "KeyS"), ("в", "В", "KeyD"), ("а", "А", "KeyF"), ("п", "П", "KeyG"),
                ("р", "Р", "KeyH"), ("о", "О", "KeyJ"), ("л", "Л", "KeyK"), ("д", "Д", "KeyL"),
                ("ж", "Ж", "Semicolon"), ("э", "Э", "Quote"),
                ("я", "Я", "KeyZ"), ("ч", "Ч", "KeyX"), ("с", "С", "KeyC"), ("м", "М", "KeyV"), ("и", "И", "KeyB"),
                ("т", "Т", "KeyN"), ("ь", "Ь", "KeyM"), ("б", "Б", "Comma"), ("ю", "Ю", "Period")
            };
            foreach (var (lower, upper, code) in cyrillicMap)
            {
                AddPair(lower, upper, code);
            }

            if (mode == "ru")
            {
                AddPair("ё", "Ё", "Backquote");
                AddPair("1", "!", "Digit1", "Numpad1");
                AddPair("2", "\"", "Digit2", "Numpad2");
                AddPair("3", "№", "Digit3", "Numpad3");
                AddPair("4", ";", "Digit4", "Numpad4");
                AddPair("5", "%", "Digit5", "Numpad5");
                AddPair("6", ":", "Digit6", "Numpad6");
                AddPair("7", "?", "Digit7", "Numpad7");
                AddPair("8", "*", "Digit8", "Numpad8", "NumpadMultiply");
                AddPair("9", "(", "Digit9", "Numpad9");
                AddPair("0", ")", "Digit0", "Numpad0");
                AddPair("-", "_", "Minus", "NumpadSubtract");
                AddPair("=", "+", "Equal", null, "NumpadAdd");
                AddPair(".", ",", "Slash", "NumpadDecimal");
                AddPair("\\", "/", "Backslash", null, "NumpadDivide");
            }
            else
            {
                // Standard Kazakh layout top row
                AddPair("(", ")", "Backquote");
                AddPair("\"", "!", "Digit1");
                AddPair("ә", "Ә", "Digit2");
                AddPair("і", "І", "Digit3");
                AddPair("ң", "Ң", "Digit4");
                AddPair("ғ", "Ғ", "Digit5");
                AddPair(",", ";", "Digit6");
                AddPair(".", ":", "Digit7", "NumpadDecimal");
                AddPair("ү", "Ү", "Digit8");
                AddPair("ұ", "Ұ", "Digit9");
                AddPair("қ", "Қ", "Digit0");
                AddPair("ө", "Ө", "Minus");
                AddPair("һ", "Һ", "Equal");
                AddPair("№", "?", "Slash");
                AddPair("\\", "/", "Backslash", null, "NumpadDivide");
                // Hyphen & digits remain reachable via NumPad
                Add("-", "NumpadSubtract", false, "NumpadSubtract");
                for (var d = 0; d <= 9; d++)
                {
                    Add(d.ToString(), $"Numpad{d}", false, $"Numpad{d}");
                }
            }
        }
        else
        {
            for (var c = 'a'; c <= 'z'; c++)
            {
                var upper = char.ToUpperInvariant(c);
                AddPair(c.ToString(), upper.ToString(), $"Key{upper}");
            }

            AddPair("1", "!", "Digit1", "Numpad1");
            AddPair("2", "@", "Digit2", "Numpad2");
            AddPair("3", "#", "Digit3", "Numpad3");
            AddPair("4", "$", "Digit4", "Numpad4");
            AddPair("5", "%", "Digit5", "Numpad5");
            AddPair("6", "^", "Digit6", "Numpad6");
            AddPair("7", "&", "Digit7", "Numpad7");
            AddPair("8", "*", "Digit8", "Numpad8", "NumpadMultiply");
            AddPair("9", "(", "Digit9", "Numpad9");
            AddPair("0", ")", "Digit0", "Numpad0");

            AddPair("`", "~", "Backquote");
            AddPair("-", "_", "Minus", "NumpadSubtract");
            AddPair("=", "+", "Equal", null, "NumpadAdd");
            AddPair("[", "{", "BracketLeft");
            AddPair("]", "}", "BracketRight");
            AddPair("\\", "|", "Backslash");
            AddPair(";", ":", "Semicolon");
            AddPair("'", "\"", "Quote");
            AddPair(",", "<", "Comma");
            AddPair(".", ">", "Period", "NumpadDecimal");
            AddPair("/", "?", "Slash", "NumpadDivide");
        }

        Add(" ", "Space");
        Add("\n", "Enter", false, "NumpadEnter");
        Add("\t", "Tab");

        return map;
    }
}
