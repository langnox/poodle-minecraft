namespace PoodleMinecraft.Model;

internal sealed class PoodleSurface
{
    private const double SnoutBlendRadius = 0.35;
    private const double EarBlendRadius = 0.6;

    private readonly CurlField curls;
    private readonly CurlField nap;

    internal PoodleSurface(double scale)
    {
        curls = new CurlField(
            point => Coat(point.Mirrored()).Fur,
            Math.Max(PoodleProportions.CurlSize, PoodleProportions.CurlSizeInBlocks / scale),
            point => Snout(point.Mirrored()) > -0.1);

        nap = new CurlField(
            point => Smoothing.SmoothMin(Coat(point.Mirrored()).Fur, Snout(point.Mirrored()), SnoutBlendRadius),
            Math.Max(PoodleProportions.NapSize, PoodleProportions.NapSizeInBlocks / scale),
            point => Snout(point.Mirrored()) < 0.3);
    }

    internal static double Base(Point point)
    {
        var mirrored = point.Mirrored();
        var distance = Math.Min(Coat(mirrored).Fur, PoodleProportions.Muzzle.Distance(mirrored));
        distance = Math.Min(distance, PoodleProportions.Jaw.Distance(mirrored));
        distance = Math.Min(distance, PoodleProportions.Nose.Distance(mirrored));
        return Math.Min(distance, PoodleProportions.Tongue.Distance(mirrored));
    }

    internal SurfaceSample Sample(Point point)
    {
        var mirrored = point.Mirrored();
        var eye = PoodleProportions.Eye.DistanceFromCenter(mirrored);

        if (eye < PoodleProportions.Eye.Radius)
        {
            return new(eye - PoodleProportions.Eye.Radius, Part.Eye, 0);
        }

        if (PoodleProportions.Nose.Distance(mirrored) < 0)
        {
            return new(-0.01, Part.Nose, 0);
        }

        if (PoodleProportions.Tongue.Distance(mirrored) < 0)
        {
            return new(-0.01, Part.Tongue, 0);
        }

        var (fur, groove) = Coat(mirrored);
        var smooth = Snout(mirrored);
        var mouth = PoodleProportions.Mouth.Distance(mirrored);
        var plain = Smoothing.SmoothMin(fur, smooth, SnoutBlendRadius);

        if (plain > 0.6 || plain < -0.6)
        {
            return new(plain, Part.Coat, 1);
        }

        var nearSnout = Smoothing.Ease((0.45 - smooth) / 0.4);
        double shade = 0;

        if (nearSnout < 1)
        {
            shade += (1 - nearSnout) * curls.ShadeAt(point);
        }

        if (nearSnout > 0)
        {
            shade += nearSnout * nap.ShadeAt(point);
        }

        var calm = Smoothing.Ease((eye - 0.48) / 0.5);
        var tip = point.Z > 3 ? 1 - 0.65 * Smoothing.Ease((point.Y - 8.4) / 1.2) : 1;
        var distance = plain - calm * tip * (0.42 - 0.24 * nearSnout) * (shade - 0.4) + (1 - calm) * 0.06;

        return new(distance, mouth < 0.07 && smooth < fur ? Part.Mouth : Part.Coat, shade * (1 - 0.9 * groove));
    }

    private static (double Fur, double Groove) Coat(Point mirrored)
    {
        var body = PoodleProportions.Fur.Distance(mirrored);
        var ear = PoodleProportions.Ear.Distance(mirrored);
        var top = Smoothing.Ease((mirrored.Y - 7.7) / 1.1);
        var overlap = Math.Max(0, EarBlendRadius - Math.Abs(body - ear)) / EarBlendRadius;

        return (Math.Min(body, ear) + overlap * overlap * (0.46 - 0.61 * top), Smoothing.Ease(overlap * 1.8) * (1 - top));
    }

    private static double Snout(Point mirrored) => Math.Max(
        Math.Min(PoodleProportions.Muzzle.Distance(mirrored), PoodleProportions.Jaw.Distance(mirrored)),
        -PoodleProportions.Mouth.Distance(mirrored));
}
