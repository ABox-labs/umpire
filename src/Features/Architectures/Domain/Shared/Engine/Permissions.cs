using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Engine;

internal sealed class Permissions(IReadOnlyList<TypeRule> rules, ArchitectureOptions architectureOptions)
{
    private readonly RelationEvaluator[] relationEvaluators = Stated(rules);
    private readonly ITypeFilter[] filters = Stated(rules).SelectMany(relationEvaluator => relationEvaluator.Relation.Filters()).Distinct().ToArray();
    private readonly Dictionary<TypeKind, HashSet<TypeKind>> passedOn = new();
    private TypeContext[]? examples;

    public IEnumerable<DeniesEvaluator> Denials(TypeContext subject)
    {
        return rules.SelectMany(rule => rule.Binding(subject)).OfType<DeniesEvaluator>();
    }

    public bool Permits(TypeRelation typeRelation)
    {
        return IsPermittedByDefault(typeRelation) || IsPermittedByRule(typeRelation);
    }

    public bool Covers(TypeRelation typeRelation)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator.Relation.Limits(typeRelation.Subject, typeRelation.Used));
    }

    private bool IsPermittedByDefault(TypeRelation typeRelation)
    {
        bool isDeniedByDefault = architectureOptions.DefaultUse == Verdict.Denied
            && typeRelation.Used.IsInRoot
            && typeRelation.Used.Place.Concept != typeRelation.Subject.Place.Concept;
        return !isDeniedByDefault && !Covers(typeRelation);
    }

    private bool IsPermittedByRule(TypeRelation typeRelation)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator.Permits(typeRelation) && relationEvaluator.Relation.Covers(typeRelation.Subject, typeRelation.Used)) || (!typeRelation.IsExposed && IsPassedOn(typeRelation));
    }

    public bool IsDenied(TypeContext subject, TypeContext used)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator is DeniesEvaluator && relationEvaluator.Relation.Limits(subject, used));
    }

    private bool IsPassedOn(TypeRelation typeRelation)
    {
        if(architectureOptions.DefaultPassedOnUse == Verdict.Denied)
        {
            return false;
        }
        TypeKind subject = Kind(typeRelation.Subject);
        if(!passedOn.TryGetValue(subject, out HashSet<TypeKind>? reached))
        {
            reached = Reached(typeRelation.Subject, examples ??= Examples(typeRelation.Subject));
            passedOn.Add(subject, reached);
        }
        return reached.Contains(Kind(typeRelation.Used));
    }

    private static RelationEvaluator[] Stated(IEnumerable<TypeRule> rules)
    {
        return rules.SelectMany(rule => rule.Stated.OfType<RelationEvaluator>()).ToArray();
    }

    private TypeKind Kind(TypeContext type)
    {
        return new TypeKind(type.Place, type.Reach.Key + string.Concat(filters.Select(filter => filter.Matches(type) ? '1' : '0')));
    }

    private TypeContext[] Examples(TypeContext context)
    {
        return context.ConceptMap.TypesInRoot
            .Select(context.TypeOf)
            .DistinctBy(Kind)
            .ToArray();
    }

    private HashSet<TypeKind> Reached(TypeContext subject, IReadOnlyList<TypeContext> types)
    {
        HashSet<TypeKind> reached = new();
        Queue<TypeContext> next = new(Targets(subject, types, relationEvaluator => relationEvaluator is UsesEvaluator or ExposesEvaluator));
        while(next.TryDequeue(out TypeContext? type))
        {
            if(!IsDenied(subject, type) && reached.Add(Kind(type)))
            {
                foreach(TypeContext exposed in Targets(type, types, relationEvaluator => relationEvaluator is ExposesEvaluator))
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
