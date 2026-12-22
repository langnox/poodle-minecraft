namespace PoodleMinecraft.Model;

internal sealed class MaterialPainter(PoodleSurface surface, VoxelGrid grid)
{
    private const int GrainSalt = 77;

    internal void Paint()
    {
        var (width, height, length) = grid.Size;
        var solid = grid.Copy();

        Parallel.For(1, length - 1, Parallelism.Options, z =>
        {
            for (var y = 0; y < height; y++)
            {
                for (var x = 1; x < width - 1; x++)
                {
                    if (solid[x, y, z] != Material.Air && IsExposed(solid, x, y, z))
                    {
                        grid[x, y, z] = MaterialAt(x, y, z);
                    }
                }
            }
        });
    }

    private static bool IsExposed(VoxelGrid solid, int x, int y, int z) =>
        solid[x - 1, y, z] == Material.Air
        || solid[x + 1, y, z] == Material.Air
        || y > 0 && solid[x, y - 1, z] == Material.Air
        || y == solid.Size.Height - 1
        || solid[x, y + 1, z] == Material.Air
        || solid[x, y, z - 1] == Material.Air
        || solid[x, y, z + 1] == Material.Air;

    private Material MaterialAt(int x, int y, int z)
    {
        var point = grid.CellCenter(x, y, z);
        var sample = surface.Sample(point);
        var blockX = x + grid.OriginX;
        var blockZ = z + grid.OriginZ;

        return sample.Part switch
        {
            Part.Eye => EyeMaterial(point, blockX, y),
            Part.Nose => NoseMaterial(point),
            Part.Tongue => Material.PinkTerracotta,
            Part.Mouth => Material.BlackConcrete,
            _ => CoatMaterial(point, sample.Shade, Noise.Value(blockX, y, blockZ, GrainSalt))
        };
    }

    private Material EyeMaterial(Point point, int blockX, int blockY)
    {
        var eye = PoodleProportions.Eye.Center;
        var side = point.X < 0 ? -1 : 1;
        var offsetX = point.X * side - eye.X;
        var offsetY = point.Y - eye.Y;
        var irisOffsetX = offsetX - 0.05;
        var glintSize = (int)Math.Max(1, Math.Floor(0.2 * grid.Scale + 0.5));
        var glintX = blockX - (int)Math.Floor((side * eye.X + 0.11) * grid.Scale - glintSize / 2.0 + 0.5);
        var glintY = blockY - (int)Math.Floor((eye.Y + 0.15) * grid.Scale - glintSize / 2.0 + 0.5);

        if (glintX >= 0 && glintX < glintSize && glintY >= 0 && glintY < glintSize)
        {
            return Material.WhiteConcrete;
        }

        var fromPupil = irisOffsetX * irisOffsetX + offsetY * offsetY;

        return fromPupil < 0.062 || offsetX * offsetX + offsetY * offsetY > 0.151 || point.Z > eye.Z - 0.21
            ? Material.BlackConcrete
            : Material.BlackTerracotta;
    }

    private static Material NoseMaterial(Point point)
    {
        var nose = PoodleProportions.Nose.Center;
        var highlight = point.Y - nose.Y > 0.16 && Math.Abs(point.X) < 0.36 && point.Z < nose.Z - 0.05;

        return highlight ? Material.GrayConcrete : Material.BlackConcrete;
    }

    private Material CoatMaterial(Point point, double shade, double grain)
    {
        var litShade = surface.Sample(point.Offset(0.03, 0.1, -0.05)).Shade;
        var slope = shade - litShade;

        if (shade < 0.3)
        {
            return Material.BlackConcrete;
        }

        if (shade > 0.86 && grain < 0.3)
        {
            return Material.GrayWool;
        }

        return slope > 0.07 + grain * 0.02 ? Material.PolishedBlackstone : Material.BlackWool;
    }
}
