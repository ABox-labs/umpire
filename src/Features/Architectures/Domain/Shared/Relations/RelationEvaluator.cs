using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationEvaluator(Relation Relation): Evaluator<TypeContext>
{
    public override string Text => $"{GetType().Name} {Relation.TargetText}";

    internal override bool CoversNested => true;

    public override IEnumerable<Diagnostic> Findings(TypeContext context)
    {
        return [];
    }

    internal abstract bool Permits(TypeRelation typeRelation);

    internal override bool IsMet(TypeContext context)
    {
        return new TypeRelations(context).Read().Any(typeRelation => Permits(typeRelation) && Relation.Covers(typeRelation.Subject, typeRelation.Used));
    }
}
