using System;
using System.Threading.Tasks;

namespace NeuralNetwork1
{
    /// <summary>Полносвязная сеть с сигмоидой и обучением по мини-пакетам.</summary>
    public sealed class Perceptron
    {
        private readonly int[] sizes;             // Число нейронов, включая вход.
        private readonly double[][] weights;      // Для каждого нейрона последний вес задаёт смещение.
        private readonly Random random;           // Один генератор для весов и перемешивания.
        private readonly double[][] firstMoment; // Скользящее среднее градиента Adam.
        private readonly double[][] secondMoment; // Скользящее среднее квадрата градиента.
        private long updates;                    // Число обновлений для поправки смещения.
        private const double Rate = 0.003;      // Шаг оптимизатора Adam.
        private const int BatchSize = 16;         // Число примеров до обновления весов.

        /// <summary>Создаёт сеть с воспроизводимыми начальными весами.</summary>
        public Perceptron(int[] structure, int seed = 42)
        {
            if (structure == null || structure.Length < 2) // Проверяем наличие входа и выхода.
                throw new ArgumentException("Нужны входной и выходной слои.");
            sizes = (int[])structure.Clone(); // Защищаем структуру от внешних изменений.
            foreach (int size in sizes) // Нулевой слой не может вычислять активации.
                if (size <= 0) throw new ArgumentException("Размер слоя должен быть положительным.");
            random = new Random(seed); // Закрепляем случайную последовательность.
            weights = new double[sizes.Length - 1][]; // Входной слой не имеет весов.
            for (int l = 0; l < weights.Length; l++) // Создаём связи соседних слоёв.
            {
                int input = sizes[l], output = sizes[l + 1]; // Число входов и нейронов слоя.
                weights[l] = new double[checked(output * (input + 1))]; // Добавляем вес смещения.
                double limit = Math.Sqrt(6.0 / (input + output)); // Инициализация Xavier.
                for (int n = 0; n < output; n++) // Перебираем нейроны слоя.
                    for (int i = 0; i < input; i++) // Инициализируем входные связи.
                        weights[l][n * (input + 1) + i] = (2 * random.NextDouble() - 1) * limit;
            }
            firstMoment = NewGradient(); // Начальные моменты равны нулю.
            secondMoment = NewGradient();
        }

        /// <summary>Вычисляет выход сети без изменения весов.</summary>
        public double[] Compute(double[] input)
        {
            return Forward(input)[sizes.Length - 1]; // Возвращаем активации последнего слоя.
        }

        // Считает активации всех слоёв для прямого прохода и обучения.
        private double[][] Forward(double[] input)
        {
            if (input == null || input.Length != sizes[0]) // Проверяем размер входного вектора.
                throw new ArgumentException("Неверная длина входного вектора.");
            double[][] activations = new double[sizes.Length][]; // Храним выходы для обратного прохода.
            activations[0] = input; // Входной слой передаёт показания сенсоров.
            for (int l = 0; l < weights.Length; l++) // Двигаемся от входа к выходу.
            {
                int inputSize = sizes[l]; // Число входов нейрона.
                activations[l + 1] = new double[sizes[l + 1]]; // Память следующего слоя.
                for (int n = 0; n < sizes[l + 1]; n++) // Вычисляем каждый нейрон.
                {
                    int offset = n * (inputSize + 1); // Начало блока весов нейрона.
                    double sum = weights[l][offset + inputSize]; // Начинаем со смещения.
                    for (int i = 0; i < inputSize; i++) // Складываем взвешенные активации.
                        sum += weights[l][offset + i] * activations[l][i];
                    activations[l + 1][n] = 1.0 / (1.0 + Math.Exp(-sum)); // Сигмоида.
                }
            }
            return activations;
        }

        // Создаёт независимый накопитель градиентов для одного рабочего потока.
        private double[][] NewGradient()
        {
            double[][] gradient = new double[weights.Length][];
            for (int l = 0; l < weights.Length; l++)
                gradient[l] = new double[weights[l].Length]; // Размер совпадает с весами слоя.
            return gradient;
        }

