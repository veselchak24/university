using System.Text; // Кодировка консольного ввода и вывода.

namespace ProductionModel;

internal static class Program
{
    private static int Main(string[] args)
    {
        // Используем UTF-8 для русских сообщений и ввода.
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        try
        {
            // База находится рядом с собранной программой независимо от рабочей папки.
            var dataPath = Path.Combine(AppContext.BaseDirectory, "data");
            // Сначала читаем факты, чтобы проверить ссылки из правил.
            var facts = KnowledgeBase.LoadFacts(Path.Combine(dataPath, "facts.tsv"));
            // Загружаем правила с проверкой ссылок на факты.
            var rules = KnowledgeBase.LoadRules(Path.Combine(dataPath, "rules.tsv"), facts);
            // Передаём правила механизму вывода.
            var engine = new InferenceEngine(rules);
            // Показываем размер загруженной базы.
            Console.WriteLine($"Диагностика ПК. База: {facts.Count} фактов, {rules.Count} правил.");

            // Режим можно передать аргументом или выбрать в консоли.
            var mode = args.Length > 0 ? args[0].ToLowerInvariant() : ConsoleInterface.ReadMode();
            if (mode == "list")
            {
                // Список нужен для выбора ID наблюдений и целей.
                ConsoleInterface.PrintFacts(facts);
                // Для просмотра списка вывод выполнять не требуется.
                return 0;
            }
            // Неизвестный режим не может запустить вывод.
            if (mode is not ("forward" or "backward" or "confidence"))
                throw new ArgumentException("Выберите forward, backward, confidence или list.");

            // Только режим confidence учитывает веса правил.
            var useConfidence = mode == "confidence";
            // Читаем исходные наблюдения перед запуском вывода.
            var evidence = ConsoleInterface.ReadEvidence(facts, useConfidence);
            // Для обратного вывода требуется целевой факт.
            if (mode == "backward")
            {
                // Берём цель из аргумента или запрашиваем её у пользователя.
                var target = args.Length > 1 ? args[1] : ConsoleInterface.ReadTarget();
                // Неизвестный ID нельзя проверить.
                if (!facts.ContainsKey(target)) throw new ArgumentException($"Неизвестная цель {target}.");
                // Показываем описание выбранной цели.
                Console.WriteLine($"\nЦель: {target} — {facts[target].Text}");
                // Исходное наблюдение уже известно без применения правил.
                if (evidence.ContainsKey(target))
                {
                    Console.WriteLine("Цель задана среди наблюдений.");
                    return 0;
                }
                // Ищем доказательство только для выбранной цели.
                var result = engine.InferBackward(evidence, target);
                // Пустой список шагов означает отсутствие доказательства.
                if (result.Steps.Count == 0) Console.WriteLine("Цель не выводится из выбранных наблюдений.");
                else
                {
                    // Показываем участвующие правила в порядке применения.
                    ConsoleInterface.PrintSteps(result.Steps, facts, false);
                    Console.WriteLine("Цель доказана.");
                }
            }
            else
            {
                // Прямой вывод пополняет рабочую память до насыщения.
                var result = engine.Infer(evidence, useConfidence);
                Console.WriteLine("\nПрямой вывод:");
                // Печатаем объяснения и итоговые факты.
                ConsoleInterface.PrintSteps(result.Steps, facts, useConfidence);
                ConsoleInterface.PrintResults(result, facts, useConfidence);
            }
            // Нулевой код сообщает об успешном завершении.
            return 0;
        }
        catch (Exception ex)
        {
            // Выводим причину ошибки базы или ввода в поток ошибок.
            Console.Error.WriteLine($"Ошибка: {ex.Message}");
            // Ненулевой код сообщает об ошибке запуска.
            return 1;
        }
    }
}
