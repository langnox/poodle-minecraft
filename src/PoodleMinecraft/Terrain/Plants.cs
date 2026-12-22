namespace PoodleMinecraft.Terrain;

internal static class Plants
{
    internal static readonly Block SugarCane = Small("reeds", new BlockState("age", 0));

    internal static readonly Block[] Kinds =
    [
        Small("short_grass"),
        Small("tall_grass", new BlockState("upper_block_bit", false)),
        Small("tall_grass", new BlockState("upper_block_bit", true)),
        Small("bush"),
        Small("firefly_bush"),
        Small("dandelion"),
        Small("poppy"),
        Small("azure_bluet"),
        Small("cornflower"),
        Small("oxeye_daisy"),
        SugarCane,
        Pumpkin("north"),
        Pumpkin("east"),
        Pumpkin("south"),
        Pumpkin("west"),
        Log("acacia_log"),
        Leaves("acacia_leaves"),
        Log("oak_log"),
        Leaves("oak_leaves")
    ];

    private const int BytesPerPlant = 6;

    internal static readonly IReadOnlyList<SitePlant> Surveyed = [.. Load().Chunk(BytesPerPlant).Select(Read)];

    private static SitePlant Read(byte[] data) => new(
        new Position(Site.Surveyed.MinX + data[0], data[1], Site.Surveyed.MinZ + data[2]),
        Kinds[data[3]],
        Site.Surveyed.MinX + data[4],
        Site.Surveyed.MinZ + data[5]);

    private static byte[] Load()
    {
        using var resource = typeof(Plants).Assembly.GetManifestResourceStream("Plants.bin")!;
        var data = new byte[resource.Length];

        resource.ReadExactly(data);

        return data;
    }

    private static Block Small(string name, params BlockState[] states) => new($"minecraft:{name}", states) { IsPassable = true };

    private static Block Pumpkin(string direction) => new("minecraft:pumpkin", new BlockState("minecraft:cardinal_direction", direction));

    private static Block Log(string name) => new($"minecraft:{name}", new BlockState("pillar_axis", "y"));

    private static Block Leaves(string name) => new($"minecraft:{name}", new BlockState("persistent_bit", false), new BlockState("update_bit", false));
}
