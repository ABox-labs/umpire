using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationEvaluator(Relation Relation, ResultTrait? Result = null): Evaluator<TypeContext>
{
    private protected override string Target => Relation.Target.Describe("type", Result?.Determiner);

    internal override IEnumerable<KeyValuePair<string, object>> Inputs
    {
        get
        {
            KeyValuePair<string, object>[] target = Relation.Target.Inputs.ToArray();
            return [.. target.Take(1), .. base.Inputs, .. target.Skip(1)];
        }
    }

    internal override object Topic => Relation.Target.Concepts[0];

    internal bool IsDenial => Result is { AcceptsMatches: false };

    protected override ResultTrait? Expected => Result;

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return Concerned(context)
            .Select(typeRelation => typeRelation.Used)
            .DistinctBy(used => used.NamedTypeSymbol, SymbolEqualityComparer.Default);
    }

    protected override IEnumerable<Finding> Report(TypeContext context, IReadOnlyList<IRuleContext> matches)
    {
        return IsDenial
            ? Concerned(context).OnePerLine().Select(line => new Finding(context, line.Location, [line.Relation.Used]))
            : base.Report(context, matches);
    }

    internal override Evaluator<TypeContext> For(Rule<TypeContext> rule)
    {
        return this with { Relation = Relation.For((TypeRule)rule) };
    }

    internal override Evaluator<TypeContext> WithDefault(ResultTrait defaultResult)
    {
        return Result is null ? this with { Result = defaultResult } : this;
    }

    internal bool Permits(TypeRelation typeRelation)
    {
        return !IsDenial && Match(typeRelation);
    }

    internal bool Denies(TypeRelation typeRelation)
    {
        return IsDenial && Match(typeRelation) && Relation.Limits(typeRelation.Subject, typeRelation.Used);
    }

    private protected abstract bool Match(TypeRelation typeRelation);

    private protected override bool Meets(TypeContext context)
    {
        return Concerned(context).Any() != IsDenial;
    }

    private IEnumerable<TypeRelation> Concerned(TypeContext context)
    {
        return context.Relations().Where(IsDenial ? Denies : typeRelation => Match(typeRelation) && Relation.Covers(typeRelation.Subject, typeRelation.Used));
    }
}
