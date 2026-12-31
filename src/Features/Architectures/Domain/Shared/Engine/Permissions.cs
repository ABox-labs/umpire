using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Engine;

internal sealed class Permissions(IReadOnlyList<TypeRule> rules, ArchitectureOptions architectureOptions)
{
    private readonly RelationEvaluator[] relationEvaluators = Stated(rules);
    private readonly ITypeFilter[] filters = Stated(rules).SelectMany(relationEvaluator => relationEvaluator.Relation.Filters()).Distinct().ToArray();
    private readonly Dictionary<TypeKind, HashSet<TypeKind>> passedOn = new();
    private TypeContext[]? examples;

    public IEnumerable<RelationEvaluator> Denials(TypeContext subject)
    {
        return rules.SelectMany(rule => rule.Binding(subject)).OfType<RelationEvaluator>().Where(relationEvaluator => relationEvaluator.IsDenial);
    }

    public bool Permits(TypeRelation typeRelation)
    {
        return IsPermittedByDefault(typeRelation) || IsPermittedByRule(typeRelation);
    }

    public bool Covers(TypeRelation typeRelation)
    {
        return relationEvaluators.Any(relationEvaluator => !relationEvaluator.IsDenial && relationEvaluator.Relation.Limits(typeRelation.Subject, typeRelation.Used));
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
        return IsStated(typeRelation) || (!typeRelation.IsExposed && IsPassedOn(typeRelation));
    }

    public bool IsDenied(TypeRelation typeRelation)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator.Denies(typeRelation));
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
        Queue<TypeContext> next = new(Targets(subject, types, isExposed: false));
        while(next.TryDequeue(out TypeContext? type))
        {
            if(!IsDenied(Use(subject, type)) && reached.Add(Kind(type)))
            {
                foreach(TypeContext exposed in Targets(type, types, isExposed: true))
                {
                    next.Enqueue(exposed);
                }
            }
        }
        return reached;
    }

    private IEnumerable<TypeContext> Targets(TypeContext subject, IReadOnlyList<TypeContext> types, bool isExposed)
    {
        return types.Where(type => IsStated(Use(subject, type, isExposed)) && !IsDenied(Use(subject, type)));
    }

    private bool IsStated(TypeRelation typeRelation)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator.Permits(typeRelation) && relationEvaluator.Relation.Covers(typeRelation.Subject, typeRelation.Used));
    }

    private static TypeRelation Use(TypeContext subject, TypeContext used, bool isExposed = false)
    {
        return new TypeRelation(subject, used, [], isExposed, IsInherited: false);
    }
}
