using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

namespace WpfApp1
{
    public static class GraphicsAlgorithms
    {
        // ЗАДАНИЕ 1а
        public static void FloodFillSpanColor(WriteableBitmap bitmap, int startX, int startY, Color fillColor)
        {
            int width = bitmap.PixelWidth;
            int height = bitmap.PixelHeight;

            if (startX < 0 || startX >= width || startY < 0 || startY >= height)
                return;

            bitmap.Lock();
            try
            {
                Color targetColor = GetPixelFast(bitmap, startX, startY);
                if (targetColor == fillColor)
                    return;

                FillSpanRecursive(bitmap, startX, startY, targetColor, fillColor, width, height);

                bitmap.AddDirtyRect(new Int32Rect(0, 0, width, height));
            }
            finally
            {
                bitmap.Unlock();
            }
        }

        private static void FillSpanRecursive(WriteableBitmap bitmap, int x, int y, Color targetColor, Color fillColor, int width, int height)
        {
            int xLeft = x;
            while (xLeft >= 0 && GetPixelFast(bitmap, xLeft, y) == targetColor)
                xLeft--;
            xLeft++;

            int xRight = x;
            while (xRight < width && GetPixelFast(bitmap, xRight, y) == targetColor)
                xRight++;
            xRight--;

            for (int i = xLeft; i <= xRight; i++)
                SetPixelFast(bitmap, i, y, fillColor);

            // Строка выше
            if (y > 0)
            {
                int xNew = xLeft;
                while (xNew <= xRight)
                {
                    while (xNew <= xRight && GetPixelFast(bitmap, xNew, y - 1) != targetColor)
                        xNew++;
                    if (xNew > xRight) break;

                    int xSpanRight = xNew;
                    while (xSpanRight <= xRight && GetPixelFast(bitmap, xSpanRight, y - 1) == targetColor)
                        xSpanRight++;

                    FillSpanRecursive(bitmap, xSpanRight - 1, y - 1, targetColor, fillColor, width, height);
                    xNew = xSpanRight + 1;
                }
            }

            // Строка ниже
            if (y < height - 1)
            {
                int xNew = xLeft;
                while (xNew <= xRight)
                {
                    while (xNew <= xRight && GetPixelFast(bitmap, xNew, y + 1) != targetColor)
                        xNew++;
                    if (xNew > xRight) break;

                    int xSpanRight = xNew;
                    while (xSpanRight <= xRight && GetPixelFast(bitmap, xSpanRight, y + 1) == targetColor)
                        xSpanRight++;

                    FillSpanRecursive(bitmap, xSpanRight - 1, y + 1, targetColor, fillColor, width, height);
                    xNew = xSpanRight + 1;
                }
            }
        }

