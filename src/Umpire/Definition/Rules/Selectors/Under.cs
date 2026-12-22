using Umpire.Definition.Conditions;

namespace Umpire.Definition.Rules.Selectors;

public sealed record Under(Type Concept): Condition<SelectorContext>
{
    public override string Text => $"under {Concept.Name}";

    public override bool Fits(SelectorContext context)
    {
        return context.Place.Of(Concept) is not null;
    }
}
