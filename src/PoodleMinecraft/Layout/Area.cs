namespace PoodleMinecraft.Layout;

internal readonly record struct Area(int MinX, int MinZ, int MaxX, int MaxZ)
{
    internal bool Contains(Area other) =>
        other.MinX >= MinX && other.MinZ >= MinZ && other.MaxX <= MaxX && other.MaxZ <= MaxZ;

    internal double DistanceTo(int x, int z)
    {
        var distanceX = Math.Max(Math.Max(MinX - x, x - MaxX), 0);
        var distanceZ = Math.Max(Math.Max(MinZ - z, z - MaxZ), 0);

        return Math.Sqrt(distanceX * distanceX + distanceZ * distanceZ);
    }

    internal Area Expand(int blocks) => new(MinX - blocks, MinZ - blocks, MaxX + blocks, MaxZ + blocks);

    internal Area ToWholeChunks() => new(MinX & ~15, MinZ & ~15, MaxX | 15, MaxZ | 15);
}
