using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class PlaceRule: ConceptRule<PlaceContext>
{
    private readonly Selector selector;

    internal PlaceRule(Selector selector)
    {
        this.selector = selector;
    }

    private protected override string Scope => selector.Code;

    private protected override string Described => selector.Describe("place");

    private protected override IReadOnlyList<Type> Concepts => selector.Concepts;

    internal bool Selects(Place place)
    {
        return !place.Placement.IsReplaced && selector.Reaches(place) != false;
    }

    private protected override string Title(IRuleContext subject)
    {
        return subject.Title + selector.Clause("place");
    }

    private protected override bool Selects(PlaceContext context)
    {
        return !context.IsGroup && Selects(context.Place);
    }

    private protected override PlaceContext Narrow(PlaceContext context)
    {
        return context with { Types = context.Types.Where(type => selector.Selects(context.TypeOf(type), context.TypeOf(type))).ToArray() };
    }

    private protected override IEnumerable<Rule<PlaceContext>> Parts(Evaluator<PlaceContext> evaluator)
    {
        return selector.Split().Select(part => new PlaceRule(part) { Evaluator = evaluator });
    }
}
