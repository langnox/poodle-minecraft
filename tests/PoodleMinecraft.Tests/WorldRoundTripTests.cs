namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class WorldRoundTripTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly PoodleWorldBuilder builder = new(new PoodleOptions());
    private readonly WorldBlocks world;
    private readonly string archive;

    public WorldRoundTripTests()
    {
        world = builder.Build();
        archive = McWorldWriter.Write(directory, "Poodle", world, builder.Layout.Spawn);
    }

    public void Dispose() => Directory.Delete(directory, recursive: true);

    [TestMethod]
    public void Zip_contains_expected_entries()
    {
        using var zip = ZipFile.OpenRead(archive);

        zip.Entries.Select(entry => entry.FullName).Should().BeEquivalentTo(
            ["db/000003.log", "db/CURRENT", "db/MANIFEST-000001", "level.dat", "levelname.txt"]);
    }

    [TestMethod]
    public void Level_dat_header_and_settings_are_valid()
    {
        var bytes = File.ReadAllBytes(Path.Combine(directory, "Poodle", "level.dat"));

        BitConverter.ToInt32(bytes, 0).Should().Be(10);
        BitConverter.ToInt32(bytes, 4).Should().Be(bytes.Length - 8);

        var file = new NbtFile(NbtFlavor.Bedrock);
        file.LoadFromBuffer(bytes, 8, bytes.Length - 8, NbtCompression.None);
        var root = file.RootTag!;

        root["LevelName"]!.StringValue.Should().Be("Poodle");
        root["GameType"]!.IntValue.Should().Be(1);
        root["Time"]!.LongValue.Should().Be(6000);
        root["dodaylightcycle"]!.ByteValue.Should().Be(0);
        root["SpawnX"]!.IntValue.Should().Be(builder.Layout.Spawn.X);
        root["SpawnY"]!.IntValue.Should().Be(builder.Layout.Spawn.Y);
        root["SpawnZ"]!.IntValue.Should().Be(builder.Layout.Spawn.Z);
        root["Generator"]!.IntValue.Should().Be(1);
        root["RandomSeed"]!.LongValue.Should().Be(-9064248564846633886);
        root.Contains("FlatWorldLayers").Should().BeFalse();
    }

    [TestMethod]
    public void Manifest_holds_one_valid_record() =>
        LevelDbLog.ReadRecords(File.ReadAllBytes(Path.Combine(directory, "Poodle", "db", "MANIFEST-000001"))).Should().ContainSingle();

    [TestMethod]
    public void Every_chunk_stores_the_height_of_its_top_blocks()
    {
        var heights = ReadPuts()
            .Where(put => put.Key.Length == 9 && put.Key[8] == ChunkEncoder.Data3DTag)
            .SelectMany(put => Enumerable.Range(0, 256).Select(column => (
                X: BitConverter.ToInt32(put.Key, 0) * 16 + (column & 15),
                Z: BitConverter.ToInt32(put.Key, 4) * 16 + (column >> 4),
                TopY: BitConverter.ToInt16(put.Value, column * 2) - 65)));
        var expected = world.Placed.Keys
            .GroupBy(position => (position.X, position.Z))
            .Select(column => (column.Key.X, column.Key.Z, TopY: column.Max(position => position.Y)));

        heights.Order().Should().Equal(expected.Order());
    }

    [TestMethod]
    public void Every_chunk_has_the_records_that_prevent_terrain_blending()
    {
        var puts = ReadPuts();
        var dictionary = puts.Single(put => put.Key.SequenceEqual(ChunkMetadata.DictionaryKey)).Value;
        var chunks = world.Placed.Keys.Select(position => (X: position.X >> 4, Z: position.Z >> 4)).Distinct();

        BitConverter.ToInt32(dictionary).Should().Be(1);
        Convert.ToHexStringLower(SHA256.HashData(dictionary.AsSpan(4))).Should().Be("21c809f7540c5d349a3e033ad2913949c16c72b924f5da9694738a2881034d03");

        foreach (var (x, z) in chunks)
        {
            puts.Single(put => put.Key.SequenceEqual(ChunkEncoder.ChunkKey(x, z, ChunkEncoder.MetadataTag))).Value.Should().Equal(ChunkMetadata.EntryKey);
            puts.Single(put => put.Key.SequenceEqual(ChunkEncoder.ChunkKey(x, z, ChunkEncoder.BlendingTag))).Value.Should().Equal(ChunkEncoder.NoBlending);
        }
    }

    [TestMethod]
    public void World_file_decodes_to_exactly_the_placed_blocks()
    {
        var decoded = ReadPuts()
            .Where(put => put.Key.Length == 10 && put.Key[8] == ChunkEncoder.SubChunkTag)
            .SelectMany(put => DecodeSubChunk(put.Key, put.Value))
            .ToDictionary();

        decoded.Should().HaveCount(world.Placed.Count);
        world.Placed.Should().OnlyContain(block => decoded.GetValueOrDefault(block.Key) == block.Value.Name);
    }

    private List<(byte[] Key, byte[] Value)> ReadPuts()
    {
        var records = LevelDbLog.ReadRecords(File.ReadAllBytes(Path.Combine(directory, "Poodle", "db", "000003.log")));
        return LevelDbLog.ReadBatch(records.Should().ContainSingle().Subject);
    }

    private static IEnumerable<KeyValuePair<Position, string>> DecodeSubChunk(byte[] key, byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);

        reader.ReadByte().Should().Be(9);
        reader.ReadByte().Should().Be(1);
        reader.ReadSByte().Should().Be((sbyte)key[9]);
        var bits = reader.ReadByte() >> 1;
        var perWord = 32 / bits;
        var words = Enumerable.Range(0, (4096 + perWord - 1) / perWord).Select(_ => reader.ReadUInt32()).ToArray();
        var paletteCount = reader.ReadInt32();
        var palette = new List<string>();

        for (var i = 0; i < paletteCount; i++)
        {
            var file = new NbtFile(NbtFlavor.Bedrock);
            file.LoadFromStream(stream, NbtCompression.None);
            file.RootTag!["version"]!.IntValue.Should().Be(18168865);
            palette.Add(file.RootTag["name"]!.StringValue);
        }

        stream.Position.Should().Be(data.Length);

        var origin = new Position(BitConverter.ToInt32(key, 0) * 16, (sbyte)key[9] * 16, BitConverter.ToInt32(key, 4) * 16);
        var mask = (1u << bits) - 1;

        for (var cell = 0; cell < 4096; cell++)
        {
            var name = palette[(int)((words[cell / perWord] >> (cell % perWord * bits)) & mask)];

            if (name != Blocks.Air.Name)
            {
                yield return new(new Position(origin.X + (cell >> 8), origin.Y + (cell & 15), origin.Z + ((cell >> 4) & 15)), name);
            }
        }
    }
}
