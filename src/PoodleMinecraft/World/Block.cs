namespace PoodleMinecraft.World;

internal sealed record Block(string Name, params BlockState[] States)
{
    internal bool IsPassable { get; init; }

    internal NbtCompound ToNbt() =>
    [
        with(""),
        new NbtString("name", Name),
        new NbtCompound("states", States.Select(state => state.ToNbt())),
        new NbtInt("version", 18168865)
    ];
}
