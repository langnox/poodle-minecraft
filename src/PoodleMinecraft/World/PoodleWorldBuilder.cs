namespace PoodleMinecraft.World;

internal sealed class PoodleWorldBuilder(PoodleOptions options)
{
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
        var statue = PoodleModelBuilder.Build(options).Hollow;

        for (var x = 0; x < statue.Size.Width; x++)
        {
            for (var y = 0; y < statue.Size.Height; y++)
            {
                for (var z = 0; z < statue.Size.Length; z++)
                {
                    if (statue[x, y, z] is not Material.Air and var material)
                    {
                        world.Set(new Position(x + statue.OriginX, y + StatueLayout.BottomY, z + statue.OriginZ), Blocks.For(material));
                    }
                }
            }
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
}
