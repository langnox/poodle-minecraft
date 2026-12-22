namespace PoodleMinecraft.Model.Curls;

internal sealed class CurlField
{
    private const int Passes = 8;
    private const int SaltsPerPass = 32;
    private const double NormalStep = 0.02;
    private const double SeedMaxZ = 8.3;
    private const double SeedMaxY = 12;

    private readonly Dictionary<int, List<Curl>> buckets = [];
    private readonly double size;

    internal CurlField(Func<Point, double> surface, double size, Func<Point, bool> keep)
    {
        this.size = size;
        Grow(surface, keep);
    }

    internal double ShadeAt(Point point)
    {
        var (top, second, best, u, v) = Cover(point);

        if (best is null)
        {
            return 0;
        }

        var rho = Math.Sqrt(u * u + v * v) / best.Radius;
        var sum = Math.Abs(u) + Math.Abs(v) + 1e-9;
        var turn = (v >= 0 ? 1 - u / sum : 3 + u / sum) / 4;
        var phase = rho * best.Turns + best.Hand * turn + best.Start + 2;
        var wave = Math.Abs((phase - Math.Floor(phase)) * 2 - 1);
        var seam = Smoothing.Ease((top - second) / 0.16);

        return Smoothing.Clamp(Math.Sqrt(top) * (0.42 + 0.58 * Smoothing.Ease(wave * 1.25)) * (0.55 + 0.45 * seam));
    }

    private static int BucketKey(int x, int y, int z) => (x + 64) * 16384 + (y + 64) * 128 + z + 64;

    private int BucketCoordinate(double value) => (int)Math.Floor(value / size);

    private CurlCover Cover(Point point)
    {
        var centerX = BucketCoordinate(point.X);
        var centerY = BucketCoordinate(point.Y);
        var centerZ = BucketCoordinate(point.Z);
        double top = 0, second = 0, bestU = 0, bestV = 0;
        Curl? best = null;

        for (var k = -1; k <= 1; k++)
        {
            for (var j = -1; j <= 1; j++)
            {
                for (var i = -1; i <= 1; i++)
                {
                    if (!buckets.TryGetValue(BucketKey(centerX + i, centerY + j, centerZ + k), out var curls))
                    {
                        continue;
                    }

                    foreach (var curl in curls)
                    {
                        var offsetX = point.X - curl.Center.X;
                        var offsetY = point.Y - curl.Center.Y;
                        var offsetZ = point.Z - curl.Center.Z;
                        var u = offsetX * curl.Major.X + offsetY * curl.Major.Y + offsetZ * curl.Major.Z;
                        var v = offsetX * curl.Minor.X + offsetY * curl.Minor.Y + offsetZ * curl.Minor.Z;
                        var w = offsetX * curl.Normal.X + offsetY * curl.Normal.Y + offsetZ * curl.Normal.Z;
                        var dome = curl.Lift * (1 - (u * u + v * v + w * w * 0.5) / (curl.Radius * curl.Radius));

                        if (dome > top)
                        {
                            second = top;
                            top = dome;
                            best = curl;
                            bestU = u;
                            bestV = v;
                        }
                        else if (dome > second)
                        {
                            second = dome;
                        }
                    }
                }
            }
        }

        return new CurlCover(top, second, best, bestU, bestV);
    }

    private void Grow(Func<Point, double> surface, Func<Point, bool> keep)
    {
        for (var pass = 0; pass < Passes; pass++)
        {
            for (var k = (int)Math.Floor(PoodleProportions.MinZ / size); k < SeedMaxZ / size; k++)
            {
                for (var j = -1; j < SeedMaxY / size; j++)
                {
                    for (var i = (int)Math.Floor(-PoodleProportions.HalfWidth / size); i < PoodleProportions.HalfWidth / size; i++)
                    {
                        Seed(i, j, k, pass, surface, keep);
                    }
                }
            }
        }
    }

    private void Seed(int i, int j, int k, int pass, Func<Point, double> surface, Func<Point, bool> keep)
    {
        double Random(int salt) => Noise.Value(i, j, k, salt + pass * SaltsPerPass);

        var x = (i + Random(1)) * size;
        var y = (j + Random(2)) * size;
        var z = (k + Random(3)) * size;
        double normalX = 0, normalY = 0, normalZ = 0;
        var distance = surface(new(x, y, z));

        if (Math.Abs(distance) > 0.62 * size)
        {
            return;
        }

        for (var step = 0; step < 2; step++)
        {
            normalX = surface(new(x + NormalStep, y, z)) - surface(new(x - NormalStep, y, z));
            normalY = surface(new(x, y + NormalStep, z)) - surface(new(x, y - NormalStep, z));
            normalZ = surface(new(x, y, z + NormalStep)) - surface(new(x, y, z - NormalStep));
            var normalLength = Math.Sqrt(normalX * normalX + normalY * normalY + normalZ * normalZ) + 1e-9;
            normalX /= normalLength;
            normalY /= normalLength;
            normalZ /= normalLength;
            x -= normalX * distance;
            y -= normalY * distance;
            z -= normalZ * distance;
            distance = surface(new(x, y, z));
        }

        var center = new Point(x, y, z);

        if (!keep(center) || Cover(center).Top > (pass > 0 ? 0.45 : 0.8))
        {
            return;
        }

        var axisX = Random(4) - 0.5;
        var axisY = Random(5) - 0.5;
        var axisZ = Random(6) - 0.5;
        var along = axisX * normalX + axisY * normalY + axisZ * normalZ;
        axisX -= along * normalX;
        axisY -= along * normalY;
        axisZ -= along * normalZ;
        var axisLength = Math.Sqrt(axisX * axisX + axisY * axisY + axisZ * axisZ) + 1e-9;
        axisX /= axisLength;
        axisY /= axisLength;
        axisZ /= axisLength;
        var radius = size * (0.62 + 0.36 * Random(7));
        var stretch = 1 + 0.35 * Random(8);

        var curl = new Curl
        {
            Center = center,
            Major = new(axisX * stretch, axisY * stretch, axisZ * stretch),
            Minor = new(normalY * axisZ - normalZ * axisY, normalZ * axisX - normalX * axisZ, normalX * axisY - normalY * axisX),
            Normal = new(normalX, normalY, normalZ),
            Radius = radius,
            Lift = 0.75 + 0.45 * Random(9),
            Turns = 1.35 + 0.6 * Random(10),
            Hand = Random(12) < 0.5 ? -1 : 1,
            Start = Random(13)
        };

        var key = BucketKey(BucketCoordinate(x), BucketCoordinate(y), BucketCoordinate(z));

        if (buckets.TryGetValue(key, out var curls))
        {
            curls.Add(curl);
        }
        else
        {
            buckets.Add(key, [curl]);
        }
    }
}
