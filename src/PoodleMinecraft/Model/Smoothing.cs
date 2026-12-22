namespace PoodleMinecraft.Model;

internal static class Smoothing
{
    internal static double Clamp(double value) => value < 0 ? 0 : value > 1 ? 1 : value;

    internal static double Ease(double value)
    {
        var clamped = Clamp(value);
        return clamped * clamped * (3 - 2 * clamped);
    }

    internal static double SmoothMin(double first, double second, double radius)
    {
        var overlap = radius - Math.Abs(first - second);
        var minimum = first < second ? first : second;
        return overlap > 0 ? minimum - overlap * overlap / (4 * radius) : minimum;
    }
}
