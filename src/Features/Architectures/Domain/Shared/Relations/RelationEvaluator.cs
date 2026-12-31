using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationEvaluator(Relation Relation, ResultTrait? Result = null): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP023",
        "Wrong number of used types",
        "{0} type '{1}' {2} {3} {4}, and {4} must be {5}. Fix: change the number of {4} that '{1}' {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override string Phrase => $"{Word} {Relation.Target.Text}";

    internal override object Topic => Relation.Target.Concepts[0];

    internal bool IsDenial => Result is { AcceptsMatches: false };

    protected override ResultTrait? Expected => IsDenial ? null : Result;

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Relations()
            .Where(typeRelation => Match(typeRelation) && Relation.Covers(typeRelation.Subject, typeRelation.Used))
            .Select(typeRelation => typeRelation.Used)
            .DistinctBy(used => used.NamedTypeSymbol, SymbolEqualityComparer.Default);
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, Word.ToLowerInvariant(), matches.Count, Relation.Target.Text, expected)];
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
        return IsDenial ? !context.Relations().Any(Denies) : Matches(context).Any();
    }
}
