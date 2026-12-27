using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Closed: Trait<PlaceContext>
{
    protected override bool Check(PlaceContext context)
    {
        return context.UnplacedTypes.Count == 0;
    }
}
