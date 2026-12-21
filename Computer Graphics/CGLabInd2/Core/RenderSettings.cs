namespace CGLabInd2;

internal readonly record struct RenderSettings(
    bool CubeMirror,
    bool SphereMirror,
    bool CubeGlass,
    bool SphereGlass,
    bool ExtraLightEnabled,
    Vec3 ExtraLight,
    IReadOnlySet<string> MirrorWalls);
