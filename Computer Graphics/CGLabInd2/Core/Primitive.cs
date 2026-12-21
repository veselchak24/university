namespace CGLabInd2;

internal sealed class Primitive
{
    public required Vec3 Color { get; init; }
    public required Vec3 Center { get; init; }
    public double HalfSize { get; init; }
    public double Radius { get; init; }
    public bool IsSphere { get; init; }

    public static Primitive Box(Vec3 center, double halfSize, Vec3 color) =>
        new() { Center = center, HalfSize = halfSize, Color = color };

    public static Primitive Sphere(Vec3 center, double radius, Vec3 color) =>
        new() { Center = center, Radius = radius, IsSphere = true, Color = color };

    public bool Intersect(Ray ray, out double distance, out Vec3 normal)
    {
        if (IsSphere)
            return IntersectSphere(ray, out distance, out normal);

        return IntersectBox(ray, out distance, out normal);
    }

    private bool IntersectSphere(Ray ray, out double distance, out Vec3 normal)
    {
        // Пересечение луча со сферой: |O + tD - C|² = r²
        Vec3 offset = ray.Origin - Center;
        double b = Vec3.Dot(offset, ray.Direction);
        double c = Vec3.Dot(offset, offset) - Radius * Radius;
        // Дискриминант уравнения t² + 2bt + c = 0: Δ = b² - c
        double discriminant = b * b - c;

        if (discriminant < 0)
        {
            distance = 0;
            normal = default;
            return false;
        }

        // Корни уравнения пересечения: t = -b ± √Δ
        distance = -b - Math.Sqrt(discriminant);
        if (distance < 0.001)
            distance = -b + Math.Sqrt(discriminant);
        if (distance < 0.001)
        {
            normal = default;
            return false;
        }

        // Нормаль сферы: N = (P - C) / |P - C|
        normal = (ray.Origin + ray.Direction * distance - Center).Normalized();
        return true;
    }

    private bool IntersectBox(Ray ray, out double distance, out Vec3 normal)
    {
        double near = double.NegativeInfinity;
        double far = double.PositiveInfinity;
        Vec3 nearNormal = default;
        Vec3 farNormal = default;

        for (int axis = 0; axis < 3; axis++)
        {
            double origin = Component(ray.Origin, axis);
            double direction = Component(ray.Direction, axis);
            double center = Component(Center, axis);

            if (Math.Abs(direction) < 1e-9)
            {
                if (origin < center - HalfSize || origin > center + HalfSize)
                {
                    distance = 0;
                    normal = default;
                    return false;
                }
                continue;
            }

            // Пересечение луча с границами слоя: t = (граница - O) / D
            double first = (center - HalfSize - origin) / direction;
            double second = (center + HalfSize - origin) / direction;
            double firstSign = -1, secondSign = 1;
            if (first > second)
            {
                (first, second) = (second, first);
                (firstSign, secondSign) = (secondSign, firstSign);
            }

            Vec3 firstNormal = AxisVector(axis, firstSign);
            Vec3 secondNormal = AxisVector(axis, secondSign);
            // Пересечение интервалов: tNear = max(t1), tFar = min(t2)
            if (first > near) { near = first; nearNormal = firstNormal; }
            if (second < far) { far = second; farNormal = secondNormal; }
            if (near > far)
            {
                distance = 0;
                normal = default;
                return false;
            }
        }

        if (far < 0.001)
        {
            distance = 0;
            normal = default;
            return false;
        }

        if (near > 0.001) { distance = near; normal = nearNormal; }
        else { distance = far; normal = farNormal; }
        return true;
    }

    private static double Component(Vec3 value, int axis) =>
        axis == 0 ? value.X : axis == 1 ? value.Y : value.Z;

    private static Vec3 AxisVector(int axis, double sign) =>
        axis == 0 ? new Vec3(sign, 0, 0) : axis == 1 ? new Vec3(0, sign, 0) : new Vec3(0, 0, sign);
}
