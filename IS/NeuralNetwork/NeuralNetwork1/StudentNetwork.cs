using System;
using System.Diagnostics;

namespace NeuralNetwork1
{
    public class StudentNetwork : BaseNetwork
    {
        private readonly Perceptron network;
        private readonly int classes;

        public StudentNetwork(int[] structure)
        {
            network = new Perceptron(structure);
            classes = structure[structure.Length - 1];
        }

        public override int Train(Sample sample, double acceptableError, bool parallel)
        {
            ValidateSample(sample);
            if (acceptableError < 0) throw new ArgumentOutOfRangeException(nameof(acceptableError));
            double[][] inputs = { sample.input };
            int[] labels = { (int)sample.actualClass };
            const int limit = 10000;
            int iteration = 0;
            while (iteration < limit)
            {
                sample.ProcessPrediction(network.Compute(sample.input));
                if (sample.EstimatedError() <= acceptableError) break;
                network.TrainEpoch(inputs, labels, parallel);
                iteration++;
            }
            sample.ProcessPrediction(network.Compute(sample.input));
            return iteration;
        }

        public override double TrainOnDataSet(SamplesSet samplesSet, int epochsCount, double acceptableError, bool parallel)
        {
            if (samplesSet == null || samplesSet.Count == 0) throw new ArgumentException("Выборка пуста.");
            if (epochsCount <= 0 || acceptableError < 0) throw new ArgumentOutOfRangeException();
            double[][] inputs = new double[samplesSet.Count][];
            int[] labels = new int[samplesSet.Count];
            for (int i = 0; i < samplesSet.Count; i++)
            {
                ValidateSample(samplesSet[i]);
                inputs[i] = samplesSet[i].input;
                labels[i] = (int)samplesSet[i].actualClass;
            }
            Stopwatch timer = Stopwatch.StartNew();
            double error = double.PositiveInfinity;
            for (int epoch = 0; epoch < epochsCount && error > acceptableError; epoch++)
            {
                error = network.TrainEpoch(inputs, labels, parallel);
                OnTrainProgress((epoch + 1.0) / epochsCount, error, timer.Elapsed);
            }
            OnTrainProgress(1, error, timer.Elapsed);
            return error;
        }

        private void ValidateSample(Sample sample)
        {
            if (sample == null || (int)sample.actualClass >= classes)
                throw new ArgumentException("Для обучения нужна известная метка класса.");
        }

        protected override double[] Compute(double[] input)
        {
            return network.Compute(input);
        }
    }
}

