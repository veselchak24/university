using NeuralNetwork1;
using PuzzleExperiment;

if (args.Contains("--self-test"))
{
    // Проверяем обучение простой классификации и совпадение параллельного шага.
    double[][] x = { new[] { 0.0, 0.0 }, new[] { 0.0, 1.0 }, new[] { 1.0, 0.0 }, new[] { 1.0, 1.0 } };
    int[] y = { 0, 1, 1, 0 };
    Perceptron serial = new(new[] { 2, 8, 2 }), parallel = new(new[] { 2, 8, 2 });
    for (int i = 0; i < 2500; i++) { serial.TrainEpoch(x, y, false); parallel.TrainEpoch(x, y, true); }
    for (int i = 0; i < x.Length; i++)
    {
        double[] a = serial.Compute(x[i]), b = parallel.Compute(x[i]);
        if (Math.Abs(a[0] - b[0]) > 1e-8 || Array.IndexOf(a, a.Max()) != y[i])
            throw new Exception("Проверка сети не пройдена.");
    }
    Console.WriteLine("Проверка обучения и параллельного расчёта пройдена.");
    return;
}

if (args.Length == 0)
{
    Console.WriteLine("Передайте путь к puzzle_oracle и при необходимости --full или --position 123456789ABCDE0F.");
    return;
}

using OracleClient oracle = new(args[0]); // Эталон работает до завершения эксперимента.
if (oracle.Solve(Board.Goal).Distance != 0) throw new Exception("Ошибка проверки цели.");
Experiment experiment = new(oracle); // Создаём эксперимент с общим процессом A*.
int positionIndex = Array.IndexOf(args, "--position"); // Ищем режим рекомендации.
if (positionIndex >= 0)
{
    if (positionIndex + 1 >= args.Length) throw new ArgumentException("После --position нужна позиция.");
    experiment.Recommend(args[positionIndex + 1].ToUpperInvariant()); // Проверяем указанную позицию.
}
else experiment.Run(args.Contains("--full")); // Запускаем сравнение конфигураций.
