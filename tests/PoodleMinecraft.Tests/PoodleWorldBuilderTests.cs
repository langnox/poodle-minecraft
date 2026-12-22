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
        var statue = Statue(builder.Build()).Select(block => block.Key).ToList();

        statue.Min(position => position.Y).Should().Be(StatueLayout.BottomY);
        statue.Max(position => position.Y).Should().Be(builder.Layout.TopY);
        builder.Layout.TopY.Should().Be(StatueLayout.BottomY + height - 1);
    }

    [TestMethod]
    public void Statue_is_the_hollow_poodle_block_for_block()
    {
        var statue = Statues.Of(32).Hollow;
        var placed = Statue(new PoodleWorldBuilder(new PoodleOptions { Height = 32 }).Build()).ToList();

        placed.Should().HaveCount(statue.CountMaterials().Values.Sum());

        foreach (var (position, block) in placed)
        {
            block.Should().Be(Blocks.For(statue[
                position.X - StatueLayout.CenterX - statue.OriginX,
                position.Y - StatueLayout.BottomY,
                position.Z - StatueLayout.CenterZ - statue.OriginZ]));
        }
    }

    [TestMethod]
    public void Every_material_has_a_block() =>
        Enum.GetValues<Material>().Select(material => Blocks.For(material).Name).Should().OnlyHaveUniqueItems();

    [TestMethod]
    public void Ground_fills_every_written_chunk_from_bedrock_to_grass()
    {
        var placed = new PoodleWorldBuilder(new PoodleOptions()).Build().Placed;
        var chunks = placed.Keys.Select(position => (X: position.X >> 4, Z: position.Z >> 4)).Distinct().ToList();
        var ground = placed.Where(block => block.Key.Y <= StatueLayout.GroundY).ToList();

        ground.Should().HaveCount(chunks.Count * 256 * (StatueLayout.GroundY - StatueLayout.BedrockY + 1));
        ground.Should().OnlyContain(block => block.Value == ExpectedGround(block.Key.Y));
    }

    [TestMethod]
    [DataRow(32)]
    [DataRow(64)]
    public void Player_starts_on_the_surface_in_front_of_the_statue(int height)
    {
        var builder = new PoodleWorldBuilder(new PoodleOptions { Height = height });
        var spawn = builder.Layout.Spawn;
        var front = Statue(builder.Build()).Min(block => block.Key.Z);

        spawn.X.Should().Be(StatueLayout.CenterX);
        spawn.Y.Should().Be(32767);
        spawn.Z.Should().BeLessThan(front - height / 2);
    }

    private static IEnumerable<KeyValuePair<Position, Block>> Statue(WorldBlocks world) =>
        world.Placed.Where(block => block.Key.Y > StatueLayout.GroundY);

    private static Block ExpectedGround(int y) => y switch
    {
        StatueLayout.BedrockY => Blocks.Bedrock,
        StatueLayout.GroundY => Blocks.Grass,
        >= StatueLayout.GroundY - 3 => Blocks.Dirt,
        _ => Blocks.Stone
    };
}
