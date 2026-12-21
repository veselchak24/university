using System;
using System.Linq;
using Accord.Neuro;
using Accord.Neuro.Learning;

namespace NeuralNetwork1
{
    /// <summary>Сравнивает собственную сеть и сеть Accord.NET на одинаковых признаках.</summary>
    public sealed class DigitClassifier
    {
        private Perceptron student; // Собственная реализация обратного распространения.
        private ActivationNetwork accord; // Библиотечная сеть для сравнения.
        public bool Ready => student != null && accord != null; // Проверяем наличие обеих сетей.

        /// <summary>Обучает обе сети на одной выборке.</summary>
        public void Train(double[][] inputs, int[] labels, int epochs, Action<int> progress)
        {
            int[] structure = { DigitFeatures.Count, 64, 32, 10 }; // Задаём одинаковую архитектуру сетей.
            student = new Perceptron(structure); // Создаём собственную сеть.
            accord = new ActivationNetwork(new SigmoidFunction(1), structure[0], structure.Skip(1).ToArray()); // Создаём сеть Accord.
            new NguyenWidrow(accord).Randomize(); // Инициализируем веса библиотеки.
            var teacher = new ResilientBackpropagationLearning(accord); // Выбираем алгоритм обучения Accord.
            double[][] targets = labels.Select(label =>
            {
                double[] target = new double[10]; // Выделяем вектор целевых значений.
                target[label] = 1; // Кодируем класс единицей.
                return target;
            }).ToArray();
            for (int epoch = 0; epoch < epochs; epoch++) // Повторяем обучение на всей выборке.
            {
                student.TrainEpoch(inputs, labels, false); // Обновляем веса собственной сети.
                teacher.RunEpoch(inputs, targets); // Обновляем веса сети Accord.
                progress(epoch + 1); // Форма обновляет индикатор обучения.
            }
        }

        /// <summary>Возвращает предсказания обеих сетей и их выходные оценки.</summary>
        public double[][] Predict(double[] features)
        {
            if (!Ready) throw new InvalidOperationException("Сначала обучите сети."); // Проверяем готовность.
            return new[] { student.Compute(features), accord.Compute(features) }; // Сохраняем порядок результатов.
        }

        /// <summary>Выбирает индекс наибольшей выходной оценки.</summary>
        public static int ClassOf(double[] output)
        {
            return Array.IndexOf(output, output.Max()); // Индекс максимального выхода задаёт класс.
        }
    }
}
