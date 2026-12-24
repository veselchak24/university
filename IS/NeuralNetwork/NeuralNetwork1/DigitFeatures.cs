using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace NeuralNetwork1
{
    public static class DigitFeatures
    {
        private const int Size = 200;
        public const int Count = Size * 4 + 64 + 256;

        public static double[] Extract(Bitmap image, int threshold, double angle = 0)
        {
            bool[,] source = ReadMask(image, threshold);
            int height = source.GetLength(1), width = source.GetLength(0);
            int left = width, top = height, right = -1, bottom = -1;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    if (source[x, y])
                    {
                        left = Math.Min(left, x); right = Math.Max(right, x);
                        top = Math.Min(top, y); bottom = Math.Max(bottom, y);
                    }
            if (right < left) throw new ArgumentException("На изображении нет тёмного символа.");
            int sourceWidth = right - left + 1, sourceHeight = bottom - top + 1;
            double scale = 160.0 / Math.Max(sourceWidth, sourceHeight);
            int targetWidth = Math.Max(1, (int)Math.Round(sourceWidth * scale));
            int targetHeight = Math.Max(1, (int)Math.Round(sourceHeight * scale));
            bool[,] mask = new bool[Size, Size];
            double radians = angle * Math.PI / 180, cos = Math.Cos(radians), sin = Math.Sin(radians);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    double dx = x - (Size - 1) / 2.0, dy = y - (Size - 1) / 2.0;
                    double tx = cos * dx + sin * dy + (Size - 1) / 2.0 - (Size - targetWidth) / 2;
                    double ty = -sin * dx + cos * dy + (Size - 1) / 2.0 - (Size - targetHeight) / 2;
                    if (tx >= 0 && ty >= 0 && tx < targetWidth && ty < targetHeight)
                    {
                        int sx = Math.Min(right, left + (int)(tx / scale));
                        int sy = Math.Min(bottom, top + (int)(ty / scale));
                        mask[x, y] = source[sx, sy];
                    }
                }
            double[] features = new double[Count];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    if (mask[x, y]) { features[y] += 1.0 / Size; features[Size + x] += 1.0 / Size; }
                    if (x > 0 && mask[x, y] != mask[x - 1, y]) features[2 * Size + y] += 1.0 / 20;
                    if (y > 0 && mask[x, y] != mask[x, y - 1]) features[3 * Size + x] += 1.0 / 20;
                }
            for (int i = 2 * Size; i < 4 * Size; i++) features[i] = Math.Min(1, features[i]);
            // Local ink density and four-bin gradient histograms in 25x25 cells.
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    if (mask[x, y]) features[800 + (y / 25) * 8 + x / 25] += 1.0 / 625;
            // Average 5x5 areas before measuring stroke direction. This reduces
            // sensitivity to pixel stair-steps and camera antialiasing.
            int[,] coarse = new int[40, 40];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    if (mask[x, y]) coarse[x/5, y/5]++;
            for (int y = 1; y < 39; y++)
                for (int x = 1; x < 39; x++)
                {
                    int gx = coarse[x+1,y-1] + 2*coarse[x+1,y] + coarse[x+1,y+1]
                              - coarse[x-1,y-1] - 2*coarse[x-1,y] - coarse[x-1,y+1];
                    int gy = coarse[x-1,y+1] + 2*coarse[x,y+1] + coarse[x+1,y+1]
                              - coarse[x-1,y-1] - 2*coarse[x,y-1] - coarse[x+1,y-1];
                    int ax = Math.Abs(gx), ay = Math.Abs(gy);
                    if (ax + ay == 0) continue;
                    int bin = ax > 2*ay ? 0 : ay > 2*ax ? 2 : gx*gy > 0 ? 1 : 3;
                    features[864 + ((y / 5) * 8 + x / 5) * 4 + bin] += ax + ay;
                }
            for (int cell = 0; cell < 64; cell++)
            {
                int start = 864 + cell * 4;
                double norm = 1e-6;
                for (int k = 0; k < 4; k++) norm += features[start+k] * features[start+k];
                norm = Math.Sqrt(norm);
                for (int k = 0; k < 4; k++) features[start+k] /= norm;
            }
            return features;
        }


        private static bool[,] ReadMask(Bitmap image, int threshold)
        {
            using (Bitmap copy = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics graphics = Graphics.FromImage(copy)) graphics.DrawImageUnscaled(image, 0, 0);
                Rectangle bounds = new Rectangle(0, 0, copy.Width, copy.Height);
                BitmapData data = copy.LockBits(bounds, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    byte[] row = new byte[copy.Width * 4];
                    bool[,] result = new bool[copy.Width, copy.Height];
                    for (int y = 0; y < copy.Height; y++)
                    {
                        Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), row, 0, row.Length);
                        for (int x = 0; x < copy.Width; x++)
                        {
                            int i = x * 4;
                            int brightness = (row[i + 2] * 299 + row[i + 1] * 587 + row[i] * 114) / 1000;
                            result[x, y] = brightness < threshold;
                        }
                    }
                    return result;
                }
                finally { copy.UnlockBits(data); }
            }
        }
    }
}

