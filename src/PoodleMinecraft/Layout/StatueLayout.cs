namespace PoodleMinecraft.Layout;

internal sealed class StatueLayout(PoodleOptions options)
{
    internal const long Seed = -9064248564846633886;
    internal const int BedrockY = -64;
    internal const int GroundY = 66;
    internal const int BottomY = GroundY + 1;
    internal const int SlopeWidth = 16;

    private const int OnTheSurface = 32767;
    private const int PadMargin = 8;
    private const int ViewingDistance = 36;
    private const int PadNorthEdge = -960;
    private const int PadEastEdge = 1039;

    internal int CenterX => PadEastEdge - PadMargin - ViewingDistance - BlocksInFront + 1;

    internal int CenterZ => PadNorthEdge + PadMargin + BlocksBeside;

    internal int TopY => BottomY + options.Height - 1;

    internal Position Spawn => new(CenterX + BlocksInFront + ViewingDistance, OnTheSurface, CenterZ);

    internal Area Pad => new(CenterX - BlocksBehind - PadMargin, PadNorthEdge, PadEastEdge, CenterZ + BlocksBeside + PadMargin - 1);

    internal Area Terrain => Pad.Expand(SlopeWidth).ToWholeChunks();

    private int BlocksInFront => ScaledFrom48(40);

    private int BlocksBehind => ScaledFrom48(30);

    private int BlocksBeside => ScaledFrom48(18);

    private int ScaledFrom48(int blocks) => (blocks * options.Height + 47) / 48;
}
