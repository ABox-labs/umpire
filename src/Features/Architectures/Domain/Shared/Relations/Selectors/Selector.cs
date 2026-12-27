using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record Selector
{
    public abstract string Text
    {
        get;
    }

    internal abstract IEnumerable<Trait<TypeContext>> AllTraits
    {
        get;
    }

    internal virtual Selector Join(Operation operation, Selector selector)
    {
        return new JoinedSelector(operation, [this, selector]);
    }

    internal abstract bool Selects(TypeContext type, IReadOnlyList<Place> places, TypeContext subject);
}
