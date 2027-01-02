using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Sentences;

internal sealed class PlacementText(TraitText traitText, ArchitectureOptions architectureOptions)
{
    public IEnumerable<string> Write(Placement placement)
    {
        return Places(placement, string.Empty).Concat(Types(placement));
    }

    private IEnumerable<string> Places(Placement placement, string indent)
    {
        return placement.Children.SelectMany(child => Places(child, indent + "  ").Prepend($"{indent}- {Line(child)}"));
    }

    private IEnumerable<string> Types(Placement placement)
    {
        return placement.Resolvers
            .Where(resolver => !resolver.IsReplaced && Details(resolver).Any())
            .Select(resolver => $"- {Line(resolver)}");
    }

    private string Line(Placement placement)
    {
        string concept = English.WithArticle(placement.Type!.Noun());
        string place = placement.Concept is IConceptResolver ? $"{concept} type" : $"`{Path(placement)}`: {(placement.Group ? "each folder is " : string.Empty)}{concept}";
        return string.Concat(Details(placement).Prepend(place));
    }

    private string Path(Placement placement)
    {
        return architectureOptions.PlacementStrategy.Segment(placement.Options!) + (placement.Group ? "/*/" : "/");
    }

    private IEnumerable<string> Details(Placement placement)
    {
        string[] parents = placement.Concepts.Select(concept => concept.Noun()).Distinct().Skip(1).Select(English.WithArticle).ToArray();
        if(parents.Length > 0)
        {
            yield return $", which is also {English.List(parents, "and")}";
        }
        if(placement.Result is not null)
        {
            yield return $", {traitText.Write(placement.Result)}";
        }
        if(placement.Trait != architectureOptions.PlacementTrait)
        {
            yield return $", {traitText.Write(placement.Trait)}";
        }
        if(parents.Length > 0 && placement.Options!.ParentRules != Propagation.Apply)
        {
            yield return $"; {Inherited(placement.Options.ParentRules, parents)}";
        }
        string[] outer = placement.Outer().Select(place => place.Type!.Noun()).Select(English.WithArticle).ToArray();
        if(outer.Length > 0 && placement.Options!.OuterRules != Propagation.Apply)
        {
            yield return $"; {Inherited(placement.Options.OuterRules, outer)}";
        }
        if(placement.Children.Count > 0 && !placement.Options!.ApplyRulesToNested)
        {
            yield return "; its rules do not apply to the concepts in it";
        }
    }

    private static string Inherited(Propagation propagation, IReadOnlyList<string> concepts)
    {
        string rules = $"the rules of {English.List(concepts, "and")}";
        return propagation == Propagation.Ignore ? $"{rules} do not apply to it" : $"its rules replace {rules} on the same topic";
    }
}
