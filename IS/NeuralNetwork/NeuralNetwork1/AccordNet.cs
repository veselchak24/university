using System.Diagnostics;
using System.IO;
using System.Linq;
using Accord.Neuro;
using Accord.Neuro.Learning;

namespace NeuralNetwork1
{
    class AccordNet : BaseNetwork
    {
        private ActivationNetwork network;

        public Stopwatch stopWatch = new Stopwatch();

        public AccordNet(int[] structure)
        {
            network = new ActivationNetwork(new SigmoidFunction(2.0), structure[0], structure.Skip(1).ToArray());

            new NguyenWidrow(network).Randomize();
        }


        public override int Train(Sample sample, double acceptableError, bool parallel)
        {
            var teacher = MakeTeacher(parallel);

            int iters = 1;
            double[] target = Target(sample, sample.Output.Length);
            while (iters < 10000 && teacher.Run(sample.input, target) > acceptableError)
            {
                ++iters;
            }

            return iters;
        }

        private ISupervisedLearning MakeTeacher(bool parallel)
        {
            if (parallel)
                return new ParallelResilientBackpropagationLearning(network);
            return new ResilientBackpropagationLearning(network);
        }

        public override double TrainOnDataSet(SamplesSet samplesSet, int epochsCount, double acceptableError,
            bool parallel)
        {
            double[][] inputs = new double[samplesSet.Count][];
            double[][] outputs = new double[samplesSet.Count][];

            for (int i = 0; i < samplesSet.Count; ++i)
            {
                inputs[i] = samplesSet[i].input;
                outputs[i] = Target(samplesSet[i], samplesSet[i].Output.Length);
            }

            int epoch_to_run = 0;

            var teacher = MakeTeacher(parallel);

            double error = double.PositiveInfinity;

#if DEBUG
            StreamWriter errorsFile = File.CreateText("errors.csv");
#endif

            stopWatch.Restart();

            while (epoch_to_run < epochsCount && error > acceptableError)
            {
                epoch_to_run++;
                error = teacher.RunEpoch(inputs, outputs) / samplesSet.Count;
#if DEBUG
                errorsFile.WriteLine(error);
#endif
                OnTrainProgress((epoch_to_run * 1.0) / epochsCount, error, stopWatch.Elapsed);
            }

#if DEBUG
            errorsFile.Close();
#endif

            OnTrainProgress(1.0, error, stopWatch.Elapsed);

            stopWatch.Stop();

            return error;
        }

        protected override double[] Compute(double[] input)
        {
            return network.Compute(input);
        }

        private static double[] Target(Sample sample, int count)
        {
            double[] target = new double[count];
            target[(int)sample.actualClass] = 1;
            return target;
        }
    }
}

