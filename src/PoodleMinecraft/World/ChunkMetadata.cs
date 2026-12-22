namespace PoodleMinecraft.World;

internal static class ChunkMetadata
{
    private const string GameVersion = "1.26.71";

    internal static readonly byte[] DictionaryKey = "LevelChunkMetaDataDictionary"u8.ToArray();
    internal static readonly byte[] EntryKey = Convert.FromHexString("5b57bf75b5402e94");

    internal static byte[] Dictionary()
    {
        using var stream = new MemoryStream();

        stream.Write(BitConverter.GetBytes(1));
        stream.Write(EntryKey);
        new NbtFile(Entry(), NbtFlavor.Bedrock).SaveToStream(stream, NbtCompression.None);

        return stream.ToArray();
    }

    private static NbtCompound Entry() =>
    [
        with(""),
        new NbtString("BiomeBaseGameVersion", "1.18.0"),
        new NbtString("DimensionName", "Overworld"),
        new NbtLong("GenerationSeed", StatueLayout.Seed),
        new NbtInt("GeneratorType", 1),
        new NbtString("LastSavedBaseGameVersion", GameVersion),
        HeightRange("LastSavedDimensionHeightRange"),
        new NbtInt("NeighborAwareBlockUpgradeVersion", 8),
        new NbtString("OriginalBaseGameVersion", GameVersion),
        HeightRange("OriginalDimensionHeightRange"),
        new NbtShort("Overworld1_18HeightExtended", 1),
        new NbtShort("SkullFlatteningPerformed", 1),
        new NbtShort("UnderwaterLavaLakeFixed", 1),
        new NbtShort("WorldGenBelowZeroFixed", 1)
    ];

    private static NbtCompound HeightRange(string name) =>
    [
        with(name),
        new NbtShort("max", 320),
        new NbtShort("min", -64)
    ];
}
