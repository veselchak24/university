using System;
using System.IO;
using System.Threading.Tasks;

namespace NeuralNetwork1
{
    public sealed class Perceptron
    {
        private readonly int[] sizes;
        private readonly double[][] weights;
        private readonly Random random;
        private readonly double[][] firstMoment;
        private readonly double[][] secondMoment;
        private long updates;
        private const double Rate = 0.003;
        private const int BatchSize = 16;

        public Perceptron(int[] structure, int seed = 42)
        {
            if (structure == null || structure.Length < 2)
                throw new ArgumentException("Нужны входной и выходной слои.");
            sizes = (int[])structure.Clone();
            foreach (int size in sizes)
                if (size <= 0) throw new ArgumentException("Размер слоя должен быть положительным.");
            random = new Random(seed);
            weights = new double[sizes.Length - 1][];
            for (int l = 0; l < weights.Length; l++)
            {
                int input = sizes[l], output = sizes[l + 1];
                weights[l] = new double[checked(output * (input + 1))];
                double limit = Math.Sqrt(6.0 / (input + output));
                for (int n = 0; n < output; n++)
                    for (int i = 0; i < input; i++)
                        weights[l][n * (input + 1) + i] = (2 * random.NextDouble() - 1) * limit;
            }
            firstMoment = NewGradient();
            secondMoment = NewGradient();
        }

        public double[] Compute(double[] input)
        {
            return Forward(input)[sizes.Length - 1];
        }

        internal void ReadWeights(BinaryReader reader)
        {
            foreach (double[] layer in weights)
                for (int i = 0; i < layer.Length; i++)
                {
                    double value = reader.ReadDouble();
                    if (double.IsNaN(value) || double.IsInfinity(value))
                        throw new InvalidDataException("Некорректный вес сети.");
                    layer[i] = value;
                }
        }

        private double[][] Forward(double[] input)
        {
            if (input == null || input.Length != sizes[0])
                throw new ArgumentException("Неверная длина входного вектора.");
            double[][] activations = new double[sizes.Length][];
            activations[0] = input;
            for (int l = 0; l < weights.Length; l++)
            {
                int inputSize = sizes[l];
                activations[l + 1] = new double[sizes[l + 1]];
                for (int n = 0; n < sizes[l + 1]; n++)
                {
                    int offset = n * (inputSize + 1);
                    double sum = weights[l][offset + inputSize];
                    for (int i = 0; i < inputSize; i++)
                        sum += weights[l][offset + i] * activations[l][i];
                    activations[l + 1][n] = 1.0 / (1.0 + Math.Exp(-sum));
                }
            }
            return activations;
        }

        private double[][] NewGradient()
        {
            double[][] gradient = new double[weights.Length][];
            for (int l = 0; l < weights.Length; l++)
                gradient[l] = new double[weights[l].Length];
            return gradient;
        }

        private double Accumulate(double[] input, int label, double[][] gradient)
        {
            if (label < 0 || label >= sizes[sizes.Length - 1])
                throw new ArgumentOutOfRangeException(nameof(label));
            double[][] a = Forward(input);
            double[] delta = new double[sizes[sizes.Length - 1]];
            double error = 0;
            for (int n = 0; n < delta.Length; n++)
            {
                double output = a[a.Length - 1][n];
                double difference = output - (n == label ? 1.0 : 0.0);
                error += difference * difference;
                delta[n] = difference;
            }
            for (int l = weights.Length - 1; l >= 0; l--)
            {
                int inputSize = sizes[l];
                double[] previous = new double[inputSize];
                for (int n = 0; n < delta.Length; n++)
                {
                    int offset = n * (inputSize + 1);
                    for (int i = 0; i < inputSize; i++)
                    {
                        gradient[l][offset + i] += delta[n] * a[l][i];
                        previous[i] += weights[l][offset + i] * delta[n];
                    }
                    gradient[l][offset + inputSize] += delta[n];
                }
                for (int i = 0; i < inputSize; i++)
                    previous[i] *= a[l][i] * (1 - a[l][i]);
                delta = previous;
            }
            return error;
        }

        public double TrainEpoch(double[][] inputs, int[] labels, bool parallel)
        {
            if (inputs == null || labels == null || inputs.Length == 0 || inputs.Length != labels.Length)
                throw new ArgumentException("Нужны непустые входы и метки одинаковой длины.");
            int[] order = new int[inputs.Length];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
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
                if (workers > 1) Parallel.For(0, workers, calculate);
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
                        double g = sum / count;
                        firstMoment[l][i] = 0.9 * firstMoment[l][i] + 0.1 * g;
                        secondMoment[l][i] = 0.999 * secondMoment[l][i] + 0.001 * g * g;
                        weights[l][i] -= Rate * (firstMoment[l][i] / correction1) /
                            (Math.Sqrt(secondMoment[l][i] / correction2) + 1e-8);
                    }
            }
            return total / inputs.Length;
        }
    }
}

