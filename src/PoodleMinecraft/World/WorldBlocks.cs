namespace PoodleMinecraft.World;

internal sealed class WorldBlocks
{
    internal Dictionary<Position, Block> Placed { get; } = [];

    internal void Set(Position position, Block block) => Placed[position] = block;

    internal void Fill(Position from, Position to, Block block)
    {
        for (var x = Math.Min(from.X, to.X); x <= Math.Max(from.X, to.X); x++)
        {
            for (var y = Math.Min(from.Y, to.Y); y <= Math.Max(from.Y, to.Y); y++)
            {
                for (var z = Math.Min(from.Z, to.Z); z <= Math.Max(from.Z, to.Z); z++)
                {
                    Set(new Position(x, y, z), block);
                }
            }
        }
    }
}
