namespace PoodleMinecraft.Model.Shapes;

internal abstract class Shape(double blendRadius)
{
    internal double BlendRadius => blendRadius;

    internal abstract double Distance(Point point);
}
