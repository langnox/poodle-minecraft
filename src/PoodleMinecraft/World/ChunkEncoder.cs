namespace PoodleMinecraft.World;

internal static class ChunkEncoder
{
    private const byte VersionTag = 0x2C;
    private const byte FinalizedStateTag = 0x36;
    internal const byte Data3DTag = 0x2B;
    internal const byte SubChunkTag = 0x2F;
    internal const byte MetadataTag = 0x3F;
    internal const byte BlendingTag = 0x40;

    internal static readonly byte[] NoBlending = [0x00, 0x0C];

    private static readonly int[] BitWidths = [1, 2, 3, 4, 5, 6, 8, 16];

    internal static List<(byte[] Key, byte[] Value)> Encode(WorldBlocks world)
    {
        var puts = new List<(byte[] Key, byte[] Value)> { (ChunkMetadata.DictionaryKey, ChunkMetadata.Dictionary()) };
        var chunks = world.Placed.GroupBy(block => (X: block.Key.X >> 4, Z: block.Key.Z >> 4));

        foreach (var chunk in chunks)
        {
            var (chunkX, chunkZ) = chunk.Key;

            puts.Add((ChunkKey(chunkX, chunkZ, VersionTag), [42]));
            puts.Add((ChunkKey(chunkX, chunkZ, FinalizedStateTag), BitConverter.GetBytes(2)));
            puts.Add((ChunkKey(chunkX, chunkZ, MetadataTag), ChunkMetadata.EntryKey));
            puts.Add((ChunkKey(chunkX, chunkZ, BlendingTag), NoBlending));
            puts.Add((ChunkKey(chunkX, chunkZ, Data3DTag), Data3D(chunk.Where(block => !block.Value.IsPassable).Select(block => block.Key), ChunkBiomes(world, chunkX, chunkZ))));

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

    private static byte[] Data3D(IEnumerable<Position> positions, byte[] biomes)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var heights = new short[256];

        foreach (var position in positions)
        {
            var column = ((position.Z & 15) << 4) | (position.X & 15);
            heights[column] = Math.Max(heights[column], (short)(position.Y - StatueLayout.BedrockY + 1));
        }

        foreach (var height in heights)
        {
            writer.Write(height);
        }

        var palette = biomes.Distinct().Order().ToList();
        var indices = Enumerable.Range(0, 4096).Select(cell => palette.IndexOf(biomes[cell >> 4])).ToArray();

        for (var i = 0; i < 24; i++)
        {
            if (palette.Count == 1)
            {
                writer.Write((byte)1);
            }
            else
            {
                WritePacked(writer, indices, palette.Count, 1);
                writer.Write(palette.Count);
            }

            foreach (var biome in palette)
            {
                writer.Write((int)biome);
            }
        }

        writer.Flush();
        return stream.ToArray();
    }

    private static byte[] ChunkBiomes(WorldBlocks world, int chunkX, int chunkZ) =>
        [.. Enumerable.Range(0, 256).Select(column => world.Biomes[(chunkX * 16 + (column >> 4), chunkZ * 16 + (column & 15))])];

    private static void WritePacked(BinaryWriter writer, int[] indices, int paletteCount, int flag)
    {
        var bits = BitWidths.First(size => 1 << size >= paletteCount);
        var perWord = 32 / bits;
        var words = new uint[(indices.Length + perWord - 1) / perWord];

        for (var cell = 0; cell < indices.Length; cell++)
        {
            words[cell / perWord] |= (uint)indices[cell] << (cell % perWord * bits);
        }

        writer.Write((byte)(bits << 1 | flag));

        foreach (var word in words)
        {
            writer.Write(word);
        }
    }

    private static byte[] SubChunk(sbyte index, IReadOnlyList<KeyValuePair<Position, Block>> blocks)
    {
        var palette = new List<Block> { Blocks.Air };
        palette.AddRange(blocks.Select(block => block.Value).Where(block => block != Blocks.Air).Distinct().OrderBy(block => block.Name, StringComparer.Ordinal));
        var indices = palette.Select((block, i) => (block, i)).ToDictionary(entry => entry.block, entry => entry.i);

        var cells = new int[4096];

        foreach (var (position, block) in blocks)
        {
            var cell = ((position.X & 15) << 8) | ((position.Z & 15) << 4) | (position.Y & 15);
            cells[cell] = indices[block];
        }

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write((byte)9);
        writer.Write((byte)1);
        writer.Write(index);
        WritePacked(writer, cells, palette.Count, 0);
        writer.Write(palette.Count);
        writer.Flush();

        foreach (var block in palette)
        {
            new NbtFile(block.ToNbt(), NbtFlavor.Bedrock).SaveToStream(stream, NbtCompression.None);
        }

        return stream.ToArray();
    }
}
