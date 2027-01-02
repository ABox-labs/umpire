using System.Collections;
using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Statements;

internal sealed class StatementWriter: FindingWriter
{
    public override int Order => 10;

    public override void Write(Finding finding)
    {
        if(finding.Rule is not null && Write(finding.Rule.Origin) is string statement)
        {
            finding.Append($"Broken Rule: {statement}");
        }
    }

    private string? Write(Rule rule)
    {
        return rule switch
        {
            PlacementRule placementRule => Write(placementRule.Placement),
            TypeRule { Selector: PlacementSelector selector, Written: NameEndsWithEvaluator evaluator } => Option(nameof(ConceptOptions.NameEndsWith), evaluator.Suffix, selector.Placement),
            TypeRule { Written: Evaluator<TypeContext> evaluator } typeRule => Write(typeRule.Selector, evaluator) + (typeRule.Limit is null ? string.Empty : $".{Write(typeRule.Limit)}") + In(rule.Author),
            PlaceRule { Written: Evaluator<PlaceContext> evaluator } placeRule => Write(placeRule.Selector, evaluator) + In(rule.Author),
            _ => null
        };
    }

    private static string Write(Placement placement)
    {
        if(placement.Result == placement.Options!.ResultTrait)
        {
            return Option(nameof(ConceptOptions.ResultTrait), placement.Result!, placement);
        }
        object?[] arguments = [placement.Type, placement.StatedTrait, placement.Result];
        return CSharp.Call(placement.Group ? "AddGroup" : "Add", arguments.OfType<object>().Select(Value).ToArray()) + In(placement.Author);
    }

    private static string Option(string name, object value, Placement placement)
    {
        return $"{name} = {CSharp.Write(Value(value))}{In(placement.Concept!.GetType())}";
    }

    private static string In(Type? author)
    {
        return $" in {author?.Name}";
    }

    private string Write<TContext>(Selector selector, Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        string same = evaluator.Last is ConnectionEvaluator { Same: Type type } ? "." + CSharp.Call("InSame", [type]) : string.Empty;
        return $"{Write(selector)}.{Write(evaluator)}{same}";
    }

    private string Write<TPart>(RulePart<TPart> part) where TPart : RulePart<TPart>
    {
        if(!part.IsJoined)
        {
            return Step(part is OfSubjectSelector ? "For" : part.Word, part);
        }
        return $"{Write(part.Left)}.{(part.Operation == Operation.Limit ? Write(part.Right) : Step(part.Operation.Name, part.Right))}";
    }

    private string Step<TPart>(string name, RulePart<TPart> part) where TPart : RulePart<TPart>
    {
        string step = CSharp.Call(name, Arguments(part).ToArray());
        return part is HasEvaluator has
            ? step + string.Concat(has.Named.Select(named => $".{CSharp.Call($"With{named.ConnectionKind.GetType().Name}", [named.Type])}"))
            : step;
    }

    private IEnumerable<object> Arguments<TPart>(RulePart<TPart> part) where TPart : RulePart<TPart>
    {
        object[] arguments = part.Arguments.SelectMany(Argument).ToArray();
        if(part is not RelationEvaluator relationEvaluator)
        {
            return arguments;
        }
        object[] target = Arguments(relationEvaluator.Relation.Target).ToArray();
        return [target[0], .. arguments, .. target.Skip(1)];
    }

    private static IEnumerable<object> Argument(KeyValuePair<string, object> argument)
    {
        return argument.Value switch
        {
            ConnectionKind or Relation => [],
            IEnumerable values and not string => values.Cast<object>().Select(Value),
            int value when argument.Key == nameof(ConnectionEvaluator.At) => [new CSharp.Code($"at: {value}")],
            object value => [Value(value)]
        };
    }

    private static object Value(object value)
    {
        return value switch
        {
            RulePart trait => new CSharp.Code(Trait(trait)),
            _ => value
        };
    }

    private static string Trait(RulePart trait)
    {
        if(trait.Operation is not Operation operation)
        {
            return trait.Word;
        }
        if(operation == Operation.Not)
        {
            return $"!{Operand(trait.Operands[0], operation)}";
        }
        return string.Join(operation == Operation.And ? " & " : " | ", trait.Operands.Select(operand => Operand(operand, operation)));
    }

    private static string Operand(RulePart trait, Operation outer)
    {
        return trait.Operation is null || trait.Operation == Operation.Not || trait.Operation == outer ? Trait(trait) : $"({Trait(trait)})";
    }
}
