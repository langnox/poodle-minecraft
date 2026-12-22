namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class PlantBuilderTests
{
    private static readonly StatueLayout layout = new(new PoodleOptions());
    private static readonly WorldBlocks world = Build();

    [TestMethod]
    public void Plants_and_trunks_do_not_stand_on_the_pad() =>
        PlacedPlants().Where(block => !IsLeaves(block.Value)).Should().OnlyContain(block => layout.Pad.DistanceTo(block.Key.X, block.Key.Z) > 0);

    [TestMethod]
    public void Plants_stand_on_solid_ground_or_on_a_plant()
    {
        foreach (var (position, block) in PlacedPlants().Where(block => !IsLeaves(block.Value) && !IsLeaningTrunk(block)))
        {
            var below = world.Placed.GetValueOrDefault(position with { Y = position.Y - 1 });

            if (Plants.Kinds.Contains(below))
            {
                below!.Name.Should().Be(block.Name);
            }
            else
            {
                below.Should().BeOneOf(Blocks.Grass, Blocks.Dirt, Blocks.Sand, Blocks.Gravel);
            }
        }
    }

    [TestMethod]
    public void Plants_on_natural_ground_are_at_their_surveyed_position()
    {
        var natural = Plants.Surveyed.Where(plant =>
            layout.Terrain.DistanceTo(plant.Position.X, plant.Position.Z) == 0 &&
            layout.Pad.DistanceTo(plant.RootX, plant.RootZ) >= StatueLayout.SlopeWidth).ToList();

        natural.Should().NotBeEmpty();
        natural.Should().OnlyContain(plant => world.Placed[plant.Position] == plant.Block);
    }

    [TestMethod]
    public void Trees_keep_all_their_blocks_that_are_above_the_ground()
    {
        var trees = Plants.Surveyed.Where(plant =>
            plant.Block.Name.EndsWith("_log") &&
            layout.Terrain.DistanceTo(plant.Position.X, plant.Position.Z) == 0 &&
            layout.Pad.DistanceTo(plant.RootX, plant.RootZ) > 0).ToList();

        trees.Should().NotBeEmpty();
        PlacedPlants().Count(block => block.Value.Name.EndsWith("_log")).Should().Be(trees.Count);
    }

    private static WorldBlocks Build()
    {
        var blocks = new WorldBlocks();

        TerrainBuilder.Build(blocks, layout);
        PlantBuilder.Build(blocks, layout);

        return blocks;
    }

    private static IEnumerable<KeyValuePair<Position, Block>> PlacedPlants() =>
        world.Placed.Where(block => Plants.Kinds.Contains(block.Value));

    private static bool IsLeaningTrunk(KeyValuePair<Position, Block> block) =>
        block.Value.Name == "minecraft:acacia_log" &&
        Enumerable.Range(-1, 3).SelectMany(x => Enumerable.Range(-1, 3).Select(z => new Position(block.Key.X + x, block.Key.Y - 1, block.Key.Z + z)))
            .Any(below => world.Placed.GetValueOrDefault(below) == block.Value);

    private static bool IsLeaves(Block block) => block.Name.EndsWith("_leaves");
}
