namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class TerrainBuilderTests
{
    [TestMethod]
    public void Terrain_of_every_allowed_height_is_inside_the_surveyed_area()
    {
        for (var height = PoodleOptions.MinimumHeight; height <= PoodleOptions.MaximumHeightOnSite; height++)
        {
            var layout = new StatueLayout(new PoodleOptions { Height = height });

            Site.Surveyed.Contains(layout.Terrain).Should().BeTrue();
            layout.Terrain.Contains(layout.Pad.Expand(StatueLayout.SlopeWidth)).Should().BeTrue();
        }
    }

    [TestMethod]
    [DataRow(48)]
    [DataRow(72)]
    public void Ground_is_flat_on_the_pad_and_natural_after_the_slope(int height)
    {
        var layout = new StatueLayout(new PoodleOptions { Height = height });
        var world = new WorldBlocks();

        TerrainBuilder.Build(world, layout);

        var columns = world.Placed.Where(block => block.Value != Blocks.Water).GroupBy(block => (block.Key.X, block.Key.Z)).ToList();
        columns.Should().HaveCount((layout.Terrain.MaxX - layout.Terrain.MinX + 1) * (layout.Terrain.MaxZ - layout.Terrain.MinZ + 1));

        foreach (var column in columns)
        {
            var (x, z) = column.Key;
            var natural = Site.ColumnAt(x, z);
            var top = column.MaxBy(block => block.Key.Y);
            var distance = layout.Pad.DistanceTo(x, z);

            column.Count().Should().Be(top.Key.Y - StatueLayout.BedrockY + 1);

            if (distance == 0)
            {
                (top.Key.Y, top.Value).Should().Be((StatueLayout.GroundY, Blocks.Grass));
            }
            else if (distance >= StatueLayout.SlopeWidth)
            {
                (top.Key.Y, top.Value).Should().Be((natural.Height, natural.Surface));
            }
            else
            {
                top.Key.Y.Should().BeInRange(Math.Min(natural.Height, StatueLayout.GroundY), Math.Max(natural.Height, StatueLayout.GroundY));
            }
        }
    }

    [TestMethod]
    public void Water_fills_every_column_below_the_water_level()
    {
        var world = new WorldBlocks();
        var area = new StatueLayout(new PoodleOptions()).Terrain;

        TerrainBuilder.Build(world, new StatueLayout(new PoodleOptions()));

        for (var x = area.MinX; x <= area.MaxX; x++)
        {
            for (var z = area.MinZ; z <= area.MaxZ; z++)
            {
                world.Placed.ContainsKey(new Position(x, TerrainBuilder.WaterY, z)).Should().BeTrue();
            }
        }

        world.Placed.Where(block => block.Value == Blocks.Water).Max(block => block.Key.Y).Should().Be(TerrainBuilder.WaterY);
    }
}
