namespace PoodleMinecraft.World;

internal sealed class PoodleWorldBuilder(PoodleOptions options)
{
    private const double WolfHeight = 11;

    private static readonly (double X, double Y, double Z, double Width, double Height, double Length, Block Block)[] WolfPuppy =
    [
        (-3, 4, -7, 6, 5, 5, Blocks.BlackWool),
        (-1.5, 4, -9, 3, 2, 2, Blocks.GrayWool),
        (-3, 9, -5, 2, 2, 1, Blocks.GrayWool),
        (1, 9, -5, 2, 2, 1, Blocks.GrayWool),
        (-3, 3, -4, 6, 4, 8, Blocks.BlackWool),
        (-2.5, 0, -4, 2, 3, 2, Blocks.BlackWool),
        (0.5, 0, -4, 2, 3, 2, Blocks.BlackWool),
        (-2.5, 0, 2, 2, 3, 2, Blocks.BlackWool),
        (0.5, 0, 2, 2, 3, 2, Blocks.BlackWool),
        (-1, 1, 4, 2, 5, 2, Blocks.BlackWool)
    ];

    internal StatueLayout Layout { get; } = new(options);

    internal WorldBlocks Build()
    {
        var world = new WorldBlocks();

        BuildStatue(world);
        BuildGround(world);

        return world;
    }

    private void BuildStatue(WorldBlocks world)
    {
        foreach (var box in WolfPuppy)
        {
            world.Fill(
                new Position(Scale(box.X), StatueLayout.BottomY + Scale(box.Y), Scale(box.Z)),
                new Position(Scale(box.X + box.Width) - 1, StatueLayout.BottomY + Scale(box.Y + box.Height) - 1, Scale(box.Z + box.Length) - 1),
                box.Block);
        }
    }

    private static void BuildGround(WorldBlocks world)
    {
        var chunks = world.Placed.Keys.Select(position => (X: position.X >> 4, Z: position.Z >> 4)).Distinct().ToList();

        foreach (var (x, z) in chunks)
        {
            world.Fill(
                new Position(x * 16, StatueLayout.GroundY, z * 16),
                new Position(x * 16 + 15, StatueLayout.GroundY, z * 16 + 15),
                Blocks.Ground);
        }
    }

    private int Scale(double pixels) => (int)Math.Floor(pixels * options.Height / WolfHeight + 0.5);
}
