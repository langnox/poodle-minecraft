namespace PoodleMinecraft.World;

internal static class Blocks
{
    internal static readonly Block Air = new("minecraft:air");
    internal static readonly Block Ground = new("minecraft:grass_block");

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
