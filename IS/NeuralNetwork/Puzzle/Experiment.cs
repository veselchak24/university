using System.Diagnostics;
using System.Globalization;
using NeuralNetwork1;

namespace PuzzleExperiment;

/// <summary>Сравнение политики сети с оптимальным поиском A*.</summary>
internal sealed class Experiment(OracleClient oracle)
{
    private sealed record Example(string State, int Distance, int Direction);
    private readonly Random random = new(12345); // Повторяемая генерация позиций.
    private readonly HashSet<string> used = new() { Board.Goal }; // Исключаем пересечения выборок.

    // Собирает решаемые позиции случайными проходами и размечает их A*.
    private List<Example> Generate(int count)
    {
        List<Example> samples = new();
        while (samples.Count < count)
        {
            string state = Board.Scramble(random, random.Next(4, 25)); // Выбираем длину случайного прохода.
            if (!used.Add(state)) continue; // Пропускаем уже встреченную позицию.
            var answer = oracle.Solve(state); // Получаем эталонный ход.
            samples.Add(new Example(state, answer.Distance, answer.Direction)); // Сохраняем разметку.
        }
        return samples;
    }

    /// <summary>Обучает сети на разных объёмах данных и печатает результаты.</summary>
    public void Run(bool full)
    {
        int[] sizes = full ? new[] { 200, 1000 } : new[] { 80, 200 }; // Два объёма обучения.
        int testCount = full ? 100 : 40, epochs = full ? 40 : 12; // Параметры выбранного режима.
        Console.WriteLine("Генерация неповторяющихся позиций и разметка A*..."); // Сообщаем о подготовке.
        List<Example> train = Generate(sizes.Max()); // Общая обучающая выборка.
        List<Example> test = Generate(testCount); // Отдельная тестовая выборка.
        Stopwatch timer = Stopwatch.StartNew(); // Замеряем время эталона.
        foreach (Example sample in test) oracle.Solve(sample.State); // Повторяем запросы без обучения.
        timer.Stop(); // Завершаем замер.
        double astarMs = timer.Elapsed.TotalMilliseconds / testCount; // Среднее время запроса.
        Console.WriteLine(FormattableString.Invariant($"A*: {astarMs:F3} мс/позицию с обменом между процессами"));
        int greedyOptimal = 0, greedySolved = 0; // Сравниваем с простым выбором по расстоянию.
        foreach (Example sample in test)
        {
            int move = Greedy(sample.State); // Выбираем наибольшее уменьшение расстояния.
            if (oracle.Solve(Board.Move(sample.State, move)).Distance == sample.Distance - 1) greedyOptimal++;
            string state = sample.State; // Проверяем последовательность жадных ходов.
            HashSet<string> seen = new();
            for (int step = 0; step < 80 && state != Board.Goal && seen.Add(state); step++)
                state = Board.Move(state, Greedy(state)); // При равенстве берём первое направление.
            if (state == Board.Goal) greedySolved++;
        }
        Console.WriteLine(FormattableString.Invariant(
            $"Жадный выбор по Манхэттену: оптимальный ход {(double)greedyOptimal / testCount:P1}, решено {(double)greedySolved / testCount:P1}"));
        Console.WriteLine("n;слои;признаки;эпохи;точность_оптимального_хода;успех_до_80;мс_обучения;мкс_прогноза");
        foreach (int size in sizes) // Сравниваем объёмы выборки.
            foreach (bool local in new[] { false, true }) // Сравниваем представления входа.
                foreach (int[] hidden in new[] { new[] { 64, 32 }, new[] { 128, 64 } }) // Сравниваем скрытые слои.
                {
                    Example[] subset = train.Take(size).ToArray(); // Малые выборки вложены в большие.
                    double[][] inputs = subset.Select(s => Board.Encode(s.State, local)).ToArray(); // Кодируем позиции.
                    int[] labels = subset.Select(s => s.Direction).ToArray(); // Берём ходы A*.
                    int[] structure = new[] { inputs[0].Length }.Concat(hidden).Append(4).ToArray(); // Добавляем вход и выход.
                    Perceptron network = new(structure); // Создаём новую сеть для каждого опыта.
                    timer.Restart(); // Начинаем замер обучения.
                    for (int epoch = 0; epoch < epochs; epoch++) network.TrainEpoch(inputs, labels, false); // Обучаем сеть.
                    timer.Stop(); // Останавливаем замер.
                    double trainingMs = timer.Elapsed.TotalMilliseconds; // Сохраняем время.
                    int optimal = 0; // Счётчик оптимальных ходов.
                    double predictionTicks = 0; // Суммарное время прогнозов.
                    foreach (Example sample in test) // Проверяем каждый первый ход.
                    {
                        long start = Stopwatch.GetTimestamp(); // Начало прогноза.
                        int move = Predict(network, sample.State, local); // Выбираем допустимый ход.
                        predictionTicks += Stopwatch.GetTimestamp() - start; // Не включаем проверку A*.
                        if (oracle.Solve(Board.Move(sample.State, move)).Distance == sample.Distance - 1) optimal++; // Проверяем оптимальность.
                    }
                    int solved = 0; // Счётчик полностью решённых позиций.
                    foreach (Example sample in test) // Запускаем сеть многократно до цели.
                    {
                        string state = sample.State; // Начинаем с тестовой позиции.
                        HashSet<string> seen = new(); // Обнаруживаем циклы.
                        for (int step = 0; step < 80 && state != Board.Goal && seen.Add(state); step++)
                            state = Board.Move(state, Predict(network, state, local)); // Применяем предложенный ход.
                        if (state == Board.Goal) solved++; // Засчитываем достижение цели.
                    }
                    double microseconds = predictionTicks * 1_000_000 / Stopwatch.Frequency / testCount; // Переводим такты в мкс.
                    Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                        "{0};{1};{2};{3};{4:F3};{5:F3};{6:F1};{7:F1}",
                        size, string.Join("-", hidden), local ? "плитки+локальные" : "плитки", epochs,
                        (double)optimal / testCount, (double)solved / testCount, trainingMs, microseconds));
                }
    }

    // Маскирует недопустимые действия перед выбором максимальной оценки.
    private static int Predict(Perceptron network, string state, bool local)
    {
        double[] output = network.Compute(Board.Encode(state, local)); // Получаем оценки сети.
        return Board.Moves(state).OrderByDescending(move => output[move]).First(); // Выбираем лучший допустимый ход.
    }

    // Выбирает допустимый ход по изменению манхэттенского расстояния.
    private static int Greedy(string state)
    {
        double[] features = Board.Encode(state, true); // Последние четыре значения описывают ходы.
        return Board.Moves(state).OrderByDescending(move => features[256 + move]).First(); // Разрешаем равенство порядком ходов.
    }

    /// <summary>Обучает политику и показывает рекомендацию для введённой позиции.</summary>
    public void Recommend(string state)
    {
        if (!Board.IsValid(state)) throw new ArgumentException("Нужны 16 разных символов 0–F.");
        var answer = oracle.Solve(state); // Проверяем решаемость и получаем эталон.
        if (answer.Distance == 0) { Console.WriteLine("Позиция уже собрана."); return; }
        Console.WriteLine("Обучение сети на 1000 позициях...");
        List<Example> train = Generate(1000); // Создаём размеченную выборку.
        double[][] inputs = train.Select(s => Board.Encode(s.State, true)).ToArray(); // Добавляем локальные признаки.
        int[] labels = train.Select(s => s.Direction).ToArray(); // Берём ходы A*.
        Perceptron network = new(new[] { 260, 128, 64, 4 }); // Конфигурация полного эксперимента.
        for (int epoch = 0; epoch < 40; epoch++) network.TrainEpoch(inputs, labels, false); // Обучаем политику.
        int move = Predict(network, state, true); // Выбираем допустимый ход сети.
        int remaining = oracle.Solve(Board.Move(state, move)).Distance; // Проверяем качество предложения.
        Console.WriteLine($"Ход сети: {Board.DirectionName(move)}. Ход A*: {Board.DirectionName(answer.Direction)}.");
        Console.WriteLine($"Оптимальная длина {answer.Distance}, после хода сети {remaining}.");
    }
}
