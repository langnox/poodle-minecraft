namespace PoodleMinecraft.Model.Shapes;

internal readonly record struct Sphere(Point Center, double Radius)
{
    internal double DistanceFromCenter(Point point)
    {
        var offsetX = point.X - Center.X;
        var offsetY = point.Y - Center.Y;
        var offsetZ = point.Z - Center.Z;

        return Math.Sqrt(offsetX * offsetX + offsetY * offsetY + offsetZ * offsetZ);
    }
}
