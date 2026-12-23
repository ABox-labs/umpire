using ABox.Umpire.Definition.Conditions;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules.Selectors;

namespace ABox.Umpire.Definition.Rules;

public sealed class Selector
{
    private Condition<SelectorContext> concepts;
    private Condition<SelectorContext>? limits;

    internal Selector(Type concept)
    {
        concepts = new Is(concept);
    }

    internal string Text => limits is null ? concepts.Text : $"{concepts.Text} {limits.Text}";

    internal void Widen(Type concept)
    {
        concepts |= new Is(concept);
    }

    internal void Narrow(Condition<SelectorContext> limit)
    {
        limits = limits is null ? limit : limits & limit;
    }

    internal bool Contains(Place place)
    {
        return place.Path().Any(parent => Matches(parent, parent));
    }

    internal bool Matches(Place place, Place subject)
    {
        SelectorContext selectorContext = new(place, subject);
        return concepts.Fits(selectorContext) && (limits is null || limits.Fits(selectorContext));
    }
}
