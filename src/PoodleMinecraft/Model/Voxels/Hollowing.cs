namespace PoodleMinecraft.Model.Voxels;

internal static class Hollowing
{
    private readonly record struct Lines(int Count, int Stride, int FirstCount, int FirstStride, int SecondCount, int SecondStride);

    internal static VoxelGrid Hollow(VoxelGrid solid, int thickness)
    {
        var (width, height, length) = solid.Size;
        var layer = width * height;
        var core = new bool[solid.Cells.Length];

        for (var i = 0; i < core.Length; i++)
        {
            core[i] = solid.Cells[i] != Material.Air;
        }

        core = Erode(core, thickness, new Lines(width, 1, height, width, length, layer));
        core = Erode(core, thickness, new Lines(height, width, width, 1, length, layer));
        core = Erode(core, thickness, new Lines(length, layer, width, 1, height, width));

        var shell = solid.Copy();

        for (var i = 0; i < core.Length; i++)
        {
            if (core[i])
            {
                shell.Cells[i] = Material.Air;
            }
        }

        return shell;
    }

    private static bool[] Erode(bool[] cells, int thickness, Lines lines)
    {
        var eroded = new bool[cells.Length];

        for (var second = 0; second < lines.SecondCount; second++)
        {
            for (var first = 0; first < lines.FirstCount; first++)
            {
                var origin = first * lines.FirstStride + second * lines.SecondStride;
                var run = 0;

                for (var k = 0; k < lines.Count; k++)
                {
                    run = cells[origin + k * lines.Stride] ? run + 1 : 0;

                    if (run > thickness * 2)
                    {
                        eroded[origin + (k - thickness) * lines.Stride] = true;
                    }
                }
            }
        }

        return eroded;
    }
}
