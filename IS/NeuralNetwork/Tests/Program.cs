using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using NeuralNetwork1;

internal static class Program
{
    // Проверяет обработку изображения и обучение на отдельных тестовых фигурах.
    [STAThread]
    private static void Main()
    {
        TestStand(); // Проверяем создание формы и сети с настройками по умолчанию.
        TestDigits(); // Проверяем обе реализации на синтетических цифрах.
        using (Bitmap image = new Bitmap(100, 100))
        {
            using (Graphics g = Graphics.FromImage(image))
            {
                g.Clear(Color.White); // Создаём контрастный образ.
                g.DrawLine(Pens.Black, 30, 20, 70, 80);
            }
            double[] features = DigitFeatures.Extract(image, 160);
            if (features.Length != 800 || features.All(x => x == 0) || features.Any(x => x < 0 || x > 1))
                throw new Exception("Ошибка извлечения сенсоров.");
            if (DigitFeatures.Extract(image, 160, 6).Length != 800)
                throw new Exception("Ошибка поворота.");
        }
        GenerateImage generator = new GenerateImage(123); // Фиксируем последовательность фигур.
        SamplesSet train = new SamplesSet(), test = new SamplesSet();
        for (int i = 0; i < 600; i++) train.AddSample(generator.GenerateFigure());
        for (int i = 0; i < 200; i++) test.AddSample(generator.GenerateFigure());
        BaseNetwork own = new StudentNetwork(new[] { 400, 64, 32, 4 });
        Type type = typeof(BaseNetwork).Assembly.GetType("NeuralNetwork1.AccordNet", true);
        BaseNetwork library = (BaseNetwork)Activator.CreateInstance(type, new object[] { new[] { 400, 64, 32, 4 } });
        foreach (BaseNetwork network in new[] { own, library })
        {
            double loss = network.TrainOnDataSet(train, 100, 0, false);
            double accuracy = test.TestNeuralNetwork(network);
            Console.WriteLine("{0}: ошибка {1:F4}, точность {2:P1}", network.GetType().Name, loss, accuracy);
            if (double.IsNaN(loss) || accuracy <= 0.25) throw new Exception("Сеть не превысила случайный выбор.");
        }
    }

    // Проверяет стартовую конфигурацию без показа окна.
    private static void TestStand()
    {
        var factories = new Dictionary<string, Func<int[], BaseNetwork>>
        {
            { "Student", sizes => new StudentNetwork(sizes) }
        };
        using (var stand = new NeuralNetworksStand(factories))
        {
            Sample sample = new GenerateImage(7).GenerateFigure(); // Создаём один образ.
            stand.Net.Predict(sample); // Проверяем доступность сети формы.
            if (sample.Output.Length != 4) throw new Exception("Стенд должен иметь четыре выхода.");
        }
    }

    // Проверяет полный путь от изображения до предсказаний двух сетей.
    private static void TestDigits()
    {
        List<double[]> inputs = new List<double[]>();
        List<int> labels = new List<int>();
        for (int digit = 0; digit < 10; digit++)
            using (Bitmap image = new Bitmap(160, 160))
            {
                using (Graphics graphics = Graphics.FromImage(image))
                using (Font font = new Font(FontFamily.GenericSansSerif, 90, FontStyle.Regular))
                {
                    graphics.Clear(Color.White); // Контрастный фон для бинаризации.
                    graphics.DrawString(digit.ToString(), font, Brushes.Black, 25, 10); // Рисуем цифру.
                }
                foreach (double angle in new[] { -6.0, 0.0, 6.0 })
                {
                    inputs.Add(DigitFeatures.Extract(image, 160, angle)); // Повороты обучающего образца.
                    labels.Add(digit);
                }
            }
        DigitClassifier model = new DigitClassifier();
        model.Train(inputs.ToArray(), labels.ToArray(), 200, epoch => { }); // Обучаем обе сети на синтетической выборке.
        int own = 0, accord = 0;
        for (int i = 1; i < inputs.Count; i += 3)
        {
            double[][] result = model.Predict(inputs[i]); // Проверяем распознавание.
            if (DigitClassifier.ClassOf(result[0]) == labels[i]) own++;
            if (DigitClassifier.ClassOf(result[1]) == labels[i]) accord++;
        }
        Console.WriteLine("Синтетические цифры: своя {0}/10, Accord {1}/10", own, accord);
        if (own < 5 || accord < 5) throw new Exception("Проверка классификаторов цифр не пройдена.");
    }
}
