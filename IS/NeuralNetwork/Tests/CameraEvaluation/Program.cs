using System;
using System.Drawing;
using System.IO;
using NeuralNetwork1;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("CameraEvaluation <digits.nn> <folder of label_*.png>");
            return 1;
        }
        var model = DigitClassifier.Load(args[0]);
        int total = 0, own = 0, accord = 0, rejected = 0, agree = 0, correctAgree = 0;
        foreach (string file in Directory.GetFiles(args[1], "*.png"))
        {
            int label;
            if (!int.TryParse(Path.GetFileName(file).Split('_')[0], out label) || label < 0 || label > 9)
                throw new InvalidDataException("Invalid label in " + file);
            total++;
            try
            {
                using (var frame = new Bitmap(file))
                using (var digit = CameraDigitImage.Prepare(frame))
                {
                    var outputs = model.Predict(DigitFeatures.Extract(digit, 160));
                    int a = DigitClassifier.ClassOf(outputs[0]), b = DigitClassifier.ClassOf(outputs[1]);
                    if (a == label) own++;
                    if (b == label) accord++;
                    if (a == b) { agree++; if (a == label) correctAgree++; }
                }
            }
            catch (Exception ex) { rejected++; Console.Error.WriteLine(file + ": " + ex.Message); }
        }
        Console.WriteLine("Total {0}; own {1}; Accord {2}; rejected {3}; agreement {4}, correct agreement {5}",
            total, own, accord, rejected, agree, correctAgree);
        return 0;
    }
}
