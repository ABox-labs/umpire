using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Sentences;

internal sealed class SentenceWriter
{
    private readonly TraitText traitText = new();
    private readonly SelectorText selectorText;
    private readonly EvaluatorText evaluatorText;

    public SentenceWriter()
    {
        selectorText = new SelectorText(traitText);
        evaluatorText = new EvaluatorText(traitText, selectorText);
    }

    public string Write(Rule rule)
    {
        string subject = rule switch
        {
            TypeRule typeRule => selectorText.Write(typeRule.Selector, "type"),
            PlaceRule placeRule => selectorText.Write(placeRule.Selector, "place"),
            _ => throw Unknown(rule)
        };
        return $"{English.Capitalize(subject)} {Requirement(rule)}.";
    }

    public string Write(Rule rule, IRuleContext subject)
    {
        string title = rule switch
        {
            TypeRule { Subjects: [Type concept] } => $"{concept.Noun()} type '{subject.Name}'",
            PlaceRule placeRule => Write(subject) + selectorText.Clause(placeRule.Selector, "place"),
            _ => Write(subject)
        };
        return $"{title} {Requirement(rule)}.";
    }

    public string Write(IRuleContext subject)
    {
        string noun = subject is PlaceContext place ? place.IsGroup ? "group" : "place" : "type";
        return $"{subject.ConceptName} {noun} '{subject.Name}'";
    }

    public string Write(Type concept)
    {
        return concept.Noun();
    }

    public IEnumerable<string> Write(Placement placement, ArchitectureOptions architectureOptions)
    {
        return new PlacementText(traitText, architectureOptions).Write(placement);
    }

    public string Write<TTrait>(Trait<TTrait> trait) where TTrait : Trait<TTrait>
    {
        return traitText.Write(trait);
    }

    private string Requirement(Rule rule)
    {
        return rule switch
        {
            PlacementRule { Placement: Placement placement } => $"{traitText.Modal(placement.Result)} have {English.Count(traitText.Determiner(placement.Result), placement.Group ? "place" : "type")}",
            TypeRule { Bound: Evaluator<TypeContext> evaluator } => evaluatorText.Write(evaluator),
            PlaceRule { Bound: Evaluator<PlaceContext> evaluator } => evaluatorText.Write(evaluator),
            _ => throw Unknown(rule)
        };
    }

    private static InvalidOperationException Unknown(Rule rule)
    {
        return new InvalidOperationException($"No sentence for rule '{rule.GetType().Name}'.");
    }
}
