namespace PoodleMinecraft.Model.Voxels;

internal static class GridCleaner
{
    internal static void KeepBodyAndFillCavities(VoxelGrid grid)
    {
        var cells = grid.Cells;
        var core = grid.Index(grid.Size.Width / 2, (int)Math.Floor(PoodleProportions.BodyCoreY * grid.Scale), -grid.OriginZ);
        var body = FloodFill.Reach(grid, core, solid: true);

        for (var i = 0; i < cells.Length; i++)
        {
            if (!body[i])
            {
                cells[i] = Material.Air;
            }
        }

        var outside = FloodFill.Reach(grid, 0, solid: false);

        for (var i = 0; i < cells.Length; i++)
        {
            if (!outside[i])
            {
                cells[i] = Material.BlackWool;
            }
        }
    }
}
