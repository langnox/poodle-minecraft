namespace PoodleMinecraft.Terrain;

internal static class TerrainBuilder
{
    internal const int WaterY = 62;

    private const int DirtDepth = 3;

    internal static void Build(WorldBlocks world, StatueLayout layout)
    {
        var area = layout.Terrain;

        for (var x = area.MinX; x <= area.MaxX; x++)
        {
            for (var z = area.MinZ; z <= area.MaxZ; z++)
            {
                var natural = Site.ColumnAt(x, z);
                var height = HeightAt(layout, x, z);

                BuildColumn(world, x, z, height, layout.Pad.DistanceTo(x, z) == 0 ? Blocks.Grass : SurfaceAt(natural, height));
                world.Biomes[(x, z)] = natural.Biome;
            }
        }
    }

    internal static int HeightAt(StatueLayout layout, int x, int z)
    {
        var natural = Site.ColumnAt(x, z).Height;
        var part = Math.Min(layout.Pad.DistanceTo(x, z) / StatueLayout.SlopeWidth, 1);
        var smooth = part * part * (3 - 2 * part);

        return (int)Math.Round(StatueLayout.GroundY + (natural - StatueLayout.GroundY) * smooth);
    }

    private static Block SurfaceAt(SiteColumn natural, int height) => (IsUnderWater(natural.Height), IsUnderWater(height)) switch
    {
        (true, false) => Blocks.Grass,
        (false, true) => Blocks.Dirt,
        _ => natural.Surface
    };

    private static bool IsUnderWater(int height) => height < WaterY;

    private static void BuildColumn(WorldBlocks world, int x, int z, int height, Block surface)
    {
        Fill(StatueLayout.BedrockY, StatueLayout.BedrockY, Blocks.Bedrock);
        Fill(StatueLayout.BedrockY + 1, height - DirtDepth - 1, Blocks.Stone);
        Fill(height - DirtDepth, height - 1, Blocks.Dirt);
        Fill(height, height, surface);
        Fill(height + 1, WaterY, Blocks.Water);

        void Fill(int fromY, int toY, Block block)
        {
            for (var y = fromY; y <= toY; y++)
            {
                world.Set(new Position(x, y, z), block);
            }
        }
    }
}
