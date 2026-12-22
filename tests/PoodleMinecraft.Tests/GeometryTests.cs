namespace PoodleMinecraft.Tests;

[TestClass]
public sealed class GeometryTests
{
    public static IEnumerable<int> Heights => Statues.Heights;

    [TestMethod]
    [DynamicData(nameof(Heights))]
    public void Statue_is_exactly_as_high_as_requested(int height)
    {
        var (solid, hollow) = Statues.Of(height);

        solid.OccupiedSize().Height.Should().Be(height);
        hollow.OccupiedSize().Height.Should().Be(height);
    }

    [TestMethod]
    [DynamicData(nameof(Heights))]
    public void Statue_is_one_connected_piece(int height)
    {
        var (solid, hollow) = Statues.Of(height);

        AssertConnected(solid);
        AssertConnected(hollow);
    }

    [TestMethod]
    [DynamicData(nameof(Heights))]
    public void Four_paws_stand_on_the_ground(int height)
    {
        var grid = Statues.Of(height).Hollow;
        var pending = new HashSet<(int X, int Z)>(
            from x in Enumerable.Range(0, grid.Size.Width)
            from z in Enumerable.Range(0, grid.Size.Length)
            where grid[x, 0, z] != Material.Air
            select (x, z));
        var groundBlocks = pending.Count;
        var patches = new List<(bool Left, bool Front, int Blocks)>();

        while (pending.Count > 0)
        {
            var first = pending.First();
            var patch = new Stack<(int X, int Z)>([first]);
            var blocks = 0;
            pending.Remove(first);

            while (patch.TryPop(out var cell))
            {
                blocks++;

                foreach (var neighbor in new[] { (cell.X - 1, cell.Z), (cell.X + 1, cell.Z), (cell.X, cell.Z - 1), (cell.X, cell.Z + 1) })
                {
                    if (pending.Remove(neighbor))
                    {
                        patch.Push(neighbor);
                    }
                }
            }

            patches.Add((first.X + grid.OriginX < 0, first.Z + grid.OriginZ < 0, blocks));
        }

        var paws = patches.OrderByDescending(patch => patch.Blocks).Take(4).ToList();

        paws.Select(paw => (paw.Left, paw.Front)).Should().BeEquivalentTo([(true, true), (true, false), (false, true), (false, false)]);
        paws.Sum(paw => paw.Blocks).Should().BeGreaterThanOrEqualTo(groundBlocks * 98 / 100);
    }

    [TestMethod]
    [DynamicData(nameof(Heights))]
    public void Hollow_shell_is_closed_to_the_outside(int height)
    {
        var (solid, hollow) = Statues.Of(height);
        var (width, gridHeight, length) = hollow.Size;
        var (paddedWidth, paddedHeight, paddedLength) = (width + 2, gridHeight + 2, length + 2);
        var seen = new bool[paddedWidth * paddedHeight * paddedLength];
        var pending = new Stack<(int X, int Y, int Z)>();
        var leaks = 0;

        seen[0] = true;
        pending.Push((-1, -1, -1));

        while (pending.TryPop(out var cell))
        {
            for (var z = Math.Max(cell.Z - 1, -1); z <= Math.Min(cell.Z + 1, length); z++)
            {
                for (var y = Math.Max(cell.Y - 1, -1); y <= Math.Min(cell.Y + 1, gridHeight); y++)
                {
                    for (var x = Math.Max(cell.X - 1, -1); x <= Math.Min(cell.X + 1, width); x++)
                    {
                        var index = x + 1 + paddedWidth * (y + 1 + paddedHeight * (z + 1));

                        if (seen[index])
                        {
                            continue;
                        }

                        seen[index] = true;
                        var inGrid = x >= 0 && x < width && y >= 0 && y < gridHeight && z >= 0 && z < length;

                        if (inGrid && hollow[x, y, z] != Material.Air)
                        {
                            continue;
                        }

                        if (inGrid && solid[x, y, z] != Material.Air)
                        {
                            leaks++;
                        }

                        pending.Push((x, y, z));
                    }
                }
            }
        }

        hollow.CountMaterials().Values.Sum().Should().BeLessThan(solid.CountMaterials().Values.Sum());
        leaks.Should().Be(0);
    }

    [TestMethod]
    [DynamicData(nameof(Heights))]
    public void Eyes_nose_and_tongue_are_visible_from_the_front(int height)
    {
        var grid = Statues.Of(height).Hollow;
        var front = FrontBlocks(grid).ToList();
        var eyes = front.Where(block => PoodleProportions.Eye.DistanceFromCenter(block.Center.Mirrored()) < PoodleProportions.Eye.Radius).ToList();

        eyes.Should().Contain(block => block.Center.X < 0 && block.Material == Material.WhiteConcrete);
        eyes.Should().Contain(block => block.Center.X > 0 && block.Material == Material.WhiteConcrete);
        front.Should().Contain(block => PoodleProportions.Nose.Distance(block.Center.Mirrored()) < 0);
        front.Should().Contain(block => block.Material == Material.PinkTerracotta);
    }

    private static IEnumerable<(Point Center, Material Material)> FrontBlocks(VoxelGrid grid)
    {
        for (var x = 0; x < grid.Size.Width; x++)
        {
            for (var y = 0; y < grid.Size.Height; y++)
            {
                for (var z = 0; z < grid.Size.Length; z++)
                {
                    if (grid[x, y, z] != Material.Air)
                    {
                        yield return (grid.CellCenter(x, y, z), grid[x, y, z]);
                        break;
                    }
                }
            }
        }
    }

    private static void AssertConnected(VoxelGrid grid)
    {
        var start = grid.Cells.IndexOfAnyExcept(Material.Air);
        var reached = FloodFill.Reach(grid, start, solid: true).Count(seen => seen);

        reached.Should().Be(grid.CountMaterials().Values.Sum());
    }
}
