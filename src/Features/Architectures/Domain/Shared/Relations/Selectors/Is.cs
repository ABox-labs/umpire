using ABox.Umpire.Architectures.Rules.Conditions;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Is(Type Concept): Condition<SelectorContext>
{
    public override string Text => Concept.Name;

    public override bool Fits(SelectorContext context)
    {
        return context.Place.Concept == Concept;
    }
}
