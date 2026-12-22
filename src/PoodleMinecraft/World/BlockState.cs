namespace PoodleMinecraft.World;

internal readonly record struct BlockState(string Name, object Value)
{
    internal NbtTag ToNbt() => Value switch
    {
        bool bit => new NbtByte(Name, (byte)(bit ? 1 : 0)),
        int number => new NbtInt(Name, number),
        string text => new NbtString(Name, text),
        _ => throw new InvalidOperationException($"State {Name} has an unsupported type.")
    };
}
