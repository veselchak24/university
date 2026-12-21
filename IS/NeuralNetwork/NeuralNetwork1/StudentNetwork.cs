using System;
using System.Diagnostics;

namespace NeuralNetwork1
{
    /// <summary>Адаптер собственной сети к интерфейсу демонстрационного стенда.</summary>
    public class StudentNetwork : BaseNetwork
    {
        private readonly Perceptron network; // Веса и алгоритм обучения сети.
        private readonly int classes;        // Число выходов классификатора.

        /// <summary>Создаёт сеть по размерам входного, скрытых и выходного слоёв.</summary>
        public StudentNetwork(int[] structure)
        {
            network = new Perceptron(structure); // Создаём сеть с заданными слоями.
            classes = structure[structure.Length - 1]; // Запоминаем число выходных классов.
        }

        /// <summary>Обучает сеть одному размеченному образу до порога или лимита итераций.</summary>
        public override int Train(Sample sample, double acceptableError, bool parallel)
        {
            ValidateSample(sample);
            if (acceptableError < 0) throw new ArgumentOutOfRangeException(nameof(acceptableError)); // Проверяем порог.
            double[][] inputs = { sample.input }; // Один образ образует пакет из одного элемента.
            int[] labels = { (int)sample.actualClass };
            const int limit = 10000; // Ограничиваем время при недостижимом пороге.
            int iteration = 0;
            while (iteration < limit) // Повторяем обучение до порога или лимита.
            {
                sample.ProcessPrediction(network.Compute(sample.input)); // Проверяем текущую ошибку.
                if (sample.EstimatedError() <= acceptableError) break; // Завершаем при достаточной точности.
                network.TrainEpoch(inputs, labels, parallel); // Обновляем веса по одному примеру.
                iteration++; // Считаем обновления.
            }
            sample.ProcessPrediction(network.Compute(sample.input)); // Обновляем результат для стенда.
            return iteration; // Передаём число обновлений стенду.
        }

        /// <summary>Обучает сеть на выборке и сообщает стенду о ходе обучения.</summary>
        public override double TrainOnDataSet(SamplesSet samplesSet, int epochsCount, double acceptableError, bool parallel)
        {
            if (samplesSet == null || samplesSet.Count == 0) throw new ArgumentException("Выборка пуста."); // Проверяем данные.
            if (epochsCount <= 0 || acceptableError < 0) throw new ArgumentOutOfRangeException(); // Проверяем параметры.
            double[][] inputs = new double[samplesSet.Count][]; // Собираем входные векторы.
            int[] labels = new int[samplesSet.Count]; // Собираем метки.
            for (int i = 0; i < samplesSet.Count; i++) // Обходим выборку.
            {
                ValidateSample(samplesSet[i]); // Проверяем метку примера.
                inputs[i] = samplesSet[i].input; // Сохраняем вход для обучения.
                labels[i] = (int)samplesSet[i].actualClass; // Метка сохраняется после Predict.
            }
            Stopwatch timer = Stopwatch.StartNew(); // Измеряем время обучения.
            double error = double.PositiveInfinity; // Гарантируем запуск первой эпохи.
            for (int epoch = 0; epoch < epochsCount && error > acceptableError; epoch++) // Проверяем лимит и ошибку.
            {
                error = network.TrainEpoch(inputs, labels, parallel); // Выполняем одну эпоху.
                OnTrainProgress((epoch + 1.0) / epochsCount, error, timer.Elapsed); // Обновляем стенд.
            }
            OnTrainProgress(1, error, timer.Elapsed); // Завершаем индикатор и при ранней остановке.
            return error; // Возвращаем ошибку последней эпохи.
        }

        // Проверяет, что образ имеет известную сети метку.
        private void ValidateSample(Sample sample)
        {
            if (sample == null || (int)sample.actualClass >= classes)
                throw new ArgumentException("Для обучения нужна известная метка класса."); // Отклоняем неизвестный класс.
        }

        /// <summary>Выполняет прямой проход для распознавания.</summary>
        protected override double[] Compute(double[] input)
        {
            return network.Compute(input); // Передаём вход собственной сети.
        }
    }
}
