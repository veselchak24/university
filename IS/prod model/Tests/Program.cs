using ProductionModel; // Подключаем типы механизма вывода.

// Проверяем повторное усиление, независимость от порядка и защиту от циклов.
Rule Make(string id, string from, string to, double weight) =>
    new(id, new[] { from }, to, weight, "Тест");

Rule[] rules =
{
    Make("r1", "A", "B", 0.5), // Первый вклад в B.
    Make("r2", "B", "D", 1),   // Передаём B в D.
    Make("r3", "A", "C", 1),   // Получаем C.
    Make("r4", "C", "B", 1),   // Усиливаем B.
    Make("r5", "D", "A", 1)    // Проверяем циклическую связь.
};
var evidence = new Dictionary<string, double> { ["A"] = 0.8 }; // Исходная уверенность.
foreach (Rule[] order in new[] { rules, rules.Reverse().ToArray() })
{
    var engine = new InferenceEngine(order); // Создаём механизм с выбранным порядком.
    var result = engine.Infer(evidence, true); // Проверяем распространение уверенности.
    double expected = 0.4 + 0.8 * (1 - 0.4); // Объединяем два вклада в B.
    if (Math.Abs(result.Confidence["B"] - expected) > 1e-10 ||
        Math.Abs(result.Confidence["D"] - expected) > 1e-10 ||
        Math.Abs(result.Confidence["A"] - 0.8) > 1e-10)
        throw new Exception("Ошибка распространения уверенности.");
    var proof = engine.InferBackward(evidence, "D"); // Проверяем обычное доказательство цели.
    if (!proof.Confidence.ContainsKey("D") || proof.Steps.Count == 0)
        throw new Exception("Ошибка обратного вывода.");
}
Console.WriteLine("Проверки коэффициентов, циклов и обратного вывода пройдены.");
