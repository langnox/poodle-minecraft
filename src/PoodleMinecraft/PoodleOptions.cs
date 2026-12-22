namespace PoodleMinecraft;

internal sealed record PoodleOptions
{
    internal const int MinimumHeight = 32;
    internal const int MaximumHeight = 192;
    internal const int MaximumHeightOnSite = 72;
    internal const int DefaultHeight = 48;
    internal const int DefaultShellThickness = 3;

    internal int Height
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinimumHeight);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaximumHeight);
            field = value;
        }
    } = DefaultHeight;

    internal int ShellThickness
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    } = DefaultShellThickness;

    internal static PoodleOptions? Parse(string[] args) => args switch
    {
        [] => new PoodleOptions(),
        ["--height", var text] when int.TryParse(text, out var height) && height is >= MinimumHeight and <= MaximumHeightOnSite => new PoodleOptions { Height = height },
        _ => null
    };
}
