namespace PoodleMinecraft.Model;

internal static class Noise
{
    private const int Seed = 20417;

    internal static double Value(int x, int y, int z, int salt) => (Hash(x, y, z, salt) & 65535) / 65536.0;

    private static uint Hash(int x, int y, int z, int salt)
    {
        unchecked
        {
            var hash = x * 374761393 ^ y * 668265263 ^ z * 1440662683 ^ (salt + Seed) * 1274126177;
            hash = (hash ^ (hash >>> 13)) * 1103515245;
            hash = (hash ^ (hash >>> 16)) * 668265263;
            return (uint)(hash ^ (hash >>> 15));
        }
    }
}
