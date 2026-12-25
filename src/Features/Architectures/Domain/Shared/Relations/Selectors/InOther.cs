using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules.Conditions;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record InOther(Type Concept): Condition<SelectorContext>
{
    public override string Text => $"in other {Concept.Name}";

    public override bool Fits(SelectorContext context)
    {
        return context.Place.Of(Concept) is Place place && context.Subject.Of(Concept) is Place subject && place.Address != subject.Address;
    }
}
