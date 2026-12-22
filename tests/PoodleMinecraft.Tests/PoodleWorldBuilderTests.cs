namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class PoodleWorldBuilderTests
{
    [TestMethod]
    [DataRow(32)]
    [DataRow(45)]
    [DataRow(64)]
    public void Statue_stands_on_the_ground_and_has_the_configured_height(int height)
    {
        var builder = new PoodleWorldBuilder(new PoodleOptions { Height = height });
        var statue = builder.Build().Placed.Where(block => block.Value != Blocks.Ground).Select(block => block.Key).ToList();

        statue.Min(position => position.Y).Should().Be(StatueLayout.BottomY);
        statue.Max(position => position.Y).Should().Be(builder.Layout.TopY);
        builder.Layout.TopY.Should().Be(StatueLayout.BottomY + height - 1);
    }

    [TestMethod]
    public void Statue_is_the_hollow_poodle_block_for_block()
    {
        var statue = Statues.Of(32).Hollow;
        var placed = new PoodleWorldBuilder(new PoodleOptions { Height = 32 }).Build().Placed;

        placed.Count(block => block.Value != Blocks.Ground).Should().Be(statue.CountMaterials().Values.Sum());

        foreach (var (position, block) in placed.Where(block => block.Value != Blocks.Ground))
        {
            block.Should().Be(Blocks.For(statue[position.X - statue.OriginX, position.Y - StatueLayout.BottomY, position.Z - statue.OriginZ]));
        }
    }

    [TestMethod]
    public void Every_material_has_a_block() =>
        Enum.GetValues<Material>().Select(material => Blocks.For(material).Name).Should().OnlyHaveUniqueItems();

    [TestMethod]
    public void Ground_fills_every_written_chunk()
    {
        var placed = new PoodleWorldBuilder(new PoodleOptions()).Build().Placed;

        foreach (var chunk in placed.Keys.GroupBy(position => (position.X >> 4, position.Z >> 4)))
        {
            chunk.Count(position => position.Y == StatueLayout.GroundY && placed[position] == Blocks.Ground).Should().Be(256);
        }
    }

    [TestMethod]
    [DataRow(32)]
    [DataRow(64)]
    public void Player_starts_on_the_ground_in_front_of_the_statue(int height)
    {
        var builder = new PoodleWorldBuilder(new PoodleOptions { Height = height });
        var spawn = builder.Layout.Spawn;
        var front = builder.Build().Placed.Where(block => block.Value != Blocks.Ground).Min(block => block.Key.Z);

        spawn.Y.Should().Be(StatueLayout.BottomY);
        spawn.Z.Should().BeLessThan(front - height / 2);
    }
}
