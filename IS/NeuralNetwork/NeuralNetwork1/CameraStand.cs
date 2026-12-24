using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace NeuralNetwork1
{
    public sealed class CameraStand : Form
    {
        private readonly ComboBox devices = new ComboBox();
        private readonly PictureBox preview = new PictureBox();
        private readonly Label status = new Label();
        private readonly Timer timer = new Timer();
        private readonly Button cameraButton = new Button { Text = "Камера", AutoSize = true };
        private readonly PictureBox processed = new PictureBox();
        private readonly Queue<int> recent = new Queue<int>();
        private readonly object frameLock = new object();
        private Bitmap latest;
        private VideoCaptureDevice camera;
        private FilterInfoCollection cameras;
        private DigitClassifier model;
        private DateTime lastRecognition = DateTime.MinValue;

        public CameraStand()
        {
            Text = "Рукописные цифры";
            ClientSize = new Size(920, 680);
            preview.Dock = DockStyle.Fill;
            preview.SizeMode = PictureBoxSizeMode.Zoom;
            preview.BackColor = Color.DimGray;
            preview.Paint += DrawRegion;
            var side = new Panel { Dock = DockStyle.Right, Width = 165 };
            side.Controls.Add(new Label { Text = "Вход сети", Dock = DockStyle.Top, Height = 25 });
            processed.Dock = DockStyle.Bottom;
            processed.Height = 160;
            processed.SizeMode = PictureBoxSizeMode.Zoom;
            processed.BackColor = Color.White;
            side.Controls.Add(processed);
            var controls = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50 };
            devices.Width = 250;
            devices.DropDownStyle = ComboBoxStyle.DropDownList;
            controls.Controls.Add(devices);
            cameraButton.Click += ToggleCamera;
            controls.Controls.Add(cameraButton);
            var recognizeButton = new Button { Text = "Распознать сейчас", AutoSize = true };
            recognizeButton.Click += (s, e) => Recognize(false);
            controls.Controls.Add(recognizeButton);
            var automatic = new CheckBox { Text = "Автораспознавание", Checked = true, AutoSize = true };
            controls.Controls.Add(automatic);
            status.Dock = DockStyle.Bottom;
            status.Height = 65;
            status.Text = "Запустите камеру. Поместите одну тёмную цифру на белой бумаге в зелёную рамку.";
            Controls.Add(preview);
            Controls.Add(side);
            Controls.Add(status);
            Controls.Add(controls);
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "digits.nn");
                model = DigitClassifier.Load(path);
            }
            catch (Exception ex) { status.Text = "Не удалось загрузить модель: " + ex.Message; }
            try
            {
                cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                foreach (FilterInfo device in cameras) devices.Items.Add(device.Name);
                if (devices.Items.Count > 0) devices.SelectedIndex = 0;
                else status.Text += Environment.NewLine + "Камеры не найдены.";
            }
            catch (Exception ex) { status.Text += Environment.NewLine + "Ошибка камеры: " + ex.Message; }
            timer.Interval = 100;
            timer.Tick += (s, e) =>
            {
                UpdatePreview();
                if (automatic.Checked && camera != null && model != null &&
                    DateTime.UtcNow - lastRecognition >= TimeSpan.FromMilliseconds(700))
                {
                    lastRecognition = DateTime.UtcNow;
                    Recognize();
                }
            };
            timer.Start();
            Shown += (s, e) => { if (devices.SelectedIndex >= 0) ToggleCamera(this, EventArgs.Empty); };
            FormClosed += (s, e) => { timer.Stop(); timer.Dispose(); CloseCamera(); };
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
                cameraButton.Text = "Остановить";
                status.Text = model == null ? "Модель не загружена. Проверьте папку Models." :
                    "Поместите одну цифру целиком в зелёную рамку.";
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

        private void DrawRegion(object sender, PaintEventArgs e)
        {
            if (preview.Image == null) return;
            Size size = preview.Image.Size;
            float scale = Math.Min((float)preview.ClientSize.Width / size.Width,
                                   (float)preview.ClientSize.Height / size.Height);
            float dx = (preview.ClientSize.Width - size.Width * scale) / 2;
            float dy = (preview.ClientSize.Height - size.Height * scale) / 2;
            Rectangle r = CameraDigitImage.Region(size);
            using (var pen = new Pen(Color.LimeGreen, 2))
                e.Graphics.DrawRectangle(pen, dx + r.X * scale, dy + r.Y * scale,
                    r.Width * scale, r.Height * scale);
        }

        private void Recognize(bool waitForStability = true)
        {
            if (model == null) { status.Text = "Модель не загружена. Проверьте папку Models."; return; }
            using (Bitmap frame = CopyFrame())
            {
                if (frame == null) { status.Text = "Сначала запустите камеру."; return; }
                try
                {
                    using (Bitmap digit = CameraDigitImage.Prepare(frame))
                    {
                        Image old = processed.Image;
                        processed.Image = new Bitmap(digit);
                        if (old != null) old.Dispose();
                        double[][] outputs = model.Predict(DigitFeatures.Extract(digit, 160));
                        int own = DigitClassifier.ClassOf(outputs[0]), accord = DigitClassifier.ClassOf(outputs[1]);
                        recent.Enqueue(own == accord ? own : -1);
                        while (recent.Count > 3) recent.Dequeue();
                        bool stable = own == accord && (!waitForStability ||
                            (recent.Count == 3 && recent.All(n => n == own)));
                        string result = stable ? "Результат: " + own : "Уточняется";
                        status.Text = string.Format("{0}    |    Своя сеть: {1} ({2:F3})    Accord: {3} ({4:F3})",
                            result, own, outputs[0][own], accord, outputs[1][accord]);
                    }
                }
                catch (Exception ex)
                {
                    recent.Clear();
                    if (processed.Image != null) { processed.Image.Dispose(); processed.Image = null; }
                    status.Text = ex.Message;
                }
            }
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
            if (processed.Image != null) { processed.Image.Dispose(); processed.Image = null; }
            recent.Clear();
            cameraButton.Text = "Камера";
        }
    }
}
