namespace PoodleMinecraft.Model.Shapes;

internal sealed class Ellipsoid(Point center, Point radii, double blendRadius = 0, double lean = 0) : Shape(blendRadius)
{
    internal Point Center => center;

    internal override double Distance(Point point)
    {
        var offsetY = point.Y - center.Y;
        var offsetX = point.X - center.X - lean * offsetY;
        var offsetZ = point.Z - center.Z;
        var unitX = offsetX / radii.X;
        var unitY = offsetY / radii.Y;
        var unitZ = offsetZ / radii.Z;
        var gradientX = unitX / radii.X;
        var gradientY = unitY / radii.Y;
        var gradientZ = unitZ / radii.Z;
        var unitLength = Math.Sqrt(unitX * unitX + unitY * unitY + unitZ * unitZ);
        var gradientLength = Math.Sqrt(gradientX * gradientX + gradientY * gradientY + gradientZ * gradientZ);

        return gradientLength < 1e-9
            ? -Math.Min(Math.Min(radii.X, radii.Y), radii.Z)
            : unitLength * (unitLength - 1) / gradientLength;
    }
}
