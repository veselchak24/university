using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace NeuralNetwork1
{
    /// <summary>Стенд сбора и распознавания рукописных цифр с веб-камеры.</summary>
    public sealed class CameraStand : Form
    {
        private readonly ComboBox devices = new ComboBox(); // Список камер DirectShow.
        private readonly NumericUpDown digit = new NumericUpDown(); // Метка сохраняемого образа.
        private readonly NumericUpDown threshold = new NumericUpDown(); // Порог бинаризации.
        private readonly NumericUpDown epochs = new NumericUpDown(); // Число эпох обучения.
        private readonly PictureBox preview = new PictureBox(); // Последний кадр камеры.
        private readonly Label status = new Label(); // Результат и сообщения об ошибках.
        private readonly FlowLayoutPanel controls = new FlowLayoutPanel(); // Управление стендом.
        private readonly Timer timer = new Timer(); // Обновление изображения без очереди кадров.
        private readonly object frameLock = new object(); // Защита кадра между потоками.
        private Bitmap latest; // Копия кадра, принадлежащая стенду.
        private VideoCaptureDevice camera; // Активный источник видео.
        private FilterInfoCollection cameras; // Устройства соответствуют индексам списка.
        private DigitClassifier model; // Обе обученные сети.
        private int modelThreshold; // Порог, использованный при обучении.
        private bool training; // Закрытие формы ждёт завершения обучения.
        private readonly string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "University", "DigitSamples");

        /// <summary>Создаёт интерфейс и перечисляет доступные камеры.</summary>
        public CameraStand()
        {
            Text = "Рукописные цифры"; // Задаём заголовок окна.
            ClientSize = new Size(920, 680); // Оставляем место для кадра и управления.
            preview.Dock = DockStyle.Fill; // Кадр занимает свободную область.
            preview.SizeMode = PictureBoxSizeMode.Zoom; // Сохраняем пропорции кадра.
            preview.BackColor = Color.DimGray; // Отделяем свободные поля от изображения.
            controls.Dock = DockStyle.Top; // Панель располагается сверху.
            controls.Height = 105; // Предусматриваем несколько рядов кнопок.
            controls.AutoScroll = true; // Показываем прокрутку при нехватке места.
            controls.WrapContents = true; // Переносим элементы на следующую строку.
            devices.Width = 210; // Выделяем место для названия камеры.
            devices.DropDownStyle = ComboBoxStyle.DropDownList; // Разрешаем выбор устройства из списка.
            controls.Controls.Add(devices); // Размещаем список на панели.
            AddButton("Камера", ToggleCamera); // Кнопка переключает видеопоток.
            AddLabel("Цифра"); // Подпись обозначает метку кадра.
            digit.Maximum = 9; // Ограничиваем метку диапазоном цифр.
            digit.Width = 48; // Полю достаточно одной цифры.
            controls.Controls.Add(digit); // Добавляем выбор метки.
            AddButton("Сохранить кадр", SaveFrame); // Сохраняем изображение с выбранной меткой.
            AddLabel("Порог"); // Подписываем порог яркости.
            threshold.Minimum = 40; // Ограничиваем нижнюю границу настройки.
            threshold.Maximum = 240; // Оставляем диапазон для светлого фона.
            threshold.Value = 160; // Начинаем со среднего порога.
            threshold.Width = 60; // Выделяем место для числа.
            controls.Controls.Add(threshold); // Размещаем настройку порога.
            AddLabel("Эпохи"); // Подписываем длительность обучения.
            epochs.Minimum = 1; // Требуем хотя бы одну эпоху.
            epochs.Maximum = 500; // Ограничиваем длительность запуска.
            epochs.Value = 200; // Начальное число эпох для небольшого набора образцов.
            epochs.Width = 60; // Выделяем место для числа эпох.
            controls.Controls.Add(epochs); // Добавляем настройку обучения.
            AddButton("Обучить и проверить", TrainModels); // Запускаем обучение и проверку.
            AddButton("Распознать кадр", Recognize); // Вычисляем оценки текущего кадра.
            AddButton("Папка образцов", OpenFolder); // Открываем сохранённые изображения.
            status.Dock = DockStyle.Bottom; // Сообщения отображаются снизу.
            status.Height = 65; // Оставляем место для результатов двух сетей.
            status.Text = "Выберите камеру. Сохраните несколько независимых кадров каждой цифры."; // Подсказываем первый шаг.
            Controls.Add(preview); // Добавляем область кадра.
            Controls.Add(status); // Добавляем область сообщений.
            Controls.Add(controls); // Добавляем панель управления.
            try
            {
                cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice); // Запрашиваем устройства DirectShow.
                foreach (FilterInfo device in cameras) devices.Items.Add(device.Name); // Показываем названия устройств.
                if (devices.Items.Count > 0) devices.SelectedIndex = 0; // Выбираем первое доступное устройство.
                else status.Text = "Камеры не найдены."; // Сообщаем об отсутствии устройств.
            }
            catch (Exception ex) { status.Text = "Ошибка поиска камер: " + ex.Message; }
            timer.Interval = 100; // Обновляем просмотр десять раз в секунду.
            timer.Tick += (s, e) => UpdatePreview(); // Переносим кадр в интерфейс.
            timer.Start(); // Запускаем обновление интерфейса.
            FormClosing += (s, e) => { if (training) e.Cancel = true; }; // Ждём окончания обучения перед закрытием.
            FormClosed += (s, e) => { timer.Stop(); timer.Dispose(); CloseCamera(); }; // Освобождаем ресурсы.
        }

        // Добавляет кнопку с обработчиком действия.
        private void AddButton(string title, EventHandler action)
        {
            Button button = new Button { Text = title, AutoSize = true }; // Подгоняем размер под текст.
            button.Click += action; // Назначаем действие на нажатие.
            controls.Controls.Add(button); // Размещаем кнопку.
        }

        // Добавляет подпись к полю ввода.
        private void AddLabel(string title)
        {
            controls.Controls.Add(new Label { Text = title, AutoSize = true, Padding = new Padding(3, 7, 0, 0) }); // Выравниваем подпись.
        }

        // Запускает выбранную камеру или останавливает текущую.
        private void ToggleCamera(object sender, EventArgs e)
        {
            if (camera != null) { CloseCamera(); return; } // Повторное нажатие останавливает камеру.
            if (devices.SelectedIndex < 0 || cameras == null) { status.Text = "Камера не выбрана."; return; } // Проверяем выбор.
            try
            {
                camera = new VideoCaptureDevice(cameras[devices.SelectedIndex].MonikerString); // Открываем выбранное устройство.
                camera.NewFrame += ReceiveFrame; // Подписываемся на кадры.
                camera.Start(); // Запускаем захват.
                status.Text = "Камера запущена. Поместите одну тёмную цифру на светлом фоне."; // Подсказываем условия съёмки.
            }
            catch (Exception ex) { CloseCamera(); status.Text = "Ошибка камеры: " + ex.Message; } // Освобождаем устройство при ошибке.
        }

        // Копирует кадр до освобождения буфера видеоустройством.
        private void ReceiveFrame(object sender, NewFrameEventArgs e)
        {
            lock (frameLock) // Защищаем кадр от одновременного чтения.
            {
                if (latest != null) latest.Dispose(); // Освобождаем старую копию.
                latest = (Bitmap)e.Frame.Clone(); // Сохраняем собственную копию кадра.
            }
        }

        // Возвращает независимую копию кадра для интерфейса и обработки.
        private Bitmap CopyFrame()
        {
            lock (frameLock) return latest == null ? null : (Bitmap)latest.Clone(); // Копируем кадр под защитой блокировки.
        }

        // Показывает свежий кадр и освобождает предыдущий.
        private void UpdatePreview()
        {
            Bitmap next = CopyFrame(); // Получаем кадр для просмотра.
            if (next == null) return; // До запуска камеры показывать нечего.
            Image old = preview.Image; // Запоминаем прежнее изображение.
            preview.Image = next; // Показываем новый кадр.
            if (old != null) old.Dispose(); // Освобождаем прежнее изображение.
        }

        // Останавливает источник и освобождает изображения.
        private void CloseCamera()
        {
            if (camera != null)
            {
                camera.NewFrame -= ReceiveFrame; // Отключаем обработчик кадров.
                if (camera.IsRunning) { camera.SignalToStop(); camera.WaitForStop(); } // Дожидаемся остановки.
                camera = null; // Убираем ссылку на устройство.
            }
            lock (frameLock) { if (latest != null) latest.Dispose(); latest = null; } // Освобождаем последний кадр.
            if (preview.Image != null) { preview.Image.Dispose(); preview.Image = null; } // Очищаем просмотр.
        }

        // Сохраняет исходный кадр в папку выбранного класса.
        private void SaveFrame(object sender, EventArgs e)
        {
            using (Bitmap frame = CopyFrame()) // Берём независимую копию кадра.
            {
                if (frame == null) { status.Text = "Сначала запустите камеру."; return; } // Проверяем наличие кадра.
                try
                {
                    DigitFeatures.Extract(frame, (int)threshold.Value); // Проверяем наличие тёмных пикселей.
                    string dir = Path.Combine(folder, digit.Value.ToString()); // Выбираем папку класса.
                    Directory.CreateDirectory(dir); // Создаём папку при необходимости.
                    string name = DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff") + "_" + Guid.NewGuid().ToString("N") + ".png"; // Создаём уникальное имя.
                    frame.Save(Path.Combine(dir, name), System.Drawing.Imaging.ImageFormat.Png); // Сохраняем исходный кадр без потерь.
                    model = null; // После добавления данных требуется новое обучение.
                    status.Text = "Сохранён образ цифры " + digit.Value + ". Всего в классе: " + Directory.GetFiles(dir, "*.png").Length; // Показываем размер класса.
                }
                catch (Exception ex) { status.Text = "Ошибка сохранения: " + ex.Message; } // Показываем причину ошибки.
            }
        }

        // Загружает независимые обучающие и тестовые кадры, затем обучает обе сети.
        private async void TrainModels(object sender, EventArgs e)
        {
            int cut = (int)threshold.Value, count = (int)epochs.Value; // Фиксируем настройки для фоновой задачи.
            training = true; // Запрещаем закрывать форму во время обучения.
            controls.Enabled = false; // Защищаем настройки от изменений.
            try
            {
                var result = await Task.Run(() => // Выполняем вычисления вне потока интерфейса.
                {
                    var trainX = new List<double[]>(); // Храним обучающие признаки.
                    var trainY = new List<int>(); // Храним соответствующие метки.
                    var testX = new List<double[]>(); // Выделяем независимые тестовые кадры.
                    var testY = new List<int>(); // Храним тестовые метки.
                    for (int label = 0; label < 10; label++) // Загружаем каждый класс.
                    {
                        string dir = Path.Combine(folder, label.ToString()); // Находим папку цифры.
                        string[] files = Directory.Exists(dir) ? Directory.GetFiles(dir, "*.png").OrderBy(f => f).ToArray() : new string[0]; // Стабилизируем порядок.
                        if (files.Length < 2) throw new InvalidOperationException("Для каждой цифры нужны хотя бы два кадра. Проверьте " + label); // Проверяем объём класса.
                        for (int i = 0; i < files.Length; i++) // Обрабатываем исходные кадры.
                            using (Bitmap image = new Bitmap(files[i])) // Освобождаем файл после чтения.
                            {
                                if (i % 5 == 0) { testX.Add(DigitFeatures.Extract(image, cut)); testY.Add(label); } // Откладываем каждый пятый кадр по индексу.
                                else
                                    foreach (double angle in new[] { 0.0, -6.0, 6.0 }) // Увеличиваем обучающую выборку поворотами.
                                    {
                                        trainX.Add(DigitFeatures.Extract(image, cut, angle)); // Вычисляем признаки поворота.
                                        trainY.Add(label); // Сохраняем исходную метку.
                                    }
                            }
                    }
                    DigitClassifier trained = new DigitClassifier(); // Создаём пару классификаторов.
                    trained.Train(trainX.ToArray(), trainY.ToArray(), count, epoch =>
                    {
                        if (epoch % 5 == 0 || epoch == count) // Обновляем статус с ограниченной частотой.
                            BeginInvoke(new Action(() => status.Text = "Обучение, эпоха " + epoch + " из " + count)); // Передаём обновление в UI.
                    });
                    int own = 0, library = 0; // Считаем верные ответы обеих сетей.
                    for (int i = 0; i < testX.Count; i++) // Проверяем отложенные кадры.
                    {
                        double[][] predictions = trained.Predict(testX[i]); // Получаем оценки обеих сетей.
                        if (DigitClassifier.ClassOf(predictions[0]) == testY[i]) own++; // Считаем успехи своей сети.
                        if (DigitClassifier.ClassOf(predictions[1]) == testY[i]) library++; // Считаем успехи Accord.
                    }
                    return Tuple.Create(trained, own, library, testX.Count, trainX.Count); // Возвращаем модель и счётчики.
                });
                model = result.Item1; // Публикуем готовые сети в интерфейсе.
                modelThreshold = cut; // Применяем тот же порог при распознавании.
                status.Text = string.Format("Обучение завершено. Обучающих примеров с поворотами {0}. Тест {1}. Своя сеть {2:P1}, Accord {3:P1}.", // Показываем итоговую точность.
                    result.Item5, result.Item4, (double)result.Item2 / result.Item4, (double)result.Item3 / result.Item4);
            }
            catch (Exception ex) { status.Text = "Ошибка обучения: " + ex.Message; } // Показываем причину сбоя.
            finally { training = false; controls.Enabled = true; } // Возвращаем управление пользователю.
        }

        // Показывает классы и оценки обеих сетей для текущего кадра.
        private void Recognize(object sender, EventArgs e)
        {
            using (Bitmap frame = CopyFrame()) // Берём кадр для распознавания.
            {
                if (frame == null || model == null) { status.Text = "Нужны кадр и обученные сети."; return; } // Проверяем готовность.
                try
                {
                    double[][] outputs = model.Predict(DigitFeatures.Extract(frame, modelThreshold)); // Получаем оценки обеих сетей.
                    status.Text = "Своя сеть: " + Describe(outputs[0]) + Environment.NewLine + "Accord: " + Describe(outputs[1]); // Показываем лучшие классы.
                }
                catch (Exception ex) { status.Text = "Ошибка распознавания: " + ex.Message; } // Сообщаем об ошибке обработки.
            }
        }

        // Форматирует три наиболее высокие оценки.
        private static string Describe(double[] output)
        {
            return string.Join(", ", Enumerable.Range(0, output.Length).OrderByDescending(i => output[i])
                .Take(3).Select(i => i + " (" + output[i].ToString("F3") + ")")); // Округляем оценки трёх классов.
        }

        // Открывает папку сохранённых кадров в проводнике.
        private void OpenFolder(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(folder); // Создаём папку при первом открытии.
                System.Diagnostics.Process.Start("explorer.exe", "\"" + folder + "\""); // Открываем папку образцов.
            }
            catch (Exception ex) { status.Text = ex.Message; } // Показываем причину сбоя.
        }
    }
}
