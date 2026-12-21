using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace NeuralNetwork1
{
    /// <summary>Пороговая обработка и сенсоры рукописного символа.</summary>
    public static class DigitFeatures
    {
        private const int Size = 200; // Размер нормализованного изображения.
        public const int Count = Size * 4; // Проекции и переходы по строкам и столбцам.

        /// <summary>Выделяет символ и вычисляет признаки с возможным поворотом для обучения.</summary>
        public static double[] Extract(Bitmap image, int threshold, double angle = 0)
        {
            bool[,] source = ReadMask(image, threshold); // Получаем бинарную маску кадра.
            int height = source.GetLength(1), width = source.GetLength(0); // Читаем размеры маски.
            int left = width, top = height, right = -1, bottom = -1; // Начальные границы отмечают пустую область.
            for (int y = 0; y < height; y++) // Перебираем строки кадра.
                for (int x = 0; x < width; x++) // Перебираем столбцы кадра.
                    if (source[x, y]) // Учитываем только тёмные пиксели.
                    {
                        left = Math.Min(left, x); right = Math.Max(right, x); // Расширяем горизонтальные границы.
                        top = Math.Min(top, y); bottom = Math.Max(bottom, y); // Расширяем вертикальные границы.
                    }
            if (right < left) throw new ArgumentException("На изображении нет тёмного символа."); // Отклоняем пустой кадр.
            int sourceWidth = right - left + 1, sourceHeight = bottom - top + 1; // Измеряем выделенный символ.
            double scale = 160.0 / Math.Max(sourceWidth, sourceHeight); // Оставляем поля.
            int targetWidth = Math.Max(1, (int)Math.Round(sourceWidth * scale)); // Вычисляем ширину символа.
            int targetHeight = Math.Max(1, (int)Math.Round(sourceHeight * scale)); // Вычисляем высоту символа.
            bool[,] mask = new bool[Size, Size]; // Создаём центрированную маску.
            double radians = angle * Math.PI / 180, cos = Math.Cos(radians), sin = Math.Sin(radians); // Готовим поворот.
            for (int y = 0; y < Size; y++) // Перебираем строки нормализованной маски.
                for (int x = 0; x < Size; x++) // Перебираем столбцы маски.
                {
                    // Обратное отображение поворота сохраняет все пиксели результата.
                    double dx = x - (Size - 1) / 2.0, dy = y - (Size - 1) / 2.0; // Отсчитываем координаты от центра.
                    double tx = cos * dx + sin * dy + (Size - 1) / 2.0 - (Size - targetWidth) / 2; // Находим исходную абсциссу.
                    double ty = -sin * dx + cos * dy + (Size - 1) / 2.0 - (Size - targetHeight) / 2; // Находим исходную ординату.
                    if (tx >= 0 && ty >= 0 && tx < targetWidth && ty < targetHeight) // Проверяем границы символа.
                    {
                        int sx = Math.Min(right, left + (int)(tx / scale)); // Возвращаемся к ширине исходного кадра.
                        int sy = Math.Min(bottom, top + (int)(ty / scale)); // Возвращаемся к высоте исходного кадра.
                        mask[x, y] = source[sx, sy]; // Копируем ближайший пиксель.
                    }
                }
            double[] features = new double[Count]; // Выделяем 800 значений сенсоров.
            for (int y = 0; y < Size; y++) // Считаем признаки по строкам.
                for (int x = 0; x < Size; x++) // Считаем признаки по столбцам.
                {
                    if (mask[x, y]) { features[y] += 1.0 / Size; features[Size + x] += 1.0 / Size; } // Считаем долю тёмных пикселей.
                    if (x > 0 && mask[x, y] != mask[x - 1, y]) features[2 * Size + y] += 1.0 / 20; // Считаем переходы строки.
                    if (y > 0 && mask[x, y] != mask[x, y - 1]) features[3 * Size + x] += 1.0 / 20; // Считаем переходы столбца.
                }
            for (int i = 2 * Size; i < Count; i++) features[i] = Math.Min(1, features[i]); // Ограничиваем значения переходов.
            return features; // Передаём признаки классификатору.
        }

        // Переводит цветной кадр в бинарную маску по яркости.
        private static bool[,] ReadMask(Bitmap image, int threshold)
        {
            using (Bitmap copy = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb)) // Приводим кадр к известному формату пикселей.
            {
                using (Graphics graphics = Graphics.FromImage(copy)) graphics.DrawImageUnscaled(image, 0, 0); // Копируем исходный кадр.
                Rectangle bounds = new Rectangle(0, 0, copy.Width, copy.Height); // Выбираем весь кадр.
                BitmapData data = copy.LockBits(bounds, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); // Получаем доступ к строкам.
                try
                {
                    byte[] row = new byte[copy.Width * 4]; // Четыре байта на пиксель.
                    bool[,] result = new bool[copy.Width, copy.Height]; // Храним бинарную маску.
                    for (int y = 0; y < copy.Height; y++) // Читаем строки по очереди.
                    {
                        Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), row, 0, row.Length); // Копируем строку из памяти изображения.
                        for (int x = 0; x < copy.Width; x++) // Проверяем яркость каждого пикселя.
                        {
                            int i = x * 4; // Находим начало пикселя BGRA.
                            int brightness = (row[i + 2] * 299 + row[i + 1] * 587 + row[i] * 114) / 1000; // Считаем взвешенную яркость.
                            result[x, y] = brightness < threshold; // Пиксель символа темнее порога.
                        }
                    }
                    return result; // Возвращаем маску тёмных пикселей.
                }
                finally { copy.UnlockBits(data); } // Освобождаем доступ к памяти изображения.
            }
        }
    }
}
