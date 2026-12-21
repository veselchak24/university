using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private WriteableBitmap _bitmap;
        private WriteableBitmap _patternBitmap;
        private bool _isDrawing = false;
        private Point _lastMousePos;
        private Point? _lineStartPoint = null;
        private readonly Point?[] _triangleVertices = new Point?[3];
        private readonly Color[] _triangleColors = new Color[3];
        private int _triangleVertexCount;
        private static readonly Color[] VertexColorPalette = { Colors.Red, Colors.Lime, Colors.Blue, Colors.Yellow };

        public MainWindow()
        {
            InitializeComponent();

            int width = 800;
            int height = 600;
            _bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            CanvasImage.Source = _bitmap;

            ClearCanvas();
        }

        private void ClearCanvas()
        {
            _triangleVertexCount = 0;
            Array.Clear(_triangleVertices);
            TriangleStatus.Text = "Холст очищен. Для градиентного треугольника укажите первую вершину.";
            _bitmap.Lock(); // Блокируем ОДИН раз на всю операцию
            try
            {
                for (int y = 0; y < _bitmap.PixelHeight; y++)
                {
                    for (int x = 0; x < _bitmap.PixelWidth; x++)
                    {
                        GraphicsAlgorithms.SetPixelFast(_bitmap, x, y, Colors.White);
                    }
                }
                _bitmap.AddDirtyRect(new Int32Rect(0, 0, _bitmap.PixelWidth, _bitmap.PixelHeight));
            }
            finally
            {
                _bitmap.Unlock(); // Гарантированно разблокируем даже при ошибке
            }
        }

        private void ClearCanvas_Click(object sender, RoutedEventArgs e) => ClearCanvas();

        private void LoadPattern_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(openFileDialog.FileName);
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.EndInit();

                    _patternBitmap = new WriteableBitmap(bitmapImage);
                    PatternStatus.Text = $"Загружен: {Path.GetFileName(openFileDialog.FileName)}\nРазмер: {_patternBitmap.PixelWidth}x{_patternBitmap.PixelHeight}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                }
            }
        }

        private void CanvasImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(CanvasImage);
            int x = (int)pos.X;
            int y = (int)pos.Y;

            if (ModeDraw.IsChecked == true)
            {
                _isDrawing = true;
                _lastMousePos = pos;

                _bitmap.Lock();
                try
                {
                    GraphicsAlgorithms.SetPixelFast(_bitmap, x, y, Colors.Black);
                    _bitmap.AddDirtyRect(new Int32Rect(x, y, 1, 1));
                }
                finally { _bitmap.Unlock(); }
            }
            else if (ModeFillColor.IsChecked == true)
            {
                Color fillColor = Colors.LightGreen;
                // Внутри этого метода уже есть правильная блокировка
                GraphicsAlgorithms.FloodFillSpanColor(_bitmap, x, y, fillColor);
            }
            else if (ModeFillPattern.IsChecked == true)
            {
                if (_patternBitmap == null)
                {
                    MessageBox.Show("Сначала загрузите рисунок для заливки!");
                    return;
                }
                Cursor = Cursors.Wait;

                try
                {
                    GraphicsAlgorithms.FloodFillSpanPattern(_bitmap, x, y, _patternBitmap);
                }
                finally
                {
                    Cursor = Cursors.Arrow;
                }
            }
            else if (ModeGradientTriangle.IsChecked == true)
            {
                if (_triangleVertexCount == 0)
                {
                    Array.Clear(_triangleVertices);
                    CreateRandomTriangleColors();
                }

                // Точка клика соответствует центру пикселя, который будет окрашен цветом вершины.
                _triangleVertices[_triangleVertexCount] = new Point(x + 0.5, y + 0.5);
                _triangleVertexCount++;

                if (_triangleVertexCount < 3)
                {
                    TriangleStatus.Text = $"Выбрана вершина {_triangleVertexCount}/3, цвет RGB({_triangleColors[_triangleVertexCount - 1].R}, {_triangleColors[_triangleVertexCount - 1].G}, {_triangleColors[_triangleVertexCount - 1].B}). Укажите вершину {_triangleVertexCount + 1}/3.";
                    return;
                }

                GraphicsAlgorithms.DrawGradientTriangle(
                    _bitmap,
                    _triangleVertices[0]!.Value, _triangleColors[0],
                    _triangleVertices[1]!.Value, _triangleColors[1],
                    _triangleVertices[2]!.Value, _triangleColors[2]);
                _triangleVertexCount = 0;
                Array.Clear(_triangleVertices);
                TriangleStatus.Text = $"Треугольник построен. Цвета вершин: {FormatColor(_triangleColors[0])}, {FormatColor(_triangleColors[1])}, {FormatColor(_triangleColors[2])}. Можно указать следующие вершины.";
            }
            else if (ModeTraceBoundary.IsChecked == true)
            {
                // Ищем границу чёрного цвета,
                // начиная с точки, по которой кликнул пользователь
                var boundary = GraphicsAlgorithms.TraceBoundary(
                    _bitmap,
                    x,
                    y,
                    Colors.Black);

                // Если граница не найдена
                if (boundary.Count == 0)
                {
                    MessageBox.Show(
                        "Граница не найдена. Кликните по чёрной границе области.");
                    return;
                }

                // Для контроля прорисовываем найденную границу
                // поверх исходного изображения красным цветом
                _bitmap.Lock();

                try
                {
                    foreach (Point point in boundary)
                    {
                        GraphicsAlgorithms.SetPixelFast(
                            _bitmap,
                            (int)point.X,
                            (int)point.Y,
                            Colors.Red);
                    }

                    // Обновляем изображение
                    _bitmap.AddDirtyRect(
                        new Int32Rect(
                            0,
                            0,
                            _bitmap.PixelWidth,
                            _bitmap.PixelHeight));
                }
                finally
                {
                    _bitmap.Unlock();
                }

                MessageBox.Show(
                    $"Граница найдена. Количество точек: {boundary.Count}");
            }

            else if (ModeBresenham.IsChecked == true)
            {
                // Если это первый клик — запоминаем начальную точку
                if (_lineStartPoint == null)
                {
                    _lineStartPoint = new Point(x, y);

                    MessageBox.Show(
                        "Начальная точка выбрана. Теперь выберите конечную точку.");
                }
                else
                {
                    // Второй клик — это конечная точка
                    Point start = _lineStartPoint.Value;

                    int x0 = (int)start.X;
                    int y0 = (int)start.Y;

                    int x1 = x;
                    int y1 = y;

                    // Рисуем отрезок алгоритмом Брезенхема
                    GraphicsAlgorithms.DrawLineBresenham(
                        _bitmap,
                        x0,
                        y0,
                        x1,
                        y1,
                        Colors.Black);

                    // Сбрасываем первую точку,
                    // чтобы можно было нарисовать новый отрезок
                    _lineStartPoint = null;
                }
            }

            else if (ModeWu.IsChecked == true)
            {
                // Первый клик — запоминаем начало отрезка
                if (_lineStartPoint == null)
                {
                    _lineStartPoint = new Point(x, y);

                    MessageBox.Show(
                        "Начальная точка выбрана. Теперь выберите конечную точку.");
                }
                else
                {
                    // Второй клик — конечная точка
                    Point start = _lineStartPoint.Value;

                    int x0 = (int)start.X;
                    int y0 = (int)start.Y;

                    int x1 = x;
                    int y1 = y;

                    // Рисуем отрезок алгоритмом Ву
                    GraphicsAlgorithms.DrawLineWu(
                        _bitmap,
                        x0,
                        y0,
                        x1,
                        y1,
                        Colors.Black);

                    // Сбрасываем первую точку
                    _lineStartPoint = null;
                }
            }
        }

        private void CreateRandomTriangleColors()
        {
            // Перемешиваем контрастную палитру и берём три разных цвета.
            Color[] shuffledColors = (Color[])VertexColorPalette.Clone();
            for (int i = shuffledColors.Length - 1; i > 0; i--)
            {
                int swapIndex = Random.Shared.Next(i + 1);
                (shuffledColors[i], shuffledColors[swapIndex]) = (shuffledColors[swapIndex], shuffledColors[i]);
            }

            Array.Copy(shuffledColors, _triangleColors, _triangleColors.Length);
        }

        private static string FormatColor(Color color) => $"RGB({color.R}, {color.G}, {color.B})";

        private void CanvasImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDrawing && ModeDraw.IsChecked == true)
            {
                Point pos = e.GetPosition(CanvasImage);
                int x = (int)pos.X;
                int y = (int)pos.Y;
                int lastX = (int)_lastMousePos.X;
                int lastY = (int)_lastMousePos.Y;

                int minX = Math.Min(lastX, x);
                int minY = Math.Min(lastY, y);
                int maxX = Math.Max(lastX, x);
                int maxY = Math.Max(lastY, y);

                _bitmap.Lock();
                try
                {
                    DrawLineSimpleFast(lastX, lastY, x, y, Colors.Black);
                    _bitmap.AddDirtyRect(new Int32Rect(minX, minY, maxX - minX + 1, maxY - minY + 1));
                }
                finally
                {
                    _bitmap.Unlock();
                }

                _lastMousePos = pos;
            }
        }

        private void CanvasImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDrawing = false;
        }

        // Быстрая временная реализация для рисования мышью (без внутренних блокировок)
        private void DrawLineSimpleFast(int x0, int y0, int x1, int y1, Color color)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                GraphicsAlgorithms.SetPixelFast(_bitmap, x0, y0, color);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }
    }
}
