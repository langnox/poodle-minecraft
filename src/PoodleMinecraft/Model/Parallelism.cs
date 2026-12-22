namespace PoodleMinecraft.Model;

internal static class Parallelism
{
    private const int MaxWorkers = 8;

    internal static readonly ParallelOptions Options = new() { MaxDegreeOfParallelism = Math.Min(MaxWorkers, Environment.ProcessorCount) };
}