        // ЗАДАНИЕ 1б
        public static void FloodFillSpanPattern(WriteableBitmap bitmap, int startX, int startY, WriteableBitmap patternBitmap)
        {
            int width = bitmap.PixelWidth;
            int height = bitmap.PixelHeight;
            int stride = bitmap.BackBufferStride;
            int bufferSize = stride * height;

            if (startX < 0 || startX >= width || startY < 0 || startY >= height)
                return;
            if (patternBitmap == null)
                return;

            int pWidth = patternBitmap.PixelWidth;
            int pHeight = patternBitmap.PixelHeight;
            int pStride = patternBitmap.BackBufferStride;
            int pBufferSize = pStride * pHeight;

            byte[] pixels = new byte[bufferSize];
            byte[] patternPixels = new byte[pBufferSize];
            bool[] processed = new bool[width * height]; // Отслеживание обработанных пикселей

            bitmap.Lock();
            Marshal.Copy(bitmap.BackBuffer, pixels, 0, bufferSize);
            bitmap.Unlock();

            patternBitmap.Lock();
            Marshal.Copy(patternBitmap.BackBuffer, patternPixels, 0, pBufferSize);
            patternBitmap.Unlock();

            int targetIndex = startY * stride + startX * 4;
            byte tB = pixels[targetIndex], tG = pixels[targetIndex + 1];
            byte tR = pixels[targetIndex + 2], tA = pixels[targetIndex + 3];

            var stack = new Stack<(int x, int y)>();
            stack.Push((startX, startY));

            while (stack.Count > 0)
            {
                var (x, y) = stack.Pop();
                int rowStart = y * stride;

                int xLeft = x;
                while (xLeft >= 0)
                {
                    int idx = rowStart + xLeft * 4;
                    if (pixels[idx] != tB || pixels[idx + 1] != tG ||
                        pixels[idx + 2] != tR || pixels[idx + 3] != tA)
                        break;
                    xLeft--;
                }
                xLeft++;

                int xRight = x;
                while (xRight < width)
                {
                    int idx = rowStart + xRight * 4;
                    if (pixels[idx] != tB || pixels[idx + 1] != tG ||
                        pixels[idx + 2] != tR || pixels[idx + 3] != tA)
                        break;
                    xRight++;
                }
                xRight--;

                for (int i = xLeft; i <= xRight; i++)
                {
                    int px = i % pWidth;
                    int py = y % pHeight;
                    int pIdx = py * pStride + px * 4;
                    int idx = rowStart + i * 4;

                    pixels[idx] = patternPixels[pIdx];
                    pixels[idx + 1] = patternPixels[pIdx + 1];
                    pixels[idx + 2] = patternPixels[pIdx + 2];
                    pixels[idx + 3] = patternPixels[pIdx + 3];

                    processed[y * width + i] = true;
                }

                if (y > 0)
                    PushSpans(stack, pixels, processed, stride, xLeft, xRight, y - 1,
                        tR, tG, tB, tA, width, height);

                if (y < height - 1)
                    PushSpans(stack, pixels, processed, stride, xLeft, xRight, y + 1,
                        tR, tG, tB, tA, width, height);
            }

            bitmap.Lock();
            Marshal.Copy(pixels, 0, bitmap.BackBuffer, bufferSize);
            bitmap.AddDirtyRect(new Int32Rect(0, 0, width, height));
            bitmap.Unlock();
        }

        private static void PushSpans(
            Stack<(int x, int y)> stack, byte[] pixels, bool[] processed, int stride,
            int xLeft, int xRight, int y,
            byte tR, byte tG, byte tB, byte tA,
            int width, int height)
        {
            int xNew = xLeft;
            int rowStart = y * stride;

            while (xNew <= xRight)
            {
                while (xNew <= xRight)
                {
                    int idx = rowStart + xNew * 4;
                    if (pixels[idx] == tB && pixels[idx + 1] == tG &&
                        pixels[idx + 2] == tR && pixels[idx + 3] == tA &&
                        !processed[y * width + xNew])
                        break;
                    xNew++;
                }
                if (xNew > xRight) break;

                int xSpanRight = xNew;
                while (xSpanRight <= xRight)
                {
                    int idx = rowStart + xSpanRight * 4;
                    if (pixels[idx] != tB || pixels[idx + 1] != tG ||
                        pixels[idx + 2] != tR || pixels[idx + 3] != tA ||
                        processed[y * width + xSpanRight])
                        break;
                    xSpanRight++;
                }

                stack.Push((xSpanRight - 1, y));
                xNew = xSpanRight + 1;
            }
        }

        // ==========================================
        // Быстрые методы доступа к пикселям (БЕЗ Lock/Unlock)
        // Вызывающий код ДОЛЖЕН сам оборачивать вызовы в Lock/Unlock
        // ==========================================
        public static Color GetPixelFast(WriteableBitmap bitmap, int x, int y)
        {
            if (x < 0 || x >= bitmap.PixelWidth || y < 0 || y >= bitmap.PixelHeight)
                return Colors.Transparent;

            int stride = bitmap.BackBufferStride;
            int index = y * stride + x * 4;

            byte b = Marshal.ReadByte(bitmap.BackBuffer, index);
            byte g = Marshal.ReadByte(bitmap.BackBuffer, index + 1);
            byte r = Marshal.ReadByte(bitmap.BackBuffer, index + 2);
            byte a = Marshal.ReadByte(bitmap.BackBuffer, index + 3);

            return Color.FromArgb(a, r, g, b);
        }

