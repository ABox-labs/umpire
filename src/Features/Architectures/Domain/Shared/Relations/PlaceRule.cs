using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class PlaceRule: ConceptRule<PlaceContext>
{
    internal PlaceRule(Selector selector)
    {
        Selector = selector;
    }

    internal Selector Selector
    {
        get;
    }

    private protected override string Described => Selector.Describe("place");

    private protected override IReadOnlyList<Type> Concepts => Selector.Concepts;

    internal bool Selects(Place place)
    {
        return !place.Placement.IsReplaced && Selector.Reaches(place) != false;
    }

    private protected override IEnumerable<IFindingPart> Parts => [Selector];

    private protected override string Title(IRuleContext subject)
    {
        return subject.Title + Selector.Clause("place");
    }

    private protected override bool Selects(PlaceContext context)
    {
        return !context.IsGroup && Selects(context.Place);
    }

    private protected override PlaceContext Narrow(PlaceContext context)
    {
        return context with { Types = context.Types.Where(type => Selector.Selects(context.TypeOf(type), context.TypeOf(type))).ToArray() };
    }

    private protected override IEnumerable<Rule<PlaceContext>> Divide(Evaluator<PlaceContext> evaluator)
    {
        return Selector.Split().Select(part => new PlaceRule(part) { Evaluator = evaluator });
    }
}
