using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Open: Trait<PlaceContext>
{
    protected override bool Check(PlaceContext context)
    {
        return true;
    }
}
