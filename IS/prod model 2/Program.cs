using System.Globalization;

namespace ProductionModelWithConfidence;

internal static class Program
{
    private static int Main()
    {
        try
        {
            var dataPath = Path.Combine(AppContext.BaseDirectory, "data");
            var facts = KnowledgeBase.LoadFacts(Path.Combine(dataPath, "facts.tsv"));
            var rules = KnowledgeBase.LoadRules(Path.Combine(dataPath, "rules.tsv"), facts);
            Console.WriteLine($"Прямой вывод с коэффициентами уверенности. База: {facts.Count} фактов, {rules.Count} правил.");
            Console.WriteLine("Предметная область: учебная диагностика неисправностей ПК. Коэффициенты наблюдений задаются от 0 до 1.");
            Console.WriteLine("Введите наблюдения: O01=0.8,O04=1.0 (для уверенности 1 можно указать только O01). Пустая строка — выход.");
            Console.Write("Наблюдения: ");
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) return 0;
            var evidence = ReadEvidence(line, facts);
            var engine = new ForwardEngine(rules);
            var result = engine.Infer(evidence);
            Console.WriteLine("\nОбъяснение прямого вывода:");
            foreach (var item in result.Proof.OrderBy(x => x.Value.Depth).ThenBy(x => x.Value.Rule.Id, StringComparer.Ordinal))
            {
                var r = item.Value.Rule;
                var premises = string.Join(" И ", r.Premises.Select(id => $"{id} ({facts[id].Text}, CF={result.Confidence[id]:F2})"));
                Console.WriteLine($"[{r.Id}] ЕСЛИ {premises}, ТО {r.Conclusion} ({facts[r.Conclusion].Text}); CF правила={r.Confidence:F2}, CF вывода={result.Confidence[r.Conclusion]:F2}. {r.Explanation}");
            }
            Console.WriteLine("\nИтоги:");
            foreach (var id in result.Confidence.Keys.OrderBy(id => result.Proof.TryGetValue(id, out var d) ? d.Depth : 0).ThenBy(id => id, StringComparer.Ordinal))
                Console.WriteLine($"{id}: {facts[id].Text} — CF={result.Confidence[id]:F2}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Ошибка: {ex.Message}");
            return 1;
        }
    }

    private static Dictionary<string, double> ReadEvidence(string line, IReadOnlyDictionary<string, Fact> facts)
    {
        var result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var token in line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var parts = token.Split('=', 2, StringSplitOptions.TrimEntries);
            var id = parts[0].ToUpperInvariant();
            if (!facts.TryGetValue(id, out var fact) || !fact.IsObservation)
                throw new ArgumentException($"{id} — неизвестное исходное наблюдение. Допустимы O01–O10.");
            var cf = fact.Confidence;
            if (parts.Length == 2 && !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out cf))
                throw new ArgumentException($"Некорректный коэффициент у {id}.");
            if (!double.IsFinite(cf) || cf is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(line), "Коэффициент уверенности должен быть от 0 до 1.");
            result[id] = cf;
        }
        return result;
    }
}

internal sealed record Fact(string Id, string Text, bool IsObservation, double Confidence);
internal sealed record Rule(string Id, string[] Premises, string Conclusion, double Confidence, string Explanation);
internal sealed record Derivation(Rule Rule, int Depth);
internal sealed record InferenceResult(Dictionary<string, double> Confidence, Dictionary<string, Derivation> Proof);

internal static class KnowledgeBase
{
    public static Dictionary<string, Fact> LoadFacts(string path)
    {
        var result = new Dictionary<string, Fact>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadLines(path).Where(x => !string.IsNullOrWhiteSpace(x) && !x.StartsWith('#')))
        {
            var p = line.Split('\t');
            if (p.Length != 4 || !bool.TryParse(p[2], out var observation) ||
                !double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var cf) || !double.IsFinite(cf) || cf is < 0 or > 1)
                throw new FormatException($"Некорректная запись факта: {line}");
            if (!result.TryAdd(p[0], new Fact(p[0], p[1], observation, cf))) throw new FormatException($"Повтор факта {p[0]}.");
        }
        if (result.Count < 50) throw new InvalidDataException("Ожидается не менее 50 фактов.");
        return result;
    }

    public static List<Rule> LoadRules(string path, IReadOnlyDictionary<string, Fact> facts)
    {
        var result = new List<Rule>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadLines(path).Where(x => !string.IsNullOrWhiteSpace(x) && !x.StartsWith('#')))
        {
            var p = line.Split('\t');
            if (p.Length != 5 || !double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var cf) || !double.IsFinite(cf) || cf is < 0 or > 1)
                throw new FormatException($"Некорректная запись правила: {line}");
            var premises = p[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (premises.Length == 0 || !facts.ContainsKey(p[2]) || premises.Any(x => !facts.ContainsKey(x)))
                throw new FormatException($"Правило {p[0]} ссылается на неизвестный факт.");
            if (!ids.Add(p[0])) throw new FormatException($"Повтор правила {p[0]}.");
            result.Add(new Rule(p[0], premises, p[2], cf, p[4]));
        }
        if (result.Count < 120) throw new InvalidDataException("Ожидается не менее 120 правил.");
        return result;
    }
}

internal sealed class ForwardEngine(IReadOnlyList<Rule> rules)
{
    public InferenceResult Infer(Dictionary<string, double> evidence)
    {
        var confidence = new Dictionary<string, double>(evidence, StringComparer.OrdinalIgnoreCase);
        var proof = new Dictionary<string, Derivation>(StringComparer.OrdinalIgnoreCase);
        var fired = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var rule in rules)
            {
                if (fired.Contains(rule.Id) || rule.Premises.Any(id => !confidence.ContainsKey(id))) continue;
                fired.Add(rule.Id);
                var premiseCf = rule.Premises.Min(id => confidence[id]);
                var support = premiseCf * rule.Confidence;
                if (support <= 0) continue;
                var old = confidence.GetValueOrDefault(rule.Conclusion);
                var combined = old == 0 ? support : old + support * (1 - old);
                confidence[rule.Conclusion] = Math.Min(1, combined);
                var depth = 1 + rule.Premises.Max(id => proof.TryGetValue(id, out var d) ? d.Depth : 0);
                proof.TryAdd(rule.Conclusion, new Derivation(rule, depth));
                changed = true;
            }
        }
        return new InferenceResult(confidence, proof);
    }
}

