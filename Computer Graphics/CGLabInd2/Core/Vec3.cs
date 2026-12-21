namespace CGLabInd2;

internal readonly record struct Vec3(double X, double Y, double Z)
{
    // Сложение векторов: A + B = (Ax + Bx, Ay + By, Az + Bz)
    public static Vec3 operator +(Vec3 a, Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    // Вычитание векторов: A - B = (Ax - Bx, Ay - By, Az - Bz)
    public static Vec3 operator -(Vec3 a, Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    // Противоположный вектор: -A = (-Ax, -Ay, -Az)
    public static Vec3 operator -(Vec3 a) => new(-a.X, -a.Y, -a.Z);
    // Умножение вектора на число: A · s = (Ax·s, Ay·s, Az·s)
    public static Vec3 operator *(Vec3 a, double s) => new(a.X * s, a.Y * s, a.Z * s);
    // Деление вектора на число: A / s = A · (1 / s)
    public static Vec3 operator /(Vec3 a, double s) => a * (1 / s);
    // Скалярное произведение: A · B = Ax·Bx + Ay·By + Az·Bz
    public static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    // Длина вектора: |A| = √(Ax² + Ay² + Az²)
    public double Length => Math.Sqrt(Dot(this, this));
    // Нормализация вектора: Â = A / |A|
    public Vec3 Normalized() => this / Length;
    // Отражение вектора: R = D - 2(D · N)N
    public static Vec3 Reflect(Vec3 direction, Vec3 normal) => direction - normal * (2 * Dot(direction, normal));
    // Линейная интерполяция: C = (1 - t)A + tB
    public static Vec3 Lerp(Vec3 a, Vec3 b, double amount) => a * (1 - amount) + b * amount;

    public int ToArgb()
    {
        // Преобразование цветового канала: c8 = floor(255 · clamp(c, 0, 1))
        static int Channel(double value) => (int)(255 * Math.Clamp(value, 0, 1));
        return unchecked((int)0xFF000000) | Channel(X) << 16 | Channel(Y) << 8 | Channel(Z);
    }
}
