namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class PoodleWorldBuilderTests
{
    private static readonly HashSet<Block> StatueBlocks = [.. Enum.GetValues<Material>().Select(Blocks.For)];

    [TestMethod]
    [DataRow(32)]
    [DataRow(45)]
    [DataRow(72)]
    public void Statue_stands_on_the_pad_and_has_the_configured_height(int height)
    {
        var builder = new PoodleWorldBuilder(new PoodleOptions { Height = height });
        var statue = Statue(builder.Build()).Select(block => block.Key).ToList();
        var footprint = new Area(statue.Min(block => block.X), statue.Min(block => block.Z), statue.Max(block => block.X), statue.Max(block => block.Z));

        statue.Min(position => position.Y).Should().Be(StatueLayout.BottomY);
        statue.Max(position => position.Y).Should().Be(builder.Layout.TopY);
        builder.Layout.TopY.Should().Be(StatueLayout.BottomY + height - 1);
        builder.Layout.Pad.Contains(footprint.Expand(7)).Should().BeTrue();
    }

    [TestMethod]
    public void Statue_is_the_hollow_poodle_turned_to_the_east_block_for_block()
    {
        var statue = Statues.Of(32).Hollow;
        var builder = new PoodleWorldBuilder(new PoodleOptions { Height = 32 });
        var placed = Statue(builder.Build()).ToList();

        placed.Should().HaveCount(statue.CountMaterials().Values.Sum());

        foreach (var (position, block) in placed)
        {
            block.Should().Be(Blocks.For(statue[
                position.Z - builder.Layout.CenterZ - statue.OriginX,
                position.Y - StatueLayout.BottomY,
                builder.Layout.CenterX - 1 - position.X - statue.OriginZ]));
        }
    }

    [TestMethod]
    public void Every_material_has_a_block() =>
        Enum.GetValues<Material>().Select(material => Blocks.For(material).Name).Should().OnlyHaveUniqueItems();

    [TestMethod]
    [DataRow(32)]
    [DataRow(72)]
    public void Player_starts_on_the_pad_in_front_of_the_nose(int height)
    {
        var builder = new PoodleWorldBuilder(new PoodleOptions { Height = height });
        var spawn = builder.Layout.Spawn;
        var nose = Statue(builder.Build()).Max(block => block.Key.X);

        spawn.Y.Should().Be(32767);
        spawn.Z.Should().Be(builder.Layout.CenterZ);
        spawn.X.Should().BeInRange(nose + 36, nose + 40);
        builder.Layout.Pad.DistanceTo(spawn.X, spawn.Z).Should().Be(0);
    }

    private static IEnumerable<KeyValuePair<Position, Block>> Statue(WorldBlocks world) =>
        world.Placed.Where(block => StatueBlocks.Contains(block.Value));
}
