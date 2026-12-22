namespace PoodleMinecraft.Model;

internal readonly record struct Point(double X, double Y, double Z)
{
    internal Point Mirrored() => this with { X = Math.Abs(X) };

    internal Point Offset(double x = 0, double y = 0, double z = 0) => new(X + x, Y + y, Z + z);
}
