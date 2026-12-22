namespace PoodleMinecraft.World;

internal sealed class WorldBlocks
{
    internal Dictionary<Position, Block> Placed { get; } = [];

    internal Dictionary<(int X, int Z), byte> Biomes { get; } = [];

    internal void Set(Position position, Block block) => Placed[position] = block;
}
