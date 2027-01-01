using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Walk.Traits;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record UsesEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    protected override string Verb => "use";

    private protected override string PermittedVerb => "use, but not expose,";

    private protected override bool Match(TypeRelation typeRelation)
    {
        return !typeRelation.Has<Exposed>();
    }
}
