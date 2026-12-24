using System;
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

        public void Train(double[][] inputs, int[] labels, int epochs, Action<int> progress)
        {
            int[] structure = { DigitFeatures.Count, 64, 32, 10 };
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
