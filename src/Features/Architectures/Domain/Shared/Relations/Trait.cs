using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public abstract record Trait: RulePart<Trait>, ITypeFilter
{
    public static Trait operator &(Trait left, Trait right) => left.Join(Operation.And, right);

    public static Trait operator |(Trait left, Trait right) => left.Join(Operation.Or, right);

    public static Trait operator !(Trait trait) => new NotTrait(trait);

    internal virtual object Topic => this;

    public bool Matches(TypeContext context)
    {
        if(!IsJoined)
        {
            return Check(context);
        }
        return Operation.Holds(Parts(Operation).Select(trait => trait.Matches(context)));
    }

    internal bool? Reaches(Place place, Type asked)
    {
        if(!IsJoined)
        {
            return Includes(place, asked);
        }
        return Operation.HoldsIfKnown(Parts(Operation).Select(trait => trait.Reaches(place, asked)).ToArray());
    }

    internal virtual bool? Includes(Place place, Type asked)
    {
        return null;
    }

    protected abstract bool Check(TypeContext context);
}
