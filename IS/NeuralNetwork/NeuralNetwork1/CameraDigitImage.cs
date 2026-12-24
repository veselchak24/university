using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace NeuralNetwork1
{
    // The green square in the preview corresponds to this region.
    public static class CameraDigitImage
    {
        private sealed class Component
        {
            public int[] Pixels;
            public int Left, Top, Right, Bottom;
        }

        public static Rectangle Region(Size size)
        {
            int side = Math.Max(1, (int)(Math.Min(size.Width, size.Height) * 0.70));
            return new Rectangle((size.Width - side) / 2, (size.Height - side) / 2, side, side);
        }

        public static Bitmap Prepare(Bitmap frame)
        {
            Rectangle roi = Region(frame.Size);
            int side = Math.Min(480, roi.Width);
            int count = side * side;
            byte[] gray = new byte[count];
            int[] histogram = new int[256];
            using (var small = new Bitmap(side, side, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(small))
                {
                    g.InterpolationMode = InterpolationMode.Bilinear;
                    g.DrawImage(frame, new Rectangle(0, 0, side, side), roi, GraphicsUnit.Pixel);
                }
                var data = small.LockBits(new Rectangle(0, 0, side, side), ImageLockMode.ReadOnly,
                    PixelFormat.Format32bppArgb);
                try
                {
                    byte[] row = new byte[side * 4];
                    for (int y = 0; y < side; y++)
                    {
                        Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), row, 0, row.Length);
                        for (int x = 0; x < side; x++)
                        {
                            int i = x * 4;
                            byte value = (byte)((299 * row[i+2] + 587 * row[i+1] + 114 * row[i]) / 1000);
                            gray[y * side + x] = value;
                        }
                    }
                }
                finally { small.UnlockBits(data); }
            }

            // Partially remove slow changes in paper illumination before Otsu.
            int pitch = side + 1;
            int[] integral = new int[pitch * pitch];
            for (int y = 0; y < side; y++)
            {
                int rowSum = 0;
                for (int x = 0; x < side; x++)
                {
                    rowSum += gray[y*side+x];
                    integral[(y+1)*pitch+x+1] = integral[y*pitch+x+1] + rowSum;
                }
            }
            int radius = Math.Max(2, side / 8);
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    int x0 = Math.Max(0, x-radius), x1 = Math.Min(side, x+radius+1);
                    int y0 = Math.Max(0, y-radius), y1 = Math.Min(side, y+radius+1);
                    int area = (x1-x0)*(y1-y0);
                    int sumArea = integral[y1*pitch+x1] - integral[y0*pitch+x1]
                                - integral[y1*pitch+x0] + integral[y0*pitch+x0];
                    double mean = (double)sumArea / area;
                    int value = (int)Math.Round(gray[y*side+x] - 0.8*(mean-220));
                    gray[y*side+x] = (byte)Math.Max(0, Math.Min(255, value));
                    histogram[gray[y*side+x]]++;
                }

            // Otsu threshold separates dark ink and light paper.
            double total = 0, sum = 0, bestVariance = -1, contrast = 0;
            for (int i = 0; i < 256; i++) total += i * histogram[i];
            int lowCount = 0, cut = 0;
            for (int i = 0; i < 255; i++)
            {
                lowCount += histogram[i];
                sum += i * histogram[i];
                if (lowCount == 0 || lowCount == count) continue;
                double low = sum / lowCount, high = (total - sum) / (count - lowCount);
                double variance = (double)lowCount * (count - lowCount) * (low - high) * (low - high);
                if (variance > bestVariance) { bestVariance = variance; cut = i; contrast = high - low; }
            }
            if (contrast < 35) throw new InvalidOperationException("Недостаточный контраст. Используйте тёмную цифру на белой бумаге.");

            // Keep the largest 8-connected ink component away from the border.
            bool[] visited = new bool[count];
            int[] queue = new int[count];
            Component best = null;
            var components = new List<Component>();
            for (int start = 0; start < count; start++)
            {
                if (visited[start] || gray[start] > cut) continue;
                int head = 0, tail = 0, minY = side, maxY = 0, minX = side, maxX = 0;
                bool border = false;
                visited[start] = true; queue[tail++] = start;
                while (head < tail)
                {
                    int p = queue[head++], x = p % side, y = p / side;
                    if (x == 0 || y == 0 || x == side-1 || y == side-1) border = true;
                    minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                    minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx < 0 || ny < 0 || nx >= side || ny >= side) continue;
                            int next = ny * side + nx;
                            if (!visited[next] && gray[next] <= cut)
                            { visited[next] = true; queue[tail++] = next; }
                        }
                }
                if (!border && tail >= count * 0.00015 && tail <= count * 0.45)
                {
                    var component = new Component { Pixels = new int[tail], Left = minX,
                        Top = minY, Right = maxX, Bottom = maxY };
                    Array.Copy(queue, component.Pixels, tail);
                    components.Add(component);
                    if (tail >= count * 0.001 && maxY-minY >= side*0.15 &&
                        (best == null || tail > best.Pixels.Length)) best = component;
                }
            }
            if (best == null)
                throw new InvalidOperationException("Поместите одну цифру целиком внутрь зелёной рамки.");
            var result = new Bitmap(side, side, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(result)) g.Clear(Color.White);
            var bits = result.LockBits(new Rectangle(0, 0, side, side), ImageLockMode.ReadWrite,
                PixelFormat.Format32bppArgb);
            try
            {
                byte[] pixels = new byte[side * side * 4];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = 255;
                foreach (Component component in components)
                {
                    int gapX = Math.Max(0, Math.Max(best.Left-component.Right, component.Left-best.Right));
                    int gapY = Math.Max(0, Math.Max(best.Top-component.Bottom, component.Top-best.Bottom));
                    if (component != best && (component.Pixels.Length < best.Pixels.Length*0.025 ||
                        gapX > side*0.04 || gapY > side*0.04)) continue;
                    foreach (int p in component.Pixels)
                    { pixels[4*p] = 0; pixels[4*p+1] = 0; pixels[4*p+2] = 0; }
                }
                for (int y = 0; y < side; y++)
                    Marshal.Copy(pixels, y * side * 4, IntPtr.Add(bits.Scan0, y * bits.Stride), side * 4);
            }
            finally { result.UnlockBits(bits); }
            return result;
        }
    }
}
