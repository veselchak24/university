using System.Text;

namespace ProductionModel;

internal static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        try
        {
            var dataPath = Path.Combine(AppContext.BaseDirectory, "data");
            var facts = KnowledgeBase.LoadFacts(Path.Combine(dataPath, "facts.tsv"));
            var rules = KnowledgeBase.LoadRules(Path.Combine(dataPath, "rules.tsv"), facts);
            var engine = new InferenceEngine(rules);
            Console.WriteLine($"Диагностика ПК. База: {facts.Count} фактов, {rules.Count} правил.");

            var mode = args.Length > 0 ? args[0].ToLowerInvariant() : ConsoleInterface.ReadMode();
            if (mode == "list")
            {
                ConsoleInterface.PrintFacts(facts);
                return 0;
            }
            if (mode is not ("forward" or "backward" or "confidence"))
                throw new ArgumentException("Выберите forward, backward, confidence или list.");

            var useConfidence = mode == "confidence";
            var evidence = ConsoleInterface.ReadEvidence(facts, useConfidence);
            if (mode == "backward")
            {
                var target = args.Length > 1 ? args[1] : ConsoleInterface.ReadTarget();
                if (!facts.ContainsKey(target)) throw new ArgumentException($"Неизвестная цель {target}.");
                Console.WriteLine($"\nЦель: {target} — {facts[target].Text}");
                if (evidence.ContainsKey(target))
                {
                    Console.WriteLine("Цель задана среди наблюдений.");
                    return 0;
                }
                var result = engine.InferBackward(evidence, target);
                if (result.Steps.Count == 0) Console.WriteLine("Цель не выводится из выбранных наблюдений.");
                else
                {
                    ConsoleInterface.PrintSteps(result.Steps, facts, false);
                    Console.WriteLine("Цель доказана.");
                }
            }
            else
            {
                var result = engine.Infer(evidence, useConfidence);
                Console.WriteLine("\nПрямой вывод:");
                ConsoleInterface.PrintSteps(result.Steps, facts, useConfidence);
                ConsoleInterface.PrintResults(result, facts, useConfidence);
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Ошибка: {ex.Message}");
            return 1;
        }
    }
}
