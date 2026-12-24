using ProductionModel;

Rule Make(string id, string from, string to, double weight) =>
    new(id, new[] { from }, to, weight, "Тест");

Rule[] rules =
{
    Make("r1", "A", "B", 0.5),
    Make("r2", "B", "D", 1),
    Make("r3", "A", "C", 1),
    Make("r4", "C", "B", 1),
    Make("r5", "D", "A", 1)
};
var evidence = new Dictionary<string, double> { ["A"] = 0.8 };
foreach (Rule[] order in new[] { rules, rules.Reverse().ToArray() })
{
    var engine = new InferenceEngine(order);
    var result = engine.Infer(evidence, true);
    double expected = 0.4 + 0.8 * (1 - 0.4);
    if (Math.Abs(result.Confidence["B"] - expected) > 1e-10 ||
        Math.Abs(result.Confidence["D"] - expected) > 1e-10 ||
        Math.Abs(result.Confidence["A"] - 0.8) > 1e-10)
        throw new Exception("Ошибка распространения уверенности.");
    var proof = engine.InferBackward(evidence, "D");
    if (!proof.Confidence.ContainsKey("D") || proof.Steps.Count == 0)
        throw new Exception("Ошибка обратного вывода.");
}
Console.WriteLine("Проверки коэффициентов, циклов и обратного вывода пройдены.");
