namespace PoodleMinecraft.Model;

internal static class PoodleProportions
{
    internal const double Top = 10.85;
    internal const double HalfWidth = 6;
    internal const double MinZ = -10;
    internal const double MaxZ = 9.3;
    internal const double BodyCoreY = 5.4;

    internal const double CurlSize = 1.22;
    internal const double CurlSizeInBlocks = 10;
    internal const double NapSize = 0.66;
    internal const double NapSizeInBlocks = 5.5;

    internal static readonly ShapeUnion Fur = new(
        new Ellipsoid(new(0, 5.5, -1.2), new(2.35, 2.25, 2.6)),
        new Ellipsoid(new(0, 5.4, 2.4), new(2.2, 2.05, 2.4), 1.6),
        new TaperedCapsule(new(0, 5.9, -2.3), new(0, 7.4, -3.7), 1.75, 1.65, 1.0),
        new Ellipsoid(new(0, 8.1, -4.3), new(2.65, 2.6, 2.5), 0.7),
        new Ellipsoid(new(1.05, 7.0, -5.2), new(1.35, 1.25, 1.4), 0.7),
        new TaperedCapsule(new(1.5, 4.6, -2.3), new(1.64, 0.95, -2.5), 1.1, 0.96, 0.6),
        new Ellipsoid(new(1.64, 0.7, -2.85), new(1.08, 0.85, 1.3), 0.4),
        new TaperedCapsule(new(1.45, 4.7, 3.0), new(1.62, 2.6, 3.5), 1.42, 1.03, 0.7),
        new TaperedCapsule(new(1.62, 2.6, 3.5), new(1.64, 0.95, 3.7), 1.03, 0.94, 0.5),
        new Ellipsoid(new(1.64, 0.7, 3.4), new(1.08, 0.85, 1.3), 0.4),
        new TaperedCapsule(new(0, 6.5, 4.0), new(0, 7.6, 5.4), 0.85, 0.78, 0.8),
        new TaperedCapsule(new(0, 7.6, 5.4), new(0, 8.8, 6.1), 0.78, 0.64, 0.3),
        new TaperedCapsule(new(0, 8.8, 6.1), new(0, 9.9, 6.15), 0.64, 0.42, 0.3));

    internal static readonly Ellipsoid Ear = new(new(3.08, 6.6, -3.8), new(0.74, 2.4, 1.3), 0, -0.15);

    internal static readonly ShapeUnion Muzzle = new(
        new Ellipsoid(new(0, 7.15, -6.9), new(1.3, 1.0, 1.75)),
        new Ellipsoid(new(0.55, 6.9, -7.5), new(0.85, 0.78, 0.95), 0.4));

    internal static readonly Ellipsoid Jaw = new(new(0, 5.95, -6.6), new(0.95, 0.62, 1.5));

    internal static readonly Ellipsoid Nose = new(new(0, 7.62, -8.5), new(0.6, 0.45, 0.42));

    internal static readonly ShapeUnion Tongue = new(
        new Ellipsoid(new(0, 6.27, -7.5), new(0.37, 0.15, 0.76)),
        new Ellipsoid(new(0, 6.04, -8.1), new(0.35, 0.35, 0.17), 0.12));

    internal static readonly Ellipsoid Mouth = new(new(0, 6.32, -7.7), new(1.2, 0.17, 1.2));

    internal static readonly Sphere Eye = new(new(1.2, 8.15, -6.35), 0.47);
}
