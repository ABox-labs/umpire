using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

internal sealed class Permissions(IReadOnlyList<RelationEvaluator> relationEvaluators, Verdict defaultPassedOnUse)
{
    private readonly Trait<TypeContext>[] traits = relationEvaluators.SelectMany(relationEvaluator => relationEvaluator.Relation.AllTraits).Distinct().ToArray();
    private readonly Dictionary<TypeKind, HashSet<TypeKind>> passedOn = new();
    private TypeContext[]? examples;

    public bool Permits(TypeUse typeUse)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator.Permits(typeUse) && relationEvaluator.Relation.Covers(typeUse.Subject, typeUse.Used)) || (!typeUse.IsExposed && IsPassedOn(typeUse));
    }

    public bool IsDenied(TypeContext subject, TypeContext used)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator is Denies && relationEvaluator.Relation.Covers(subject, used));
    }

    private bool IsPassedOn(TypeUse typeUse)
    {
        if(defaultPassedOnUse == Verdict.Denied)
        {
            return false;
        }
        TypeKind subject = Kind(typeUse.Subject);
        if(!passedOn.TryGetValue(subject, out HashSet<TypeKind>? reached))
        {
            reached = Reached(typeUse.Subject, examples ??= Examples(typeUse.Subject.ConceptMap));
            passedOn.Add(subject, reached);
        }
        return reached.Contains(Kind(typeUse.Used));
    }

    private TypeKind Kind(TypeContext type)
    {
        return new TypeKind(type.Place, string.Concat(traits.Select(trait => trait.Matches(type) ? '1' : '0')));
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
