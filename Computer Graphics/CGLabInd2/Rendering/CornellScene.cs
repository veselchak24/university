using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CGLabInd2;

internal sealed class CornellScene
{
    private readonly List<Primitive> _objects = [];
    private readonly List<(string Name, Vec3 Point, Vec3 Normal, Vec3 Color)> _walls = [];
    private readonly Vec3 _white = new(.73, .73, .69);
    private readonly Vec3 _red = new(.72, .12, .10);
    private readonly Vec3 _green = new(.12, .55, .17);

    public CornellScene() => Build();

    private void Build()
    {
        // Все шесть стен образуют замкнутую комнату; передняя стена за камерой.
        AddWall("Левая", new(-5, 0, 0), new(1, 0, 0), _red);
        AddWall("Правая", new(5, 0, 0), new(-1, 0, 0), _green);
        AddWall("Пол", new(0, -5, 0), new(0, 1, 0), _white);
        AddWall("Потолок", new(0, 5, 0), new(0, -1, 0), _white);
        AddWall("Задняя", new(0, 0, 5), new(0, 0, -1), _white);
        AddWall("Передняя", new(0, 0, -5), new(0, 0, 1), _white);

        _objects.Add(Primitive.Box(new(-1.35, -4.05, 1.2), .95, new(.8, .68, .43)));
        _objects.Add(Primitive.Box(new(2.2, -4.15, 3.35), .85, new(.35, .58, .82)));
        _objects.Add(Primitive.Sphere(new(1.0, -2.35, .35), .82, new(.85, .25, .16)));
        _objects.Add(Primitive.Sphere(new(-3.2, -2.45, 3.1), .58, new(.72, .76, .86)));
    }

    private void AddWall(string name, Vec3 point, Vec3 normal, Vec3 color) =>
        _walls.Add((name, point, normal, color));

    public BitmapSource Render(
        int width,
        int height,
        RenderSettings settings)
    {
        var pixels = new int[width * height];
        double aspect = (double)width / height;
        // Масштаб перспективной проекции: scale = tan(π / 4.5)
        double scale = Math.Tan(Math.PI / 4.5);
        Vec3 camera = new(0, 0, -3.6);
        Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++)
            {
                double screenX = (2 * (x + .5) / width - 1) * aspect * scale;
                double screenY = (1 - 2 * (y + .5) / height) * scale - .32;
                // Направление луча: D = V / |V|
                Vec3 direction = new Vec3(screenX, screenY, 1).Normalized();
                pixels[y * width + x] = Trace(new Ray(camera, direction), settings).ToArgb();
            }
        });

        BitmapSource bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32,
            null, pixels, width * sizeof(int));
        bitmap.Freeze();
        return bitmap;
    }

    private Vec3 Trace(Ray ray, RenderSettings settings, int depth = 0)
    {
        if (!FindHit(ray, out double distance, out Vec3 normal, out Vec3 baseColor,
                out string? wall, out bool isSphere))
            return new Vec3(.012, .016, .025);

        // Точка на луче: P = O + tD
        Vec3 point = ray.Origin + ray.Direction * distance;
        if (Vec3.Dot(normal, ray.Direction) > 0) normal = -normal;
        bool mirror = wall != null
            ? settings.MirrorWalls.Contains(wall)
            : isSphere ? settings.SphereMirror : settings.CubeMirror;
        bool glass = wall == null && (isSphere ? settings.SphereGlass : settings.CubeGlass);

        // Постоянная составляющая
        Vec3 color = baseColor * .09;
        color += Shade(point, normal, baseColor, new Vec3(0, 4.25, 1.7));
        if (settings.ExtraLightEnabled)
            color += Shade(point, normal, baseColor, settings.ExtraLight);

        if (mirror && depth < 3)
        {
            // Отражение луча: R = D - 2(D · N)N
            // Смещение начала луча: O' = P + 0.002N
            Ray reflectedRay = new(point + normal * .002, Vec3.Reflect(ray.Direction, normal).Normalized());
            // Смешивание цветов: C = (1 - a)C₁ + aC₂
            color = Vec3.Lerp(color, Trace(reflectedRay, settings, depth + 1), .78);
        }

        if (glass && depth < 3)
        {
            // Продолжение луча: O' = P + 0.004D
            Ray throughRay = new(point + ray.Direction * .004, ray.Direction);
            // Смешивание цветов: C = (1 - a)C₁ + aC₂
            color = Vec3.Lerp(color, Trace(throughRay, settings, depth + 1), .82);
        }

        return color;
    }

    private static Vec3 Shade(Vec3 point, Vec3 normal, Vec3 albedo, Vec3 light)
    {
        // Направление к свету: L = (S - P) / |S - P|
        Vec3 toLight = light - point;
        double distance = toLight.Length;
        Vec3 direction = toLight / distance;
        // Диффузное освещение Ламберта: I = max(0, N · L)
        double diffuse = Math.Max(0, Vec3.Dot(normal, direction));
        // Затухание света: A = 1 / (1 + 0.045d²)
        double attenuation = 1 / (1 + .045 * distance * distance);
        // Цвет при освещении: C = C₀ · (0.12 + 0.95IA)
        return albedo * (.12 + .95 * diffuse * attenuation);
    }

    private bool FindHit(Ray ray, out double closestDistance, out Vec3 normal, out Vec3 color,
        out string? wall, out bool isSphere)
    {
        closestDistance = double.PositiveInfinity;
        normal = default;
        color = default;
        wall = null;
        isSphere = false;

        foreach (Primitive item in _objects)
        {
            if (item.Intersect(ray, out double distance, out Vec3 hitNormal) && distance < closestDistance)
            {
                closestDistance = distance;
                normal = hitNormal;
                color = item.Color;
                isSphere = item.IsSphere;
            }
        }

        foreach (var (Name, Point, Normal, Color) in _walls)
        {
            // Пересечение луча с плоскостью: t = ((Q - O) · N) / (D · N)
            double denominator = Vec3.Dot(ray.Direction, Normal);
            if (Math.Abs(denominator) < 1e-9) continue;

            double distance = Vec3.Dot(Point - ray.Origin, Normal) / denominator;
            if (distance < .001 || distance >= closestDistance) continue;

            Vec3 point = ray.Origin + ray.Direction * distance;
            if (!IsInsideWall(Name, point)) continue;

            closestDistance = distance;
            normal = Normal;
            color = Color;
            wall = Name;
            isSphere = false;
        }

        return double.IsFinite(closestDistance);
    }

    private static bool IsInsideWall(string name, Vec3 point) => name switch
    {
        "Левая" or "Правая" => Math.Abs(point.Y) <= 5 && Math.Abs(point.Z) <= 5,
        "Пол" or "Потолок" => Math.Abs(point.X) <= 5 && Math.Abs(point.Z) <= 5,
        _ => Math.Abs(point.X) <= 5 && Math.Abs(point.Y) <= 5
    };
}
