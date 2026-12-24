using System;
using System.IO;
using System.Linq;
using Accord.Neuro;
using Accord.Neuro.Learning;

namespace NeuralNetwork1
{
    public sealed class DigitClassifier
    {
        private Perceptron student;
        private ActivationNetwork accord;
        public bool Ready => student != null && accord != null;

        public static DigitClassifier Load(string path)
        {
            int[] sizes = { DigitFeatures.Count, 128, 64, 10 };
            using (var reader = new BinaryReader(File.OpenRead(path)))
            {
                if (new string(reader.ReadChars(4)) != "NND2" || reader.ReadInt32() != sizes.Length)
                    throw new InvalidDataException("Неверный формат модели.");
                foreach (int size in sizes)
                    if (reader.ReadInt32() != size) throw new InvalidDataException("Неверная структура сети.");
                var result = new DigitClassifier();
                result.student = new Perceptron(sizes);
                result.student.ReadWeights(reader);
                result.accord = new ActivationNetwork(new SigmoidFunction(1), sizes[0], sizes.Skip(1).ToArray());
                foreach (var layer in result.accord.Layers)
                    foreach (var neuron in layer.Neurons)
                    {
                        var activation = (ActivationNeuron)neuron;
                        for (int i = 0; i < activation.Weights.Length; i++)
                            activation.Weights[i] = ReadWeight(reader);
                        activation.Threshold = ReadWeight(reader);
                    }
                if (reader.BaseStream.Position != reader.BaseStream.Length)
                    throw new InvalidDataException("Лишние данные в файле модели.");
                return result;
            }
        }

        private static double ReadWeight(BinaryReader reader)
        {
            double value = reader.ReadDouble();
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new InvalidDataException("Некорректный вес сети.");
            return value;
        }

        public void Train(double[][] inputs, int[] labels, int epochs, Action<int> progress)
        {
            int[] structure = { DigitFeatures.Count, 128, 64, 10 };
            student = new Perceptron(structure);
            accord = new ActivationNetwork(new SigmoidFunction(1), structure[0], structure.Skip(1).ToArray());
            new NguyenWidrow(accord).Randomize();
            var teacher = new ResilientBackpropagationLearning(accord);
            double[][] targets = labels.Select(label =>
            {
                double[] target = new double[10];
                target[label] = 1;
                return target;
            }).ToArray();
            for (int epoch = 0; epoch < epochs; epoch++)
            {
                student.TrainEpoch(inputs, labels, false);
                teacher.RunEpoch(inputs, targets);
                progress(epoch + 1);
            }
        }

        public double[][] Predict(double[] features)
        {
            if (!Ready) throw new InvalidOperationException("Сначала обучите сети.");
            return new[] { student.Compute(features), accord.Compute(features) };
        }

        public static int ClassOf(double[] output)
        {
            return Array.IndexOf(output, output.Max());
        }
    }
}

