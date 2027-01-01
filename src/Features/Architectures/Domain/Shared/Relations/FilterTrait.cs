using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public abstract record FilterTrait: Trait<FilterTrait>, ITypeFilter
{
    public static FilterTrait operator &(FilterTrait left, FilterTrait right) => left.Join(Operation.And, right);

    public static FilterTrait operator |(FilterTrait left, FilterTrait right) => left.Join(Operation.Or, right);

    public static FilterTrait operator !(FilterTrait trait) => trait.Operation == Operation.Not ? trait.Left! : trait.Join(Operation.Not, trait);

    internal bool IncludesNested => IsJoined ? Parts(Operation).Any(trait => trait.IncludesNested) : ReplacesSettings;

    private protected virtual bool ReplacesSettings => false;

    internal object Topic => Operation == Operation.Not ? Left! : this;

    internal string Clause(string noun)
    {
        return noun == "type" ? $" that is {Sentence}" : $", for types that are {Sentence},";
    }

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
