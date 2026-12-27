using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed class Selection
{
    private readonly List<Selector> selectors = new();
    private Func<Type, IReadOnlyList<Trait<TypeContext>>, Selector>? last;

    internal Selection()
    {
    }

    internal bool IsEmpty => selectors.Count == 0;

    internal string Text => string.Join(" ", selectors.Select(selector => selector.Text));

    internal IEnumerable<Trait<TypeContext>> AllTraits => selectors.SelectMany(selector => selector.AllTraits);

    internal Selection Add(Func<Type, IReadOnlyList<Trait<TypeContext>>, Selector> create, Type concept, IReadOnlyList<Trait<TypeContext>> traits)
    {
        last = create;
        selectors.Add(create(concept, traits));
        return this;
    }

    internal void Repeat(Operation operation, Type concept, IReadOnlyList<Trait<TypeContext>> traits)
    {
        selectors[^1] = selectors[^1].Join(operation, last!(concept, traits));
    }

    internal bool Selects(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return selectors.All(selector => selector.Selects(type, places, subject));
    }
}
