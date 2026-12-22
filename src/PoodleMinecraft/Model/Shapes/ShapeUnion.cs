namespace PoodleMinecraft.Model.Shapes;

internal sealed class ShapeUnion(params Shape[] shapes)
{
    internal double Distance(Point point)
    {
        var distance = shapes[0].Distance(point);

        for (var i = 1; i < shapes.Length; i++)
        {
            distance = Smoothing.SmoothMin(distance, shapes[i].Distance(point), shapes[i].BlendRadius);
        }

        return distance;
    }
}
