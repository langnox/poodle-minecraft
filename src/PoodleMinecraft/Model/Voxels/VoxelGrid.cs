namespace PoodleMinecraft.Model.Voxels;

internal sealed class VoxelGrid(GridSize size, int originX, int originZ, double scale)
{
    private readonly Material[] cells = new Material[size.Width * size.Height * size.Length];

    internal GridSize Size => size;

    internal int OriginX => originX;

    internal int OriginZ => originZ;

    internal double Scale => scale;

    internal Span<Material> Cells => cells;

    internal Material this[int x, int y, int z]
    {
        get => cells[Index(x, y, z)];
        set => cells[Index(x, y, z)] = value;
    }

    internal int Index(int x, int y, int z) => x + size.Width * (y + size.Height * z);

    internal Point CellCenter(int x, int y, int z) => new((x + 0.5 + originX) / scale, (y + 0.5) / scale, (z + 0.5 + originZ) / scale);

    internal VoxelGrid Copy()
    {
        var copy = new VoxelGrid(size, originX, originZ, scale);
        cells.CopyTo(copy.cells, 0);
        return copy;
    }

    internal GridSize OccupiedSize()
    {
        int minX = size.Width, minY = size.Height, minZ = size.Length;
        int maxX = -1, maxY = -1, maxZ = -1;

        for (var z = 0; z < size.Length; z++)
        {
            for (var y = 0; y < size.Height; y++)
            {
                for (var x = 0; x < size.Width; x++)
                {
                    if (this[x, y, z] == Material.Air)
                    {
                        continue;
                    }

                    minX = Math.Min(minX, x);
                    minY = Math.Min(minY, y);
                    minZ = Math.Min(minZ, z);
                    maxX = Math.Max(maxX, x);
                    maxY = Math.Max(maxY, y);
                    maxZ = Math.Max(maxZ, z);
                }
            }
        }

        return maxX < 0 ? default : new GridSize(maxX - minX + 1, maxY - minY + 1, maxZ - minZ + 1);
    }

    internal IReadOnlyDictionary<Material, int> CountMaterials() => cells
        .Where(material => material != Material.Air)
        .CountBy(material => material)
        .ToDictionary();
}
