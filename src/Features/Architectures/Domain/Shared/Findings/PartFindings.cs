using ABox.Umpire.Architectures.Engine;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Findings;

internal sealed class PartFindings
{
    public void Write(Finding finding)
    {
        foreach(FindingSource source in Sources(finding).SelectMany(source => Leaves(source.Part).Select(part => source with { Part = part })).Distinct())
        {
            Write(finding, source);
        }
    }

    private static IEnumerable<FindingSource> Sources(Finding finding)
    {
        Selector? selector = finding.Rule switch
        {
            TypeRule typeRule => typeRule.Selector,
            PlaceRule placeRule => placeRule.Selector,
            _ => null
        };
        return selector is null ? finding.Sources : finding.Sources.Append(new FindingSource(selector, finding.Subject));
    }

    private static void Write(Finding finding, FindingSource source)
    {
        switch(source)
        {
            case { Part: Evaluator<TypeContext> evaluator, Context: TypeContext context }:
                evaluator.WriteFinding(finding, context);
                break;
            case { Part: Evaluator<PlaceContext> evaluator, Context: PlaceContext context }:
                evaluator.WriteFinding(finding, context);
                break;
            case { Part: Selector selector }:
                selector.WriteFinding(finding);
                break;
            case { Part: FilterTrait trait }:
                trait.WriteFinding(finding);
                break;
            case { Part: PlacementTrait trait }:
                trait.WriteFinding(finding);
                break;
            case { Part: ResultTrait trait }:
                trait.WriteFinding(finding);
                break;
            case { Part: EngineRule engineRule }:
                engineRule.WriteFinding(finding);
                break;
        }
    }

    private static IEnumerable<object> Leaves(object part)
    {
        return part switch
        {
            RelationEvaluator { IsJoined: false } evaluator => Leaves<Evaluator<TypeContext>>(evaluator).Concat(Leaves(evaluator.Relation.Target)),
            Evaluator<TypeContext> evaluator => Leaves<Evaluator<TypeContext>>(evaluator),
            Evaluator<PlaceContext> evaluator => Leaves<Evaluator<PlaceContext>>(evaluator),
            Selector selector => Leaves<Selector>(selector),
            FilterTrait trait => Leaves<FilterTrait>(trait),
            PlacementTrait trait => Leaves<PlacementTrait>(trait),
            ResultTrait trait => Leaves<ResultTrait>(trait),
            EngineRule => [part],
            _ => []
        };
    }

    private static IEnumerable<object> Leaves<TPart>(RulePart<TPart> part) where TPart : RulePart<TPart>
    {
        return part.IsJoined
            ? Leaves((object)part.Left).Concat(Leaves((object)part.Right))
            : part.Arguments.SelectMany(argument => Leaves(argument.Value)).Prepend(part);
    }
}
