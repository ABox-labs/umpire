using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Exclusive: Trait<PlaceContext>
{
    public override bool Matches(PlaceContext context)
    {
        return context.UnplacedTypes.Count == 0;
    }
}
