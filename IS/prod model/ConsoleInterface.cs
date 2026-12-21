using System.Globalization; // Форматируем коэффициенты с точкой.

namespace ProductionModel;

internal static class ConsoleInterface
{
    public static string ReadMode()
    {
        // Предлагаем доступные режимы при запуске без аргументов.
        Console.Write("Режим (forward, backward, confidence, list): ");
        // Убираем пробелы и приводим команду к нижнему регистру.
        return Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
    }

    public static Dictionary<string, double> ReadEvidence(IReadOnlyDictionary<string, Fact> facts, bool useConfidence)
    {
        // Формат подсказки зависит от выбранного режима.
        Console.WriteLine(useConfidence
            ? "Введите наблюдения с коэффициентами, например O01=0.8,O02=1.0. Без коэффициента берётся значение из базы."
            : "Введите ID наблюдений через запятую, например O01,O02,O05.");
        // Читаем одну строку наблюдений.
        Console.Write("Наблюдения: ");
        var line = Console.ReadLine() ?? "";
        // Храним значения по ID без учёта регистра.
        var evidence = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        // Разделяем введённые наблюдения по запятым.
        foreach (var token in line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            // После знака равенства может быть коэффициент.
            var parts = token.Split('=', 2, StringSplitOptions.TrimEntries);
            var id = parts[0];
            // Выводимые факты нельзя вводить как исходные наблюдения.
            if (!facts.TryGetValue(id, out var fact) || !fact.IsObservation)
                throw new ArgumentException($"{id} не является известным исходным наблюдением.");
            // Коэффициенты принимаются только в специальном режиме.
            if (!useConfidence && parts.Length > 1)
                throw new ArgumentException("Коэффициенты вводятся в режиме confidence.");
            // Без явного значения берём коэффициент из базы или единицу.
            var value = useConfidence ? fact.Confidence : 1;
            // Проверяем введённый коэффициент и его диапазон.
            if (parts.Length == 2 && !KnowledgeBase.TryReadConfidence(parts[1], out value))
                throw new ArgumentException($"Коэффициент {id} должен быть числом от 0 до 1.");
            // Повторный ID мог бы незаметно изменить значение.
            if (!evidence.TryAdd(fact.Id, value)) throw new ArgumentException($"Повтор наблюдения {id}.");
        }
        // Передаём проверенные наблюдения механизму вывода.
        return evidence;
    }

    public static string ReadTarget()
    {
        // Запрашиваем ID цели для обратного вывода.
        Console.Write("ID целевого факта: ");
        // Убираем пробелы из введённого ID.
        return Console.ReadLine()?.Trim() ?? "";
    }

    public static void PrintFacts(IReadOnlyDictionary<string, Fact> facts)
    {
        // Отмечаем факты, доступные для ввода как наблюдения.
        foreach (var fact in facts.Values)
            Console.WriteLine($"{fact.Id}\t{fact.Text}" + (fact.IsObservation ? " [наблюдение]" : ""));
    }

    public static void PrintSteps(IEnumerable<InferenceStep> steps, IReadOnlyDictionary<string, Fact> facts, bool useConfidence)
    {
        // Сохраняем порядок применения правил при печати.
        foreach (var step in steps)
        {
            // Получаем правило, породившее шаг.
            var rule = step.Rule;
            // Показываем посылки и значения, использованные именно при срабатывании.
            var premises = rule.Premises.Select((id, i) =>
                $"{id} ({facts[id].Text}" + (useConfidence ? $", CF={Format(step.PremiseConfidences[i])}" : "") + ")");
            // Печатаем посылки и заключение с описаниями фактов.
            Console.WriteLine($"[{rule.Id}] ЕСЛИ {string.Join(" И ", premises)}, ТО {rule.Conclusion} ({facts[rule.Conclusion].Text}).");
            // В режиме уверенности показываем вес, вклад и накопленный результат.
            if (useConfidence)
                Console.WriteLine($"  CF правила={Format(rule.Confidence)}, вклад={Format(step.Support)}, итог CF={Format(step.CombinedConfidence)}.");
            // Добавляем предметное объяснение из базы.
            Console.WriteLine($"  {rule.Explanation}");
        }
    }

    public static void PrintResults(InferenceResult result, IReadOnlyDictionary<string, Fact> facts, bool useConfidence)
    {
        // Показываем все известные факты в порядке ID.
        Console.WriteLine("\nРабочая память:");
        // Коэффициенты выводим только в режиме confidence.
        foreach (var (id, value) in result.Confidence.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            Console.WriteLine($"{id}: {facts[id].Text}" + (useConfidence ? $" — CF={Format(value)}" : ""));
    }

    // Три знака после точки упрощают сравнение коэффициентов.
    private static string Format(double value) => value.ToString("F3", CultureInfo.InvariantCulture);
}