        // Добавляет производные бинарной перекрёстной энтропии для one-hot метки.
        private double Accumulate(double[] input, int label, double[][] gradient)
        {
            if (label < 0 || label >= sizes[sizes.Length - 1]) // Проверяем индекс класса.
                throw new ArgumentOutOfRangeException(nameof(label));
            double[][] a = Forward(input); // Сохраняем активации для обратного прохода.
            double[] delta = new double[sizes[sizes.Length - 1]]; // Ошибки выходных нейронов.
            double error = 0; // Суммируем квадраты для отчёта.
            for (int n = 0; n < delta.Length; n++) // Сравниваем выходы с меткой.
            {
                double output = a[a.Length - 1][n]; // Фактическая активация.
                double difference = output - (n == label ? 1.0 : 0.0); // Отклонение от метки.
                error += difference * difference; // Для отчёта используем сумму квадратов.
                delta[n] = difference; // Для сигмоиды с перекрёстной энтропией производная равна a - y.
            }
            for (int l = weights.Length - 1; l >= 0; l--) // Передаём производные к входу.
            {
                int inputSize = sizes[l]; // Размер предыдущего слоя.
                double[] previous = new double[inputSize]; // Накопитель ошибки предыдущего слоя.
                for (int n = 0; n < delta.Length; n++) // Обрабатываем ошибки текущих нейронов.
                {
                    int offset = n * (inputSize + 1); // Начало весов текущего нейрона.
                    for (int i = 0; i < inputSize; i++) // Считаем производные связей.
                    {
                        gradient[l][offset + i] += delta[n] * a[l][i];
                        previous[i] += weights[l][offset + i] * delta[n]; // Передаём ошибку назад.
                    }
                    gradient[l][offset + inputSize] += delta[n]; // Производная по смещению.
                }
                for (int i = 0; i < inputSize; i++) // Учитываем активацию предыдущего слоя.
                    previous[i] *= a[l][i] * (1 - a[l][i]); // Производная предыдущего слоя.
                delta = previous; // Переходим к следующему шагу обратного прохода.
            }
            return error;
        }

        /// <summary>Обучает сеть на одной эпохе и возвращает среднюю сумму квадратов ошибок.</summary>
        public double TrainEpoch(double[][] inputs, int[] labels, bool parallel)
        {
            if (inputs == null || labels == null || inputs.Length == 0 || inputs.Length != labels.Length)
                throw new ArgumentException("Нужны непустые входы и метки одинаковой длины.");
            int[] order = new int[inputs.Length];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1); // Перемешивание Фишера — Йетса.
                int temp = order[i]; order[i] = order[j]; order[j] = temp;
            }
            int workers = parallel ? Math.Min(4, Math.Min(Environment.ProcessorCount, BatchSize)) : 1;
            double[][][] gradients = new double[workers][][];
            for (int w = 0; w < workers; w++) gradients[w] = NewGradient();
            double[] errors = new double[workers];
            double total = 0;
            for (int start = 0; start < order.Length; start += BatchSize)
            {
                int count = Math.Min(BatchSize, order.Length - start);
                Action<int> calculate = w =>
                {
                    for (int l = 0; l < weights.Length; l++) Array.Clear(gradients[w][l], 0, gradients[w][l].Length);
                    errors[w] = 0;
                    for (int k = w; k < count; k += workers)
                    {
                        int index = order[start + k];
                        errors[w] += Accumulate(inputs[index], labels[index], gradients[w]);
                    }
                };
                if (workers > 1) Parallel.For(0, workers, calculate); // Веса здесь только читаются.
                else calculate(0);
                for (int w = 0; w < workers; w++) total += errors[w];
                updates++;
                double correction1 = 1 - Math.Pow(0.9, updates);
                double correction2 = 1 - Math.Pow(0.999, updates);
                for (int l = 0; l < weights.Length; l++)
                    for (int i = 0; i < weights[l].Length; i++)
                    {
                        double sum = 0;
                        for (int w = 0; w < workers; w++) sum += gradients[w][l][i];
                        double g = sum / count; // Средний градиент мини-пакета.
                        firstMoment[l][i] = 0.9 * firstMoment[l][i] + 0.1 * g;
                        secondMoment[l][i] = 0.999 * secondMoment[l][i] + 0.001 * g * g;
                        weights[l][i] -= Rate * (firstMoment[l][i] / correction1) /
                            (Math.Sqrt(secondMoment[l][i] / correction2) + 1e-8); // Шаг Adam.
                    }
            }
            return total / inputs.Length;
        }
    }
}
