namespace PoodleMinecraft.World;

internal static class ChunkEncoder
{
    private const byte VersionTag = 0x2C;
    private const byte FinalizedStateTag = 0x36;
    internal const byte Data3DTag = 0x2B;
    internal const byte SubChunkTag = 0x2F;

    private static readonly int[] BitWidths = [1, 2, 3, 4, 5, 6, 8, 16];

    internal static List<(byte[] Key, byte[] Value)> Encode(WorldBlocks world)
    {
        var puts = new List<(byte[] Key, byte[] Value)>();
        var chunks = world.Placed.GroupBy(block => (X: block.Key.X >> 4, Z: block.Key.Z >> 4));

        foreach (var chunk in chunks)
        {
            var (chunkX, chunkZ) = chunk.Key;

            puts.Add((ChunkKey(chunkX, chunkZ, VersionTag), [42]));
            puts.Add((ChunkKey(chunkX, chunkZ, FinalizedStateTag), BitConverter.GetBytes(2)));
            puts.Add((ChunkKey(chunkX, chunkZ, Data3DTag), Data3D()));

            foreach (var subChunk in chunk.GroupBy(block => (sbyte)(block.Key.Y >> 4)))
            {
                puts.Add((ChunkKey(chunkX, chunkZ, SubChunkTag, subChunk.Key), SubChunk(subChunk.Key, [.. subChunk])));
            }
        }

        return puts;
    }

    internal static byte[] ChunkKey(int x, int z, byte tag, sbyte? subChunk = null)
    {
        byte[] key = [.. BitConverter.GetBytes(x), .. BitConverter.GetBytes(z), tag];
        return subChunk is { } index ? [.. key, (byte)index] : key;
    }

    private static byte[] Data3D()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        for (var i = 0; i < 256; i++)
        {
            writer.Write((short)0);
        }

        for (var i = 0; i < 24; i++)
        {
            writer.Write((byte)1);
            writer.Write(1);
        }

        writer.Flush();
        return stream.ToArray();
    }

    private static byte[] SubChunk(sbyte index, IReadOnlyList<KeyValuePair<Position, Block>> blocks)
    {
        var palette = new List<Block> { Blocks.Air };
        palette.AddRange(blocks.Select(block => block.Value).Where(block => block != Blocks.Air).Distinct().OrderBy(block => block.Name, StringComparer.Ordinal));
        var indices = palette.Select((block, i) => (block, i)).ToDictionary(entry => entry.block, entry => entry.i);

        var bits = BitWidths.First(size => 1 << size >= palette.Count);
        var perWord = 32 / bits;
        var words = new uint[(4096 + perWord - 1) / perWord];

        foreach (var (position, block) in blocks)
        {
            var cell = ((position.X & 15) << 8) | ((position.Z & 15) << 4) | (position.Y & 15);
            words[cell / perWord] |= (uint)indices[block] << (cell % perWord * bits);
        }

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write((byte)9);
        writer.Write((byte)1);
        writer.Write(index);
        writer.Write((byte)(bits << 1));

        foreach (var word in words)
        {
            writer.Write(word);
        }

        writer.Write(palette.Count);
        writer.Flush();

        foreach (var block in palette)
        {
            new NbtFile(block.ToNbt(), NbtFlavor.Bedrock).SaveToStream(stream, NbtCompression.None);
        }

        return stream.ToArray();
    }
}
