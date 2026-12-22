namespace PoodleMinecraft.Layout;

internal sealed class StatueLayout(PoodleOptions options)
{
    internal const long Seed = -9064248564846633886;
    internal const int CenterX = 932;
    internal const int CenterZ = -898;
    internal const int BedrockY = -64;
    internal const int GroundY = 69;
    internal const int BottomY = GroundY + 1;

    private const int OnTheSurface = 32767;

    internal int TopY => BottomY + options.Height - 1;

    internal Position Spawn => new(CenterX, OnTheSurface, CenterZ - 2 * options.Height);
}
