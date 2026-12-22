namespace PoodleMinecraft.World;

internal sealed record Block(string Name)
{
    internal NbtCompound ToNbt() =>
    [
        with(""),
        new NbtString("name", Name),
        new NbtCompound("states"),
        new NbtInt("version", 18168865)
    ];
}
