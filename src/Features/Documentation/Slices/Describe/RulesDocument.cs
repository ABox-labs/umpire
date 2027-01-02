using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Sentences;

namespace ABox.Umpire.Documentation.Describe;

internal sealed class RulesDocument(string title, Definition definition, ArchitectureOptions architectureOptions)
{
    private readonly SentenceWriter sentenceWriter = new();

    public string Write()
    {
        string[] rules = Rules().ToArray();
        IEnumerable<string> lines = [$"# {title}", .. Section("Concepts", Places().Concat(Types())), .. rules, .. Section("All concepts", Terms(rules).Concat(Defaults()))];
        return string.Join('\n', lines);
    }

    private IEnumerable<string> Rules()
    {
        return definition.Written.Of<Rule>()
            .Where(rule => rule.Subjects.Count > 0)
            .GroupBy(rule => rule.Subjects[0].Noun())
            .SelectMany(rules => Section(rules.Key, rules.Select(rule => $"- {sentenceWriter.Write(rule)}")));
    }

    private static IEnumerable<string> Section(string heading, IEnumerable<string> lines)
    {
        string[] content = lines.ToArray();
        return content.Length == 0 ? [] : [string.Empty, $"## {heading}", string.Empty, .. content];
    }

    private IEnumerable<string> Places()
    {
        return Places(definition.Placement, string.Empty);
    }

    private IEnumerable<string> Places(Placement placement, string indent)
    {
        return placement.Children.SelectMany(child => Places(child, indent + "  ").Prepend($"{indent}- {Line(child)}"));
    }

    private IEnumerable<string> Types()
    {
        return definition.Placement.Resolvers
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
            yield return $", {sentenceWriter.Write(placement.Result)}";
        }
        if(placement.Trait != architectureOptions.PlacementTrait)
        {
            yield return $", {sentenceWriter.Write(placement.Trait)}";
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

    private static IEnumerable<string> Terms(IReadOnlyList<string> rules)
    {
        if(rules.Any(rule => rule.Contains(" can use ", StringComparison.Ordinal)))
        {
            yield return "- \"Can use\" does not permit a type to expose the other type.";
        }
        if(rules.Any(rule => rule.Contains(" can expose ", StringComparison.Ordinal)))
        {
            yield return "- \"Can expose\" also permits a use.";
        }
    }

    private IEnumerable<string> Defaults()
    {
        yield return "- A concept also has the rules of the concept that it is in, and of each concept after \"which is also\", if its line does not say something else.";
        if(architectureOptions.DefaultUse == Verdict.Allowed)
        {
            yield return "- A type can use all types that no rule limits.";
            yield break;
        }
        yield return "- A type must not use a type of another concept, if no rule permits it.";
        if(architectureOptions.DefaultPassedOnUse == Verdict.Allowed)
        {
            yield return "- A type can also use, but not expose, the types that its permitted types expose.";
        }
    }
}
