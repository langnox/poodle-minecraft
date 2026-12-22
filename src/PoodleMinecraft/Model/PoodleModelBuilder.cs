namespace PoodleMinecraft.Model;

internal static class PoodleModelBuilder
{
    private const int ChunkSize = 8;

    internal static PoodleStatue Build(PoodleOptions options)
    {
        var grid = EmptyGrid(options.Height);
        var surface = new PoodleSurface(grid.Scale);

        Fill(grid, surface);
        GridCleaner.KeepBodyAndFillCavities(grid);
        new MaterialPainter(surface, grid).Paint();

        return new PoodleStatue(grid, Hollowing.Hollow(grid, options.ShellThickness));
    }

    private static VoxelGrid EmptyGrid(int height)
    {
        var scale = height / PoodleProportions.Top;
        var halfWidth = (int)Math.Ceiling(PoodleProportions.HalfWidth * scale);
        var minZ = (int)Math.Floor(PoodleProportions.MinZ * scale);
        var maxZ = (int)Math.Ceiling(PoodleProportions.MaxZ * scale);

        return new VoxelGrid(new GridSize(halfWidth * 2, height, maxZ - minZ), -halfWidth, minZ, scale);
    }

    private static void Fill(VoxelGrid grid, PoodleSurface surface)
    {
        var (width, height, length) = grid.Size;
        var scale = grid.Scale;
        var reach = 0.7 + ChunkSize * 0.9 / scale * 1.25;
        var chunks =
            from z in Starts(length)
            from y in Starts(height)
            from x in Starts(width)
            select (X: x, Y: y, Z: z);

        Parallel.ForEach(chunks, Parallelism.Options, chunk =>
        {
            var center = new Point(
                (chunk.X + ChunkSize / 2 + grid.OriginX) / scale,
                (chunk.Y + ChunkSize / 2) / scale,
                (chunk.Z + ChunkSize / 2 + grid.OriginZ) / scale);
            var distance = PoodleSurface.Base(center);

            if (distance > reach)
            {
                return;
            }

            var inside = distance < -reach;

            for (var z = chunk.Z; z < Math.Min(chunk.Z + ChunkSize, length); z++)
            {
                for (var y = chunk.Y; y < Math.Min(chunk.Y + ChunkSize, height); y++)
                {
                    for (var x = chunk.X; x < Math.Min(chunk.X + ChunkSize, width); x++)
                    {
                        if (inside || surface.Sample(grid.CellCenter(x, y, z)).Distance < 0)
                        {
                            grid[x, y, z] = Material.BlackWool;
                        }
                    }
                }
            }
        });
    }

    private static IEnumerable<int> Starts(int length) => Enumerable.Range(0, (length + ChunkSize - 1) / ChunkSize).Select(index => index * ChunkSize);
}
