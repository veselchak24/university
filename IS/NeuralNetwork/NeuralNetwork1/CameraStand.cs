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
    public sealed class CameraStand : Form
    {
        private readonly ComboBox devices = new ComboBox();
        private readonly NumericUpDown digit = new NumericUpDown();
        private readonly NumericUpDown threshold = new NumericUpDown();
        private readonly NumericUpDown epochs = new NumericUpDown();
        private readonly PictureBox preview = new PictureBox();
        private readonly Label status = new Label();
        private readonly FlowLayoutPanel controls = new FlowLayoutPanel();
        private readonly Timer timer = new Timer();
        private readonly object frameLock = new object();
        private Bitmap latest;
        private VideoCaptureDevice camera;
        private FilterInfoCollection cameras;
        private DigitClassifier model;
        private int modelThreshold;
        private bool training;
        private readonly string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "University", "DigitSamples");

        public CameraStand()
        {
            Text = "Рукописные цифры";
            ClientSize = new Size(920, 680);
            preview.Dock = DockStyle.Fill;
            preview.SizeMode = PictureBoxSizeMode.Zoom;
            preview.BackColor = Color.DimGray;
            controls.Dock = DockStyle.Top;
            controls.Height = 105;
            controls.AutoScroll = true;
            controls.WrapContents = true;
            devices.Width = 210;
            devices.DropDownStyle = ComboBoxStyle.DropDownList;
            controls.Controls.Add(devices);
            AddButton("Камера", ToggleCamera);
            AddLabel("Цифра");
            digit.Maximum = 9;
            digit.Width = 48;
            controls.Controls.Add(digit);
            AddButton("Сохранить кадр", SaveFrame);
            AddLabel("Порог");
            threshold.Minimum = 40;
            threshold.Maximum = 240;
            threshold.Value = 160;
            threshold.Width = 60;
            controls.Controls.Add(threshold);
            AddLabel("Эпохи");
            epochs.Minimum = 1;
            epochs.Maximum = 500;
            epochs.Value = 200;
            epochs.Width = 60;
            controls.Controls.Add(epochs);
            AddButton("Обучить и проверить", TrainModels);
            AddButton("Распознать кадр", Recognize);
            AddButton("Папка образцов", OpenFolder);
            status.Dock = DockStyle.Bottom;
            status.Height = 65;
            status.Text = "Выберите камеру. Сохраните несколько независимых кадров каждой цифры.";
            Controls.Add(preview);
            Controls.Add(status);
            Controls.Add(controls);
            try
            {
                cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                foreach (FilterInfo device in cameras) devices.Items.Add(device.Name);
                if (devices.Items.Count > 0) devices.SelectedIndex = 0;
                else status.Text = "Камеры не найдены.";
            }
            catch (Exception ex) { status.Text = "Ошибка поиска камер: " + ex.Message; }
            timer.Interval = 100;
            timer.Tick += (s, e) => UpdatePreview();
            timer.Start();
            FormClosing += (s, e) => { if (training) e.Cancel = true; };
            FormClosed += (s, e) => { timer.Stop(); timer.Dispose(); CloseCamera(); };
        }

        private void AddButton(string title, EventHandler action)
        {
            Button button = new Button { Text = title, AutoSize = true };
            button.Click += action;
            controls.Controls.Add(button);
        }

        private void AddLabel(string title)
        {
            controls.Controls.Add(new Label { Text = title, AutoSize = true, Padding = new Padding(3, 7, 0, 0) });
        }

        private void ToggleCamera(object sender, EventArgs e)
        {
            if (camera != null) { CloseCamera(); return; }
            if (devices.SelectedIndex < 0 || cameras == null) { status.Text = "Камера не выбрана."; return; }
            try
            {
                camera = new VideoCaptureDevice(cameras[devices.SelectedIndex].MonikerString);
                camera.NewFrame += ReceiveFrame;
                camera.Start();
                status.Text = "Камера запущена. Поместите одну тёмную цифру на светлом фоне.";
            }
            catch (Exception ex) { CloseCamera(); status.Text = "Ошибка камеры: " + ex.Message; }
        }

        private void ReceiveFrame(object sender, NewFrameEventArgs e)
        {
            lock (frameLock)
            {
                if (latest != null) latest.Dispose();
                latest = (Bitmap)e.Frame.Clone();
            }
        }

        private Bitmap CopyFrame()
        {
            lock (frameLock) return latest == null ? null : (Bitmap)latest.Clone();
        }

        private void UpdatePreview()
        {
            Bitmap next = CopyFrame();
            if (next == null) return;
            Image old = preview.Image;
            preview.Image = next;
            if (old != null) old.Dispose();
        }

        private void CloseCamera()
        {
            if (camera != null)
            {
                camera.NewFrame -= ReceiveFrame;
                if (camera.IsRunning) { camera.SignalToStop(); camera.WaitForStop(); }
                camera = null;
            }
            lock (frameLock) { if (latest != null) latest.Dispose(); latest = null; }
            if (preview.Image != null) { preview.Image.Dispose(); preview.Image = null; }
        }

        private void SaveFrame(object sender, EventArgs e)
        {
            using (Bitmap frame = CopyFrame())
            {
                if (frame == null) { status.Text = "Сначала запустите камеру."; return; }
                try
                {
                    DigitFeatures.Extract(frame, (int)threshold.Value);
                    string dir = Path.Combine(folder, digit.Value.ToString());
                    Directory.CreateDirectory(dir);
                    string name = DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff") + "_" + Guid.NewGuid().ToString("N") + ".png";
                    frame.Save(Path.Combine(dir, name), System.Drawing.Imaging.ImageFormat.Png);
                    model = null;
                    status.Text = "Сохранён образ цифры " + digit.Value + ". Всего в классе: " + Directory.GetFiles(dir, "*.png").Length;
                }
                catch (Exception ex) { status.Text = "Ошибка сохранения: " + ex.Message; }
            }
        }

        private async void TrainModels(object sender, EventArgs e)
        {
            int cut = (int)threshold.Value, count = (int)epochs.Value;
            training = true;
            controls.Enabled = false;
            try
            {
                var result = await Task.Run(() =>
                {
                    var trainX = new List<double[]>();
                    var trainY = new List<int>();
                    var testX = new List<double[]>();
                    var testY = new List<int>();
                    for (int label = 0; label < 10; label++)
                    {
                        string dir = Path.Combine(folder, label.ToString());
                        string[] files = Directory.Exists(dir) ? Directory.GetFiles(dir, "*.png").OrderBy(f => f).ToArray() : new string[0];
                        if (files.Length < 2) throw new InvalidOperationException("Для каждой цифры нужны хотя бы два кадра. Проверьте " + label);
                        for (int i = 0; i < files.Length; i++)
                            using (Bitmap image = new Bitmap(files[i]))
                            {
                                if (i % 5 == 0) { testX.Add(DigitFeatures.Extract(image, cut)); testY.Add(label); }
                                else
                                    foreach (double angle in new[] { 0.0, -6.0, 6.0 })
                                    {
                                        trainX.Add(DigitFeatures.Extract(image, cut, angle));
                                        trainY.Add(label);
                                    }
                            }
                    }
                    DigitClassifier trained = new DigitClassifier();
                    trained.Train(trainX.ToArray(), trainY.ToArray(), count, epoch =>
                    {
                        if (epoch % 5 == 0 || epoch == count)
                            BeginInvoke(new Action(() => status.Text = "Обучение, эпоха " + epoch + " из " + count));
                    });
                    int own = 0, library = 0;
                    for (int i = 0; i < testX.Count; i++)
                    {
                        double[][] predictions = trained.Predict(testX[i]);
                        if (DigitClassifier.ClassOf(predictions[0]) == testY[i]) own++;
                        if (DigitClassifier.ClassOf(predictions[1]) == testY[i]) library++;
                    }
                    return Tuple.Create(trained, own, library, testX.Count, trainX.Count);
                });
                model = result.Item1;
                modelThreshold = cut;
                status.Text = string.Format("Обучение завершено. Обучающих примеров с поворотами {0}. Тест {1}. Своя сеть {2:P1}, Accord {3:P1}.",
                    result.Item5, result.Item4, (double)result.Item2 / result.Item4, (double)result.Item3 / result.Item4);
            }
            catch (Exception ex) { status.Text = "Ошибка обучения: " + ex.Message; }
            finally { training = false; controls.Enabled = true; }
        }

        private void Recognize(object sender, EventArgs e)
        {
            using (Bitmap frame = CopyFrame())
            {
                if (frame == null || model == null) { status.Text = "Нужны кадр и обученные сети."; return; }
                try
                {
                    double[][] outputs = model.Predict(DigitFeatures.Extract(frame, modelThreshold));
                    status.Text = "Своя сеть: " + Describe(outputs[0]) + Environment.NewLine + "Accord: " + Describe(outputs[1]);
                }
                catch (Exception ex) { status.Text = "Ошибка распознавания: " + ex.Message; }
            }
        }

        private static string Describe(double[] output)
        {
            return string.Join(", ", Enumerable.Range(0, output.Length).OrderByDescending(i => output[i])
                .Take(3).Select(i => i + " (" + output[i].ToString("F3") + ")"));
        }

        private void OpenFolder(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(folder);
                System.Diagnostics.Process.Start("explorer.exe", "\"" + folder + "\"");
            }
            catch (Exception ex) { status.Text = ex.Message; }
        }
    }
}
