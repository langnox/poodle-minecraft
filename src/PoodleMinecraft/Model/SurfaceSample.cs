namespace PoodleMinecraft.Model;

internal enum Part
{
    Coat,
    Eye,
    Nose,
    Tongue,
    Mouth
}

internal readonly record struct SurfaceSample(double Distance, Part Part, double Shade);
