using System;
using System.Collections.Generic;
using System.Collections;

namespace NeuralNetwork1
{
    public class Sample
    {
        public double[] input = null;

        public double[] error = null;

        public FigureType actualClass;

        public FigureType recognizedClass;

        public Sample(double[] inputValues, int classesCount, FigureType sampleClass = FigureType.Undef)
        {
            input = (double[]) inputValues.Clone();
            Output = new double[classesCount];
            if (sampleClass != FigureType.Undef) Output[(int) sampleClass] = 1;


            recognizedClass = FigureType.Undef;
            actualClass = sampleClass;
        }

        public double[] Output { get; private set; }

        public FigureType ProcessPrediction(double[] neuralOutput)
        {
            Output = neuralOutput;
            if (error == null)
                error = new double[Output.Length];

            recognizedClass = 0;
            for (int i = 0; i < Output.Length; ++i)
            {
                error[i] = (Output[i] - (i == (int) actualClass ? 1 : 0));
                if (Output[i] > Output[(int) recognizedClass]) recognizedClass = (FigureType) i;
            }

            return recognizedClass;
        }

        public double EstimatedError()
        {
            double Result = 0;
            for (int i = 0; i < Output.Length; ++i)
                Result += Math.Pow(error[i], 2);
            return Result;
        }

        public void updateErrorVector(double[] errorVector)
        {
            for (int i = 0; i < errorVector.Length; ++i)
                errorVector[i] += error[i];
        }

        public override string ToString()
        {
            string result = "Sample decoding : " + actualClass.ToString() + "(" + ((int) actualClass).ToString() +
                            "); " + Environment.NewLine + "Input : ";
            for (int i = 0; i < input.Length; ++i) result += input[i].ToString() + "; ";
            result += Environment.NewLine + "Output : ";
            if (Output == null) result += "null;";
            else
                for (int i = 0; i < Output.Length; ++i)
                    result += Output[i].ToString() + "; ";
            result += Environment.NewLine + "Error : ";

            if (error == null) result += "null;";
            else
                for (int i = 0; i < error.Length; ++i)
                    result += error[i].ToString() + "; ";
            result += Environment.NewLine + "Recognized : " + recognizedClass.ToString() + "(" +
                      ((int) recognizedClass).ToString() + "); " + Environment.NewLine;


            return result;
        }

        public bool Correct()
        {
            return actualClass == recognizedClass;
        }
    }

    public class SamplesSet : IEnumerable
    {
        public List<Sample> samples = new List<Sample>();

        public void AddSample(Sample image)
        {
            samples.Add(image);
        }

        public int Count => samples.Count;

        public IEnumerator GetEnumerator()
        {
            return samples.GetEnumerator();
        }

        public Sample this[int i]
        {
            get => samples[i];
            set => samples[i] = value;
        }

        public double TestNeuralNetwork(BaseNetwork network)
        {
            double correct = 0;
            double wrong = 0;
            foreach (var sample in samples)
            {
                if (sample.actualClass == network.Predict(sample)) ++correct;
                else ++wrong;
            }
            return correct / (correct + wrong);
        }

    }
}
