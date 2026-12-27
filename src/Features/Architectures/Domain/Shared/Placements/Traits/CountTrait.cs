using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public abstract record CountTrait: Trait<PlaceContext>
{
    public override bool Matches(PlaceContext context)
    {
        return Accepts(context.Placement.Group ? context.Folders.Count : context.Types.Count);
    }

    protected abstract bool Accepts(int count);
}
