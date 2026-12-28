using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

internal sealed class Permissions(IReadOnlyList<RelationEvaluator> relationEvaluators, Verdict defaultPassedOnUse)
{
    private readonly Trait<TypeContext>[] traits = relationEvaluators.SelectMany(relationEvaluator => relationEvaluator.Relation.Traits()).Distinct().ToArray();
    private readonly Dictionary<TypeKind, HashSet<TypeKind>> passedOn = new();
    private TypeContext[]? examples;

    public bool Permits(TypeRelation typeRelation)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator.Permits(typeRelation) && relationEvaluator.Relation.Covers(typeRelation.Subject, typeRelation.Used)) || (!typeRelation.IsExposed && IsPassedOn(typeRelation));
    }

    public bool IsDenied(TypeContext subject, TypeContext used)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator is Denies && relationEvaluator.Relation.Limits(subject, used));
    }

    private bool IsPassedOn(TypeRelation typeRelation)
    {
        if(defaultPassedOnUse == Verdict.Denied)
        {
            return false;
        }
        TypeKind subject = Kind(typeRelation.Subject);
        if(!passedOn.TryGetValue(subject, out HashSet<TypeKind>? reached))
        {
            reached = Reached(typeRelation.Subject, examples ??= Examples(typeRelation.Subject.ConceptMap));
            passedOn.Add(subject, reached);
        }
        return reached.Contains(Kind(typeRelation.Used));
    }

    private TypeKind Kind(TypeContext type)
    {
        return new TypeKind(type.Place, type.Reach.Key + string.Concat(traits.Select(trait => trait.Matches(type) ? '1' : '0')));
    }

    private TypeContext[] Examples(ConceptMap conceptMap)
    {
        return conceptMap.Types
            .Select(namedTypeSymbol => new TypeContext(namedTypeSymbol, conceptMap.Of(namedTypeSymbol)!, conceptMap))
            .DistinctBy(Kind)
            .ToArray();
    }

    private HashSet<TypeKind> Reached(TypeContext subject, IReadOnlyList<TypeContext> types)
    {
        HashSet<TypeKind> reached = new();
        Queue<TypeContext> next = new(Targets(subject, types, relationEvaluator => relationEvaluator is Uses or Exposes));
        while(next.TryDequeue(out TypeContext? type))
        {
            if(!IsDenied(subject, type) && reached.Add(Kind(type)))
            {
                foreach(TypeContext exposed in Targets(type, types, relationEvaluator => relationEvaluator is Exposes))
                {
                    next.Enqueue(exposed);
                }
            }
        }
        return reached;
    }

    private IEnumerable<TypeContext> Targets(TypeContext subject, IReadOnlyList<TypeContext> types, Func<RelationEvaluator, bool> isLevel)
    {
        return types.Where(type => relationEvaluators.Any(relationEvaluator => isLevel(relationEvaluator) && relationEvaluator.Relation.Covers(subject, type)) && !IsDenied(subject, type));
    }
}
