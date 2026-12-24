using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Descriptors;

public sealed record Open(): Descriptor<PlaceContext>()
{
    public override bool Fits(PlaceContext context)
    {
        return true;
    }
}
