namespace PoodleMinecraft.World;

internal sealed record Block(string Name, (string Name, int Value)? State = null)
{
    internal NbtCompound ToNbt() =>
    [
        with(""),
        new NbtString("name", Name),
        State is { } state ? new NbtCompound("states") { new NbtInt(state.Name, state.Value) } : new NbtCompound("states"),
        new NbtInt("version", 18168865)
    ];
}
