namespace CGLabInd2;

/// <summary>Луч с начальной точкой и нормализованным направлением.</summary>
internal readonly record struct Ray(
    Vec3 Origin,
    Vec3 Direction);
