namespace PoodleMinecraft.Model.Voxels;

internal static class FloodFill
{
    internal static bool[] Reach(VoxelGrid grid, int start, bool solid)
    {
        var (width, height, length) = grid.Size;
        var layer = width * height;
        var cells = grid.Cells.ToArray();
        var seen = new bool[cells.Length];
        var pending = new Stack<int>();

        seen[start] = true;
        pending.Push(start);

        void Visit(int index)
        {
            if (!seen[index] && (cells[index] != Material.Air) == solid)
            {
                seen[index] = true;
                pending.Push(index);
            }
        }

        while (pending.TryPop(out var index))
        {
            var x = index % width;
            var y = index / width % height;
            var z = index / layer;

            if (x > 0)
            {
                Visit(index - 1);
            }

            if (x < width - 1)
            {
                Visit(index + 1);
            }

            if (y > 0)
            {
                Visit(index - width);
            }

            if (y < height - 1)
            {
                Visit(index + width);
            }

            if (z > 0)
            {
                Visit(index - layer);
            }

            if (z < length - 1)
            {
                Visit(index + layer);
            }
        }

        return seen;
    }
}