        public static void SetPixelFast(WriteableBitmap bitmap, int x, int y, Color color)
        {
            if (x < 0 || x >= bitmap.PixelWidth || y < 0 || y >= bitmap.PixelHeight)
                return;

            int stride = bitmap.BackBufferStride;
            int index = y * stride + x * 4;

            Marshal.WriteByte(bitmap.BackBuffer, index, color.B);
            Marshal.WriteByte(bitmap.BackBuffer, index + 1, color.G);
            Marshal.WriteByte(bitmap.BackBuffer, index + 2, color.R);
            Marshal.WriteByte(bitmap.BackBuffer, index + 3, color.A);
        }

       //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        // ЗАДАНИЕ 1в: Выделение границы связной области
        public static List<Point> TraceBoundary(WriteableBitmap bitmap,int startX,int startY,Color boundaryColor)
        {
            // Список, куда будем записывать точки границы
            // в порядке их обхода
            List<Point> boundary = new List<Point>();

            int width = bitmap.PixelWidth;
            int height = bitmap.PixelHeight;

            // Проверяем, что начальная точка находится внутри изображения
            if (startX < 0 || startX >= width ||
                startY < 0 || startY >= height)
            {
                return boundary;
            }

            bitmap.Lock();

            try
            {
                // Проверяем, действительно ли начальная точка
                // принадлежит границе нужного цвета
                if (GetPixelFast(bitmap, startX, startY) != boundaryColor)
                    return boundary;

                // 8 соседей пикселя.
                // Порядок обхода — по часовой стрелке.
                int[] dx = { -1, 0, 1, 1, 1, 0, -1, -1 };
                int[] dy = { -1, -1, -1, 0, 1, 1, 1, 0 };

                Point start = new Point(startX, startY);

                // Текущая точка границы
                Point current = start;

                // Начинаем поиск соседей с точки слева
                // от начального пикселя
                Point backtrack = new Point(startX - 1, startY);

                // Первая точка после начальной.
                // Она понадобится для определения завершения обхода.
                Point? firstNext = null;

                // Добавляем начальную точку в список
                boundary.Add(start);

                // Защита от бесконечного цикла
                int maxSteps = width * height * 8;
                int steps = 0;

                while (steps < maxSteps)
                {
                    steps++;

                    // Определяем, с какого соседа начинать поиск
                    int backIndex = 0;

                    int backDx = (int)backtrack.X - (int)current.X;
                    int backDy = (int)backtrack.Y - (int)current.Y;

                    for (int i = 0; i < 8; i++)
                    {
                        if (dx[i] == backDx && dy[i] == backDy)
                        {
                            backIndex = i;
                            break;
                        }
                    }

                    bool found = false;
                    Point next = current;
                    Point newBacktrack = backtrack;

                    // Проверяем 8 соседних пикселей по часовой стрелке
                    for (int step = 1; step <= 8; step++)
                    {
                        int index = (backIndex + step) % 8;

                        int nx = (int)current.X + dx[index];
                        int ny = (int)current.Y + dy[index];

                        // Проверяем границы изображения
                        if (nx < 0 || nx >= width ||
                            ny < 0 || ny >= height)
                        {
                            continue;
                        }

                        // Если сосед имеет цвет границы,
                        // значит нашли следующую точку
                        if (GetPixelFast(bitmap, nx, ny) == boundaryColor)
                        {
                            next = new Point(nx, ny);

                            // Запоминаем пиксель перед найденным соседом.
                            // Отсюда начнём поиск на следующем шаге.
                            int previousIndex = (index + 7) % 8;

                            newBacktrack = new Point(
                                current.X + dx[previousIndex],
                                current.Y + dy[previousIndex]);

                            found = true;
                            break;
                        }
                    }

                    // Если соседняя точка границы не найдена,
                    // значит продолжать обход невозможно
                    if (!found)
                        break;

                    // Запоминаем первую точку после стартовой
                    if (firstNext == null)
                    {
                        firstNext = next;
                    }
                    else
                    {
                        // Если вернулись в начальную точку
                        // и снова собираемся идти в первую найденную точку,
                        // значит полный обход границы завершён
                        if (current == start && next == firstNext.Value)
                            break;
                    }

                    // Переходим к следующей точке
                    current = next;
                    backtrack = newBacktrack;

                    // Начальную точку второй раз в список не добавляем
                    if (current != start)
                    {
                        boundary.Add(current);
                    }
                }
            }
            finally
            {
                bitmap.Unlock();
            }

            // Возвращаем точки границы
            // в порядке их обхода
            return boundary;
        }

