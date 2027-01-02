using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Sentences;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class UnplacedTypeRule(SentenceWriter sentenceWriter): EngineRule
{
    public override IEnumerable<Finding> Check(EngineContext context)
    {
        (PlaceRule Rule, HasEvaluator Evaluator)[] stated = context.Rules.Stated<PlaceRule, HasEvaluator>().ToArray();
        return context.Places
            .Where(place => place.Placement.Concept is not IConceptResolver)
            .SelectMany(place => Refused(place, stated).Select(type => Finding(type, type.Location, $"No statement names type '{type.Name}', and place '{place.Name}' is {sentenceWriter.Write(place.Placement.Trait)}.", place.Placement.Trait)));
    }

    private static IEnumerable<TypeContext> Refused(PlaceContext place, (PlaceRule Rule, HasEvaluator Evaluator)[] stated)
    {
        TypeContext[] refused = place.Types.Concat(place.UnplacedTypes)
            .Select(place.TypeOf)
            .Where(type => !place.Placement.Trait.Permits(place, type))
            .ToArray();
        return refused.Where(type => !place.Contains(type.NamedTypeSymbol) || !IsNamed(place, type, stated));
    }

    private static bool IsNamed(PlaceContext place, TypeContext type, (PlaceRule Rule, HasEvaluator Evaluator)[] stated)
    {
        return place.Placement.Names(type.NamedTypeSymbol) || stated.Any(has => has.Rule.Selects(place.Place) && has.Evaluator.Selects(type));
    }
}
