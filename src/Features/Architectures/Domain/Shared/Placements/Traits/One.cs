using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record One: Trait<PlaceContext>
{
    public override bool Matches(PlaceContext context)
    {
        return context.Count == 1;
    }
}
