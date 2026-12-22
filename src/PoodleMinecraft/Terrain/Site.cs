namespace PoodleMinecraft.Terrain;

internal static class Site
{
    internal static readonly Area Surveyed = new(864, -976, 1055, -817);

    private static readonly Block[] Surfaces = [Blocks.Grass, Blocks.Dirt, Blocks.Sand, Blocks.Gravel, Blocks.Stone, Blocks.Clay];

    private static readonly int Width = Surveyed.MaxX - Surveyed.MinX + 1;
    private static readonly int Columns = Width * (Surveyed.MaxZ - Surveyed.MinZ + 1);
    private static readonly byte[] Data = Load();

    internal static SiteColumn ColumnAt(int x, int z)
    {
        var column = (z - Surveyed.MinZ) * Width + x - Surveyed.MinX;

        return new SiteColumn(Data[column], Surfaces[Data[Columns + column]], Data[2 * Columns + column]);
    }

    private static byte[] Load()
    {
        using var resource = typeof(Site).Assembly.GetManifestResourceStream("Site.bin")!;
        var data = new byte[3 * Columns];

        resource.ReadExactly(data);

        return data;
    }
}
