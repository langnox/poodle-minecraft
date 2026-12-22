if (PoodleOptions.Parse(args) is not { } options)
{
    Console.Error.WriteLine($"Usage: dotnet run --project src/PoodleMinecraft -- [--height {PoodleOptions.MinimumHeight}..{PoodleOptions.MaximumHeightOnSite}]");

    return 1;
}

var builder = new PoodleWorldBuilder(options);
var world = builder.Build();
var outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "output");

Directory.CreateDirectory(outputDirectory);

Console.WriteLine($"Poodle height: {options.Height} blocks");
Console.WriteLine(McWorldWriter.Write(outputDirectory, "Poodle", world, builder.Layout.Spawn));

return 0;
