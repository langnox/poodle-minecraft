namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class PoodleOptionsTests
{
    [TestMethod]
    public void Height_is_48_blocks_without_arguments() =>
        PoodleOptions.Parse([])!.Height.Should().Be(48);

    [TestMethod]
    [DataRow("32", 32)]
    [DataRow("64", 64)]
    [DataRow("192", 192)]
    public void Height_comes_from_the_command_line(string text, int height) =>
        PoodleOptions.Parse(["--height", text])!.Height.Should().Be(height);

    [TestMethod]
    [DataRow("--height")]
    [DataRow("--height", "31")]
    [DataRow("--height", "193")]
    [DataRow("--height", "tall")]
    [DataRow("--size", "64")]
    public void Unusable_arguments_are_rejected(params string[] args) =>
        PoodleOptions.Parse(args).Should().BeNull();

    [TestMethod]
    [DataRow(31)]
    [DataRow(193)]
    public void Height_outside_the_range_is_rejected(int height)
    {
        var create = () => new PoodleOptions { Height = height };

        create.Should().Throw<ArgumentOutOfRangeException>();
    }

    [TestMethod]
    public void Shell_is_3_blocks_thick_by_default() =>
        new PoodleOptions().ShellThickness.Should().Be(3);

    [TestMethod]
    public void Shell_without_thickness_is_rejected()
    {
        var create = () => new PoodleOptions { ShellThickness = 0 };

        create.Should().Throw<ArgumentOutOfRangeException>();
    }
}
