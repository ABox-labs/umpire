using ABox.Umpire.Architectures.Rules.Traits;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record DeniesEvaluator(Relation Relation): ExposesEvaluator(Relation, new Forbidden());
