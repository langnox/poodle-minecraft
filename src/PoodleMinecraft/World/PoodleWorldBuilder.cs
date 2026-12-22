namespace PoodleMinecraft.World;

internal sealed class PoodleWorldBuilder(PoodleOptions options)
{
    internal StatueLayout Layout { get; } = new(options);

    internal WorldBlocks Build()
    {
        var world = new WorldBlocks();

        BuildStatue(world);
        TerrainBuilder.Build(world, Layout);
        PlantBuilder.Build(world, Layout);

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
                        world.Set(new Position(Layout.CenterX - (z + statue.OriginZ) - 1, y + StatueLayout.BottomY, Layout.CenterZ + x + statue.OriginX), Blocks.For(material));
                    }
                }
            }
        }
    }
}
