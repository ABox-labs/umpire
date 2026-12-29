using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

internal sealed record Count(Trait<PlaceContext>? Trait)
{
    public IEnumerable<Trait<PlaceContext>> Unmet(PlaceContext context)
    {
        return Traits().Parts(Operation.And).Where(trait => !trait.Matches(context));
    }

    private Trait<PlaceContext> Traits()
    {
        if(Trait is null)
        {
            return new Required();
        }
        return Trait.Includes<CountTrait>() ? Trait : Trait & new Required();
    }
}
