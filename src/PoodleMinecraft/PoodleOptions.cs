namespace PoodleMinecraft;

internal sealed record PoodleOptions
{
    internal const int MinimumHeight = 32;
    internal const int MaximumHeight = 192;

    internal int Height
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinimumHeight);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaximumHeight);
            field = value;
        }
    } = MinimumHeight;

    internal static PoodleOptions? Parse(string[] args) => args switch
    {
        [] => new PoodleOptions(),
        ["--height", var text] when int.TryParse(text, out var height) && height is >= MinimumHeight and <= MaximumHeight => new PoodleOptions { Height = height },
        _ => null
    };
}
