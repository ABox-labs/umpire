using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Findings;

internal sealed class PartFindings
{
    public void Write(Finding finding)
    {
        foreach(FindingSource source in Sources(finding).SelectMany(source => Leaves(source.Part).Select(part => source with { Part = part })))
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
        }
    }

    private static IEnumerable<object> Leaves(object part)
    {
        return part switch
        {
            RulePart { Operands: { Count: > 0 } operands } => operands.SelectMany(Leaves),
            RulePart single => single.Arguments.SelectMany(argument => Leaves(argument.Value)).Prepend(single),
            Relation relation => Leaves(relation.Target),
            _ => []
        };
    }
}
