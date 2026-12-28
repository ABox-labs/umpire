using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public abstract record CountTrait: Trait<PlaceContext>
{
    internal override object Topic => typeof(CountTrait);

    protected override bool Check(PlaceContext context)
    {
        return Accepts(context.IsGroup ? context.Places.Count : context.Types.Count);
    }

    protected abstract bool Accepts(int count);
}
