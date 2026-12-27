using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public abstract record CountTrait: Trait<PlaceContext>
{
    protected override bool Check(PlaceContext context)
    {
        return Accepts(context.IsFolder ? context.Types.Count : context.Folders.Count);
    }

    protected abstract bool Accepts(int count);
}
