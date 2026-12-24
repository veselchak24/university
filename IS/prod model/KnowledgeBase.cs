using System.Globalization;

namespace ProductionModel;

internal static class KnowledgeBase
{
    private static IEnumerable<string> ReadRecords(string path) =>
        File.ReadLines(path).Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith('#'));

    public static bool TryReadConfidence(string text, out double confidence) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out confidence)
        && double.IsFinite(confidence) && confidence is >= 0 and <= 1;

    public static Dictionary<string, Fact> LoadFacts(string path)
    {
        var facts = new Dictionary<string, Fact>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in ReadRecords(path))
        {
            var fields = line.Split('\t');
            if (fields.Length != 4 || string.IsNullOrWhiteSpace(fields[0])
                || !bool.TryParse(fields[2], out var observation)
                || !TryReadConfidence(fields[3], out var confidence))
                throw new FormatException($"Некорректная запись факта: {line}");

            if (!facts.TryAdd(fields[0], new Fact(fields[0], fields[1], observation, confidence)))
                throw new FormatException($"Повтор факта {fields[0]}.");
        }
        if (facts.Count < 50) throw new InvalidDataException("В базе должно быть не менее 50 фактов.");
        return facts;
    }

    public static List<Rule> LoadRules(string path, IReadOnlyDictionary<string, Fact> facts)
    {
        var rules = new List<Rule>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in ReadRecords(path))
        {
            var fields = line.Split('\t');
            if (fields.Length != 5 || string.IsNullOrWhiteSpace(fields[0])
                || !TryReadConfidence(fields[3], out var confidence))
                throw new FormatException($"Некорректная запись правила: {line}");

            var premises = fields[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (premises.Length == 0 || !facts.ContainsKey(fields[2]) || premises.Any(id => !facts.ContainsKey(id)))
                throw new FormatException($"Правило {fields[0]} ссылается на неизвестный факт.");
            if (!ids.Add(fields[0])) throw new FormatException($"Повтор правила {fields[0]}.");
            rules.Add(new Rule(fields[0], premises, fields[2], confidence, fields[4]));
        }
        if (rules.Count < 120) throw new InvalidDataException("В базе должно быть не менее 120 правил.");
        return rules;
    }
}
