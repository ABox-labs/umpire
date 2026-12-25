using ABox.Umpire.Architectures.Rules.Conditions;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Under(Type Concept): Condition<SelectorContext>
{
    public override string Text => $"under {Concept.Name}";

    public override bool Fits(SelectorContext context)
    {
        return context.Place.Of(Concept) is not null;
    }
}
