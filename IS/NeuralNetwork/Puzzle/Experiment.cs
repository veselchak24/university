using System.Diagnostics;
using System.Globalization;
using NeuralNetwork1;

namespace PuzzleExperiment;

internal sealed class Experiment(OracleClient oracle)
{
    private sealed record Example(string State, int Distance, int Direction);
    private readonly Random random = new(12345);
    private readonly HashSet<string> used = new() { Board.Goal };

    private List<Example> Generate(int count)
    {
        List<Example> samples = new();
        while (samples.Count < count)
        {
            string state = Board.Scramble(random, random.Next(4, 25));
            if (!used.Add(state)) continue;
            var answer = oracle.Solve(state);
            samples.Add(new Example(state, answer.Distance, answer.Direction));
        }
        return samples;
    }

    public void Run(bool full)
    {
        int[] sizes = full ? new[] { 200, 1000 } : new[] { 80, 200 };
        int testCount = full ? 100 : 40, epochs = full ? 40 : 12;
        Console.WriteLine("Генерация неповторяющихся позиций и разметка A*...");
        List<Example> train = Generate(sizes.Max());
        List<Example> test = Generate(testCount);
        Stopwatch timer = Stopwatch.StartNew();
        foreach (Example sample in test) oracle.Solve(sample.State);
        timer.Stop();
        double astarMs = timer.Elapsed.TotalMilliseconds / testCount;
        Console.WriteLine(FormattableString.Invariant($"A*: {astarMs:F3} мс/позицию с обменом между процессами"));
        int greedyOptimal = 0, greedySolved = 0;
        foreach (Example sample in test)
        {
            int move = Greedy(sample.State);
            if (oracle.Solve(Board.Move(sample.State, move)).Distance == sample.Distance - 1) greedyOptimal++;
            string state = sample.State;
            HashSet<string> seen = new();
            for (int step = 0; step < 80 && state != Board.Goal && seen.Add(state); step++)
                state = Board.Move(state, Greedy(state));
            if (state == Board.Goal) greedySolved++;
        }
        Console.WriteLine(FormattableString.Invariant(
            $"Жадный выбор по Манхэттену: оптимальный ход {(double)greedyOptimal / testCount:P1}, решено {(double)greedySolved / testCount:P1}"));
        Console.WriteLine("n;слои;признаки;эпохи;точность_оптимального_хода;успех_до_80;мс_обучения;мкс_прогноза");
        foreach (int size in sizes)
            foreach (bool local in new[] { false, true })
                foreach (int[] hidden in new[] { new[] { 64, 32 }, new[] { 128, 64 } })
                {
                    Example[] subset = train.Take(size).ToArray();
                    double[][] inputs = subset.Select(s => Board.Encode(s.State, local)).ToArray();
                    int[] labels = subset.Select(s => s.Direction).ToArray();
                    int[] structure = new[] { inputs[0].Length }.Concat(hidden).Append(4).ToArray();
                    Perceptron network = new(structure);
                    timer.Restart();
                    for (int epoch = 0; epoch < epochs; epoch++) network.TrainEpoch(inputs, labels, false);
                    timer.Stop();
                    double trainingMs = timer.Elapsed.TotalMilliseconds;
                    int optimal = 0;
                    double predictionTicks = 0;
                    foreach (Example sample in test)
                    {
                        long start = Stopwatch.GetTimestamp();
                        int move = Predict(network, sample.State, local);
                        predictionTicks += Stopwatch.GetTimestamp() - start;
                        if (oracle.Solve(Board.Move(sample.State, move)).Distance == sample.Distance - 1) optimal++;
                    }
                    int solved = 0;
                    foreach (Example sample in test)
                    {
                        string state = sample.State;
                        HashSet<string> seen = new();
                        for (int step = 0; step < 80 && state != Board.Goal && seen.Add(state); step++)
                            state = Board.Move(state, Predict(network, state, local));
                        if (state == Board.Goal) solved++;
                    }
                    double microseconds = predictionTicks * 1_000_000 / Stopwatch.Frequency / testCount;
                    Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                        "{0};{1};{2};{3};{4:F3};{5:F3};{6:F1};{7:F1}",
                        size, string.Join("-", hidden), local ? "плитки+локальные" : "плитки", epochs,
                        (double)optimal / testCount, (double)solved / testCount, trainingMs, microseconds));
                }
    }

    private static int Predict(Perceptron network, string state, bool local)
    {
        double[] output = network.Compute(Board.Encode(state, local));
        return Board.Moves(state).OrderByDescending(move => output[move]).First();
    }

    private static int Greedy(string state)
    {
        double[] features = Board.Encode(state, true);
        return Board.Moves(state).OrderByDescending(move => features[256 + move]).First();
    }

    public void Recommend(string state)
    {
        if (!Board.IsValid(state)) throw new ArgumentException("Нужны 16 разных символов 0–F.");
        var answer = oracle.Solve(state);
        if (answer.Distance == 0) { Console.WriteLine("Позиция уже собрана."); return; }
        Console.WriteLine("Обучение сети на 1000 позициях...");
        List<Example> train = Generate(1000);
        double[][] inputs = train.Select(s => Board.Encode(s.State, true)).ToArray();
        int[] labels = train.Select(s => s.Direction).ToArray();
        Perceptron network = new(new[] { 260, 128, 64, 4 });
        for (int epoch = 0; epoch < 40; epoch++) network.TrainEpoch(inputs, labels, false);
        int move = Predict(network, state, true);
        int remaining = oracle.Solve(Board.Move(state, move)).Distance;
        Console.WriteLine($"Ход сети: {Board.DirectionName(move)}. Ход A*: {Board.DirectionName(answer.Direction)}.");
        Console.WriteLine($"Оптимальная длина {answer.Distance}, после хода сети {remaining}.");
    }
}
