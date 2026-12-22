namespace PoodleMinecraft.Terrain;

internal static class PlantBuilder
{
    internal static void Build(WorldBlocks world, StatueLayout layout)
    {
        foreach (var plant in Plants.Surveyed)
        {
            var (x, y, z) = plant.Position;

            if (layout.Terrain.DistanceTo(x, z) > 0 || layout.Pad.DistanceTo(plant.RootX, plant.RootZ) == 0)
            {
                continue;
            }

            var lift = TerrainBuilder.HeightAt(layout, plant.RootX, plant.RootZ) - Site.ColumnAt(plant.RootX, plant.RootZ).Height;
            var position = new Position(x, y + lift, z);

            if (!world.Placed.ContainsKey(position) && (plant.Block != Plants.SugarCane || CanHoldSugarCane(world, position with { Y = position.Y - 1 })))
            {
                world.Set(position, plant.Block);
            }
        }
    }

    private static bool CanHoldSugarCane(WorldBlocks world, Position below) =>
        world.Placed.GetValueOrDefault(below) == Plants.SugarCane ||
        new[] { below with { X = below.X - 1 }, below with { X = below.X + 1 }, below with { Z = below.Z - 1 }, below with { Z = below.Z + 1 } }
            .Any(side => world.Placed.GetValueOrDefault(side) == Blocks.Water);
}
