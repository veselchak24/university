using System.Globalization; // Независимое от языка системы чтение чисел.

namespace ProductionModel;

internal static class KnowledgeBase
{
    // Строки с # содержат комментарии и не являются записями базы.
    private static IEnumerable<string> ReadRecords(string path) =>
        File.ReadLines(path).Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith('#'));

    // В TSV десятичный разделитель всегда точка независимо от языка системы.
    public static bool TryReadConfidence(string text, out double confidence) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out confidence)
        // NaN, бесконечность и значения вне диапазона не допускаются.
        && double.IsFinite(confidence) && confidence is >= 0 and <= 1;

    // Загружаем факты до правил, чтобы затем проверить ссылки.
    public static Dictionary<string, Fact> LoadFacts(string path)
    {
        // Регистр букв в ID не влияет на поиск.
        var facts = new Dictionary<string, Fact>(StringComparer.OrdinalIgnoreCase);
        // Каждая запись TSV описывает один факт.
        foreach (var line in ReadRecords(path))
        {
            // Поля разделены табуляцией.
            var fields = line.Split('\t');
            // Проверяем число полей, ID, признак наблюдения и коэффициент.
            if (fields.Length != 4 || string.IsNullOrWhiteSpace(fields[0])
                || !bool.TryParse(fields[2], out var observation)
                || !TryReadConfidence(fields[3], out var confidence))
                // Указываем исходную строку для исправления базы.
                throw new FormatException($"Некорректная запись факта: {line}");

            // Повтор идентификатора делает ссылки на факты неоднозначными.
            if (!facts.TryAdd(fields[0], new Fact(fields[0], fields[1], observation, confidence)))
                throw new FormatException($"Повтор факта {fields[0]}.");
        }
        // Проверяем минимальный размер базы по условию задания.
        if (facts.Count < 50) throw new InvalidDataException("В базе должно быть не менее 50 фактов.");
        // Возвращаем факты для проверки правил и вывода.
        return facts;
    }

    // Загружаем правила и проверяем их ссылки на факты.
    public static List<Rule> LoadRules(string path, IReadOnlyDictionary<string, Fact> facts)
    {
        // Сохраняем порядок правил из файла.
        var rules = new List<Rule>();
        // Отдельное множество позволяет находить повторные ID.
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // Читаем правила по одному.
        foreach (var line in ReadRecords(path))
        {
            // Извлекаем ID, посылки, заключение, вес и объяснение.
            var fields = line.Split('\t');
            // Проверяем структуру и коэффициент правила.
            if (fields.Length != 5 || string.IsNullOrWhiteSpace(fields[0])
                || !TryReadConfidence(fields[3], out var confidence))
                // Строка не соответствует формату правила.
                throw new FormatException($"Некорректная запись правила: {line}");

            // Все посылки и заключение должны существовать в базе фактов.
            // Разделяем список ID посылок и убираем пробелы.
            var premises = fields[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            // Пустая посылка или неизвестная ссылка делает правило недопустимым.
            if (premises.Length == 0 || !facts.ContainsKey(fields[2]) || premises.Any(id => !facts.ContainsKey(id)))
                throw new FormatException($"Правило {fields[0]} ссылается на неизвестный факт.");
            // Каждый ID правила должен быть уникальным.
            if (!ids.Add(fields[0])) throw new FormatException($"Повтор правила {fields[0]}.");
            // Сохраняем проверенное правило.
            rules.Add(new Rule(fields[0], premises, fields[2], confidence, fields[4]));
        }
        // Проверяем минимальное число правил по условию задания.
        if (rules.Count < 120) throw new InvalidDataException("В базе должно быть не менее 120 правил.");
        // Возвращаем правила механизму вывода.
        return rules;
    }
}
