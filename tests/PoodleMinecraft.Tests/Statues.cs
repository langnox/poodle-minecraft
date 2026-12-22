namespace PoodleMinecraft.Tests;

internal static class Statues
{
    private static readonly ConcurrentDictionary<int, Lazy<PoodleStatue>> Cache = new();

    internal static int[] Heights => [32, 48, 64, 96, 128, 192];

    internal static PoodleStatue Of(int height) =>
        Cache.GetOrAdd(height, key => new Lazy<PoodleStatue>(() => PoodleModelBuilder.Build(new PoodleOptions { Height = key }))).Value;
}
