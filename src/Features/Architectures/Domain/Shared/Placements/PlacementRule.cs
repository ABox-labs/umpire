using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Placements;

internal sealed class PlacementRule(Placement placement): Rule<PlaceContext>
{
    internal Placement Placement => placement;

    internal override string Sentence
    {
        get
        {
            string subject = English.Capitalize(placement.Type!.Noun(placement.Group ? "group" : "place"));
            return $"{subject} {Requirement}.";
        }
    }

    private string Requirement => $"{placement.Result!.Modal} have {English.Count(placement.Result.Determiner, placement.Group ? "place" : "type")}";

    private protected override string Describe(IRuleContext subject)
    {
        return $"{subject.Title} {Requirement}";
    }

    internal override bool Covers(PlaceContext context)
    {
        return context.Placement == placement && context.IsGroup == placement.Group;
    }
}