        // ЗАДАНИЕ 2: Целочисленный алгоритм Брезенхема
        public static void DrawLineBresenham(WriteableBitmap bitmap,int x0,int y0,int x1,int y1,Color color)
        {
            bitmap.Lock();

            try
            {
                // Разница по X
                int dx = Math.Abs(x1 - x0);

                // Разница по Y
                int dy = Math.Abs(y1 - y0);

                // Направление движения по X
                int sx = x0 < x1 ? 1 : -1;

                // Направление движения по Y
                int sy = y0 < y1 ? 1 : -1;

                // Ошибка алгоритма
                int err = dx - dy;

                while (true)
                {
                    // Рисуем текущий пиксель
                    SetPixelFast(bitmap, x0, y0, color);

                    // Если дошли до конечной точки
                    if (x0 == x1 && y0 == y1)
                        break;

                    // Удвоенная ошибка
                    int e2 = 2 * err;

                    // Решаем, нужно ли двигаться по X
                    if (e2 > -dy)
                    {
                        err -= dy;
                        x0 += sx;
                    }

                    // Решаем, нужно ли двигаться по Y
                    if (e2 < dx)
                    {
                        err += dx;
                        y0 += sy;
                    }
                }

                // Обновляем изображение
                bitmap.AddDirtyRect(
                    new Int32Rect(
                        0,
                        0,
                        bitmap.PixelWidth,
                        bitmap.PixelHeight));
            }
            finally
            {
                bitmap.Unlock();
            }
        }

        // ЗАДАНИЕ 2: Алгоритм Ву
        public static void DrawLineWu(WriteableBitmap bitmap,int x0,int y0,int x1,int y1,Color color)
        {
            bitmap.Lock();

            try
            {
                // Проверяем, является ли линия более вертикальной, чем горизонтальной
                bool steep = Math.Abs(y1 - y0) > Math.Abs(x1 - x0);

                // Если линия крутая, меняем X и Y местами
                if (steep)
                {
                    Swap(ref x0, ref y0);
                    Swap(ref x1, ref y1);
                }

                // Всегда рисуем слева направо
                if (x0 > x1)
                {
                    Swap(ref x0, ref x1);
                    Swap(ref y0, ref y1);
                }

                // Разница координат
                double dx = x1 - x0;
                double dy = y1 - y0;

                // Наклон линии
                double gradient = dx == 0 ? 1 : dy / dx;

                // Текущее значение Y
                double y = y0;

                // Проходим от начала до конца линии
                for (int x = x0; x <= x1; x++)
                {
                    // Целая часть Y
                    int yInt = (int)Math.Floor(y);

                    // Дробная часть Y
                    double fraction = y - yInt;

                    if (steep)
                    {
                        // Для крутой линии координаты меняются местами

                        PlotWuPixel(
                            bitmap,
                            yInt,
                            x,
                            color,
                            1.0 - fraction);

                        PlotWuPixel(
                            bitmap,
                            yInt + 1,
                            x,
                            color,
                            fraction);
                    }
                    else
                    {
                        // Основной пиксель
                        PlotWuPixel(
                            bitmap,
                            x,
                            yInt,
                            color,
                            1.0 - fraction);

                        // Соседний пиксель
                        PlotWuPixel(
                            bitmap,
                            x,
                            yInt + 1,
                            color,
                            fraction);
                    }

                    // Переходим к следующему X
                    y += gradient;
                }

                bitmap.AddDirtyRect(
                    new Int32Rect(
                        0,
                        0,
                        bitmap.PixelWidth,
                        bitmap.PixelHeight));
            }
            finally
            {
                bitmap.Unlock();
            }
        }
        // Рисует один пиксель с заданной интенсивностью
        private static void PlotWuPixel(
            WriteableBitmap bitmap,
            int x,
            int y,
            Color color,
            double intensity)
        {
            if (x < 0 || x >= bitmap.PixelWidth ||
                y < 0 || y >= bitmap.PixelHeight)
                return;

            // Ограничиваем интенсивность от 0 до 1
            intensity = Math.Max(0, Math.Min(1, intensity));

            // Получаем текущий цвет пикселя
            Color background = GetPixelFast(bitmap, x, y);

            // Смешиваем цвет линии с цветом фона
            byte r = (byte)(
                background.R * (1 - intensity) +
                color.R * intensity);

            byte g = (byte)(
                background.G * (1 - intensity) +
                color.G * intensity);

            byte b = (byte)(
                background.B * (1 - intensity) +
                color.B * intensity);

            Color result = Color.FromArgb(
                255,
                r,
                g,
                b);

            SetPixelFast(bitmap, x, y, result);
        }


