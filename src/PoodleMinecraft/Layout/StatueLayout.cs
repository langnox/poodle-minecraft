namespace PoodleMinecraft.Layout;

internal sealed class StatueLayout(PoodleOptions options)
{
    internal const int GroundY = -64;
    internal const int BottomY = GroundY + 1;

    internal int TopY => BottomY + options.Height - 1;

    internal Position Spawn => new(0, BottomY, -2 * options.Height);
}
