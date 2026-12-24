using System.Globalization;

namespace ProductionModel;

internal static class ConsoleInterface
{
    public static string ReadMode()
    {
        Console.Write("Режим (forward, backward, confidence, list): ");
        return Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
    }

    public static Dictionary<string, double> ReadEvidence(IReadOnlyDictionary<string, Fact> facts, bool useConfidence)
    {
        Console.WriteLine(useConfidence
            ? "Введите наблюдения с коэффициентами, например O01=0.8,O02=1.0. Без коэффициента берётся значение из базы."
            : "Введите ID наблюдений через запятую, например O01,O02,O05.");
        Console.Write("Наблюдения: ");
        var line = Console.ReadLine() ?? "";
        var evidence = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var token in line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var parts = token.Split('=', 2, StringSplitOptions.TrimEntries);
            var id = parts[0];
            if (!facts.TryGetValue(id, out var fact) || !fact.IsObservation)
                throw new ArgumentException($"{id} не является известным исходным наблюдением.");
            if (!useConfidence && parts.Length > 1)
                throw new ArgumentException("Коэффициенты вводятся в режиме confidence.");
            var value = useConfidence ? fact.Confidence : 1;
            if (parts.Length == 2 && !KnowledgeBase.TryReadConfidence(parts[1], out value))
                throw new ArgumentException($"Коэффициент {id} должен быть числом от 0 до 1.");
            if (!evidence.TryAdd(fact.Id, value)) throw new ArgumentException($"Повтор наблюдения {id}.");
        }
        return evidence;
    }

    public static string ReadTarget()
    {
        Console.Write("ID целевого факта: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    public static void PrintFacts(IReadOnlyDictionary<string, Fact> facts)
    {
        foreach (var fact in facts.Values)
            Console.WriteLine($"{fact.Id}\t{fact.Text}" + (fact.IsObservation ? " [наблюдение]" : ""));
    }

    public static void PrintSteps(IEnumerable<InferenceStep> steps, IReadOnlyDictionary<string, Fact> facts, bool useConfidence)
    {
        foreach (var step in steps)
        {
            var rule = step.Rule;
            var premises = rule.Premises.Select((id, i) =>
                $"{id} ({facts[id].Text}" + (useConfidence ? $", CF={Format(step.PremiseConfidences[i])}" : "") + ")");
            Console.WriteLine($"[{rule.Id}] ЕСЛИ {string.Join(" И ", premises)}, ТО {rule.Conclusion} ({facts[rule.Conclusion].Text}).");
            if (useConfidence)
                Console.WriteLine($"  CF правила={Format(rule.Confidence)}, вклад={Format(step.Support)}, итог CF={Format(step.CombinedConfidence)}.");
            Console.WriteLine($"  {rule.Explanation}");
        }
    }

    public static void PrintResults(InferenceResult result, IReadOnlyDictionary<string, Fact> facts, bool useConfidence)
    {
        Console.WriteLine("\nРабочая память:");
        foreach (var (id, value) in result.Confidence.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            Console.WriteLine($"{id}: {facts[id].Text}" + (useConfidence ? $" — CF={Format(value)}" : ""));
    }

    private static string Format(double value) => value.ToString("F3", CultureInfo.InvariantCulture);
}