        // Меняет два целых числа местами
        private static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        // ЗАДАНИЕ 3: Градиентное окрашивание треугольника
        public static void DrawGradientTriangle(WriteableBitmap bitmap, Point p1, Color c1, Point p2, Color c2, Point p3, Color c3)
        {
            double denominator =
                (p2.Y - p3.Y) * (p1.X - p3.X) +
                (p3.X - p2.X) * (p1.Y - p3.Y);

            // Вырожденный треугольник не имеет внутренней области.
            if (Math.Abs(denominator) < 1e-10)
                return;

            int minX = Math.Max(0, (int)Math.Floor(Math.Min(p1.X, Math.Min(p2.X, p3.X))));
            int minY = Math.Max(0, (int)Math.Floor(Math.Min(p1.Y, Math.Min(p2.Y, p3.Y))));
            int maxX = Math.Min(bitmap.PixelWidth - 1, (int)Math.Ceiling(Math.Max(p1.X, Math.Max(p2.X, p3.X))));
            int maxY = Math.Min(bitmap.PixelHeight - 1, (int)Math.Ceiling(Math.Max(p1.Y, Math.Max(p2.Y, p3.Y))));

            if (minX > maxX || minY > maxY)
                return;

            bitmap.Lock();
            try
            {
                const double edgeTolerance = -1e-9;
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        // Вычисляем координаты для центра пикселя.
                        double px = x + 0.5;
                        double py = y + 0.5;
                        double a = ((p2.Y - p3.Y) * (px - p3.X) + (p3.X - p2.X) * (py - p3.Y)) / denominator;
                        double b = ((p3.Y - p1.Y) * (px - p3.X) + (p1.X - p3.X) * (py - p3.Y)) / denominator;
                        double c = 1.0 - a - b;

                        if (a < edgeTolerance || b < edgeTolerance || c < edgeTolerance)
                            continue;

                        byte red = InterpolateChannel(c1.R, c2.R, c3.R, a, b, c);
                        byte green = InterpolateChannel(c1.G, c2.G, c3.G, a, b, c);
                        byte blue = InterpolateChannel(c1.B, c2.B, c3.B, a, b, c);
                        byte alpha = InterpolateChannel(c1.A, c2.A, c3.A, a, b, c);
                        SetPixelFast(bitmap, x, y, Color.FromArgb(alpha, red, green, blue));
                    }
                }

                bitmap.AddDirtyRect(new Int32Rect(minX, minY, maxX - minX + 1, maxY - minY + 1));
            }
            finally
            {
                bitmap.Unlock();
            }
        }

        private static byte InterpolateChannel(byte first, byte second, byte third, double a, double b, double c)
        {
            double value = a * first + b * second + c * third;
            return (byte)Math.Clamp((int)Math.Round(value), byte.MinValue, byte.MaxValue);
        }
        
    }
}
