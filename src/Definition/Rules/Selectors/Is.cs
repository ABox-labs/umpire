using ABox.Umpire.Definition.Conditions;

namespace ABox.Umpire.Definition.Rules.Selectors;

public sealed record Is(Type Concept): Condition<SelectorContext>
{
    public override string Text => Concept.Name;

    public override bool Fits(SelectorContext context)
    {
        return context.Place.Concept == Concept;
    }
}
