namespace PoodleMinecraft.Model.Shapes;

internal sealed class TaperedCapsule(Point start, Point end, double startRadius, double endRadius, double blendRadius) : Shape(blendRadius)
{
    private readonly double axisX = end.X - start.X;
    private readonly double axisY = end.Y - start.Y;
    private readonly double axisZ = end.Z - start.Z;

    internal override double Distance(Point point)
    {
        var offsetX = point.X - start.X;
        var offsetY = point.Y - start.Y;
        var offsetZ = point.Z - start.Z;
        var along = Smoothing.Clamp((offsetX * axisX + offsetY * axisY + offsetZ * axisZ) / (axisX * axisX + axisY * axisY + axisZ * axisZ));
        var awayX = offsetX - along * axisX;
        var awayY = offsetY - along * axisY;
        var awayZ = offsetZ - along * axisZ;

        return Math.Sqrt(awayX * awayX + awayY * awayY + awayZ * awayZ) - (startRadius + (endRadius - startRadius) * along);
    }
}
