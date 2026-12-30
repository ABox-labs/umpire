using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed record Relation
{
    internal Relation(TypeRule rule, Selector target)
    {
        Rule = rule;
        Target = target;
    }

    internal TypeRule Rule
    {
        get;
    }

    internal Selector Subject => Rule.Selector;

    internal Selector Target
    {
        get;
    }

    internal Relation For(TypeRule rule)
    {
        return new Relation(rule, Target.Limit(rule.Limit));
    }

    internal IEnumerable<Trait<TypeContext>> Traits()
    {
        return Subject.Traits().Concat(Target.Traits());
    }

    internal bool Covers(TypeContext subject, TypeContext used)
    {
        return Target.Selects(used, subject) && Rule.Covers(subject);
    }

    internal bool Limits(TypeContext subject, TypeContext used)
    {
        return Covers(subject, used) && !Subject.Concepts.Any(concept => IsOwn(subject.Place.Of(concept), used.Place));
    }

    private bool IsOwn(Place? own, Place used)
    {
        Type target = Target.Concepts[0];
        return own is not null && own.Concept != target && used.Path().Contains(own) && used.Of(target) is Place place && own.Path().Contains(place);
    }
}
