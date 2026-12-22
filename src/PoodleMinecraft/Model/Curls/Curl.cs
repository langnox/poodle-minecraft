namespace PoodleMinecraft.Model.Curls;

internal sealed record Curl
{
    internal required Point Center { get; init; }

    internal required Point Major { get; init; }

    internal required Point Minor { get; init; }

    internal required Point Normal { get; init; }

    internal required double Radius { get; init; }

    internal required double Lift { get; init; }

    internal required double Turns { get; init; }

    internal required int Hand { get; init; }

    internal required double Start { get; init; }
}
