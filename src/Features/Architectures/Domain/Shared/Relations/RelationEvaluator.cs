using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationEvaluator(Relation Relation): Evaluator<TypeContext>
{
    protected override string Phrase => $"{Word} {Relation.Target.Text}";

    internal override object Topic => Relation.Target.Concepts[0];

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return [];
    }

    internal override Evaluator<TypeContext> For(Rule<TypeContext> rule)
    {
        return this with { Relation = Relation.For((TypeRule)rule) };
    }

    internal abstract bool Permits(TypeRelation typeRelation);

    private protected override bool Meets(TypeContext context)
    {
        return context.Relations().Any(typeRelation => Permits(typeRelation) && Relation.Covers(typeRelation.Subject, typeRelation.Used));
    }
}
