using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationEvaluator(Relation Relation, Count? Count = null): CountedEvaluator<TypeContext, INamedTypeSymbol>(Count)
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

    private protected override Count? Expected => Count;

    protected override IEnumerable<INamedTypeSymbol> Matches(TypeContext context)
    {
        return context.Relations()
            .Where(typeRelation => Counts(typeRelation) && Relation.Covers(typeRelation.Subject, typeRelation.Used))
            .Select(typeRelation => typeRelation.Used.NamedTypeSymbol)
            .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default);
    }

    protected override Diagnostic WrongNumber(TypeContext context, int found, Count expected)
    {
        return Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, Word.ToLowerInvariant(), found, Relation.Target.Text, expected);
    }

    internal override Evaluator<TypeContext> For(Rule<TypeContext> rule)
    {
        return this with { Relation = Relation.For((TypeRule)rule) };
    }

    internal abstract bool Permits(TypeRelation typeRelation);

    private protected virtual bool Counts(TypeRelation typeRelation)
    {
        return true;
    }

    private protected override bool Meets(TypeContext context)
    {
        return context.Relations().Any(typeRelation => Permits(typeRelation) && Relation.Covers(typeRelation.Subject, typeRelation.Used));
    }
}
