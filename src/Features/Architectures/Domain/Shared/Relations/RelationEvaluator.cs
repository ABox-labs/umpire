using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationEvaluator(Relation Relation): Evaluator<TypeContext>
{
    protected override string Phrase => $"{GetType().Name} {Relation.Target.Text}";

    internal override object Topic => Relation.Target.Concepts[0];

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return [];
    }

    internal abstract bool Permits(TypeRelation typeRelation);

    private protected override bool Meets(TypeContext context)
    {
        return new TypeRelations(context).Read().Any(typeRelation => Permits(typeRelation) && Relation.Covers(typeRelation.Subject, typeRelation.Used));
    }
}
