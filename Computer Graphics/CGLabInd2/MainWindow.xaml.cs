using System.Windows;

namespace CGLabInd2;

public partial class MainWindow : Window
{
    private readonly CornellScene _scene = new();
    private bool _rendering;
    private bool _needsRender;
    private bool _closing;

    public MainWindow() => InitializeComponent();

    private void Controls_Changed(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded || _closing) return;
        _needsRender = true;
        if (!_rendering) _ = RenderSceneAsync();
    }

    private RenderSettings ReadSettings() => new(
        CubeMirror.IsChecked == true,
        SphereMirror.IsChecked == true,
        CubeGlass.IsChecked == true,
        SphereGlass.IsChecked == true,
        ExtraLightEnabled.IsChecked == true,
        new Vec3(LightXSlider.Value, LightYSlider.Value, LightZSlider.Value),
        WallOptions.Children.OfType<System.Windows.Controls.CheckBox>()
            .Where(box => box.IsChecked == true)
            .Select(box => (string)box.Content)
            .ToHashSet());

    private async Task RenderSceneAsync()
    {
        _rendering = true;
        try
        {
            const int width = 400, height = 300;
            while (_needsRender && !_closing)
            {
                _needsRender = false;
                RenderSettings settings = ReadSettings();
                StatusText.Text = "Рендер…";
                var bitmap = await Task.Run(() => _scene.Render(width, height, settings));
                if (!_closing && !_needsRender)
                {
                    RenderImage.Source = bitmap;
                    StatusText.Text = $"Рендер: {width} × {height}";
                }
            }
        }
        catch (Exception exception)
        {
            if (!_closing) StatusText.Text = "Ошибка рендера: " + exception.Message;
        }
        finally
        {
            _rendering = false;
        }
    }

    private void Window_Closed(object? sender, EventArgs e) => _closing = true;
}

