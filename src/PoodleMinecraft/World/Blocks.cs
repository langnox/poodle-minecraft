namespace PoodleMinecraft.World;

internal static class Blocks
{
    internal static readonly Block Air = new("minecraft:air");
    internal static readonly Block Bedrock = new("minecraft:bedrock");
    internal static readonly Block Stone = new("minecraft:stone");
    internal static readonly Block Dirt = new("minecraft:dirt");
    internal static readonly Block Grass = new("minecraft:grass_block");
    internal static readonly Block Sand = new("minecraft:sand");
    internal static readonly Block Gravel = new("minecraft:gravel");
    internal static readonly Block Clay = new("minecraft:clay");
    internal static readonly Block Water = new("minecraft:water", new BlockState("liquid_depth", 0));

    private static readonly Dictionary<Material, Block> Materials = new()
    {
        [Material.Air] = Air,
        [Material.BlackConcrete] = new("minecraft:black_concrete"),
        [Material.BlackWool] = new("minecraft:black_wool"),
        [Material.PolishedBlackstone] = new("minecraft:polished_blackstone"),
        [Material.GrayWool] = new("minecraft:gray_wool"),
        [Material.GrayConcrete] = new("minecraft:gray_concrete"),
        [Material.BlackTerracotta] = new("minecraft:black_terracotta"),
        [Material.WhiteConcrete] = new("minecraft:white_concrete"),
        [Material.PinkTerracotta] = new("minecraft:pink_terracotta")
    };

    internal static Block For(Material material) => Materials[material];
}
