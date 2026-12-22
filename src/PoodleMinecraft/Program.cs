if (PoodleOptions.Parse(args) is not { } options)
{
    Console.Error.WriteLine($"Usage: dotnet run --project src/PoodleMinecraft -- [--height {PoodleOptions.MinimumHeight}..{PoodleOptions.MaximumHeight}]");

    return 1;
}

Console.WriteLine($"Poodle height: {options.Height} blocks");

return 0;
