using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Sentences;

internal sealed class EvaluatorText(TraitText traitText, SelectorText selectorText)
{
    public string Write<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        if(!evaluator.IsJoined)
        {
            return $"{Start(evaluator)} {Object(evaluator)}";
        }
        Evaluator<TContext>[] parts = evaluator.Parts(evaluator.Operation).ToArray();
        string start = Start(evaluator);
        bool isShared = parts.All(part => !part.IsJoined && Start(part) == start);
        bool isNegative = Modal(evaluator) == "must not";
        string[] objects = parts.Select(Object).ToArray();
        if(evaluator.Operation == Operation.Nor)
        {
            return isShared && !isNegative
                ? $"{Start(evaluator, "must not")} {English.List(objects, "or")}"
                : $"must meet none of these: {string.Join("; ", parts.Select(Nested))}";
        }
        if(!isShared)
        {
            return English.List(parts.Select(Nested).ToArray(), evaluator.Operation.Name);
        }
        if(!isNegative)
        {
            return $"{start} {English.List(objects, evaluator.Operation.Name)}";
        }
        return evaluator.Operation == Operation.And ? $"{start} {English.List(objects, "or")}" : $"{start} both {English.List(objects, "and")}";
    }

    private string Nested<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        return evaluator.IsJoined ? $"({Write(evaluator)})" : Write(evaluator);
    }

    private string Start<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        return Start(evaluator, Modal(evaluator));
    }

    private string Start<TContext>(Evaluator<TContext> evaluator, string modal) where TContext : IRuleContext
    {
        return evaluator.SentenceText is null ? $"{modal} {Verb(evaluator)}" : modal;
    }

    private string Modal<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        return Predicate.Of(evaluator.Word).IsNegative || IsNegated(evaluator) ? "must not" : traitText.Modal(evaluator.Expected);
    }

    private string Verb<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        return evaluator is ExposesEvaluator && Modal(evaluator) != "can" ? "use" : Predicate.Of(evaluator.Word).Verb;
    }

    private string Object<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        string text = evaluator.SentenceText is null
            ? Predicate.Of(evaluator.Word).With(Target(evaluator), English.Values(evaluator.Arguments))
            : evaluator.SentenceText + Filter(evaluator);
        return text + Limits(evaluator);
    }

    private string? Target<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        string? determiner = traitText.Determiner(evaluator.Expected);
        if(evaluator is RelationEvaluator relationEvaluator)
        {
            return selectorText.Write(relationEvaluator.Relation.Target, "type", determiner);
        }
        if(Argument<Type>(evaluator.Arguments) is Type type)
        {
            return English.Count(determiner, $"{type.Noun()} type") + Filter(evaluator);
        }
        FilterTrait? trait = Argument<FilterTrait>(evaluator.Arguments);
        return trait is null ? null : traitText.Write(IsNegated(evaluator) ? !trait : trait);
    }

    private string? Filter<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        return Argument<Type>(evaluator.Arguments) is null ? null : traitText.Clause(Argument<FilterTrait>(evaluator.Arguments), "type");
    }

    private static string Limits<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        return evaluator switch
        {
            HasEvaluator has => string.Concat(has.Named.Select(named => $", with {English.WithArticle($"{named.Type.Noun()} type")} as {English.WithArticle(English.Split(named.ConnectionKind.GetType().Name))}")),
            ConnectionEvaluator { Same: Type same } => $" in the same {same.Name}",
            _ => string.Empty
        };
    }

    private static bool IsNegated<TContext>(Evaluator<TContext> evaluator) where TContext : IRuleContext
    {
        return Argument<Type>(evaluator.Arguments) is null && Argument<FilterTrait>(evaluator.Arguments)?.Operation == Operation.Not;
    }

    private static TArgument? Argument<TArgument>(IEnumerable<KeyValuePair<string, object>> arguments) where TArgument : class
    {
        return arguments.Select(argument => argument.Value).OfType<TArgument>().FirstOrDefault();
    }
}
