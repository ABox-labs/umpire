namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record DeniesEvaluator(Relation Relation): RelationEvaluator(Relation)
{
    internal override bool Permits(TypeRelation typeRelation)
    {
        return false;
    }

    internal IEnumerable<TypeRelation> Limited(TypeContext context)
    {
        return context.Relations().Where(typeRelation => Relation.Limits(typeRelation.Subject, typeRelation.Used));
    }

    private protected override bool Meets(TypeContext context)
    {
        return !Limited(context).Any();
    }
}
