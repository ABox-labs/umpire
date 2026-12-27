using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed record Relation
{
    internal Relation(Selector subject, Selector target)
    {
        Subject = subject;
        Target = target;
    }

    internal Selector Subject
    {
        get;
    }

    internal Selector Target
    {
        get;
    }

    internal IEnumerable<Trait<TypeContext>> Traits()
    {
        return Subject.Traits().Concat(Target.Traits());
    }

    internal bool Covers(TypeContext subject, TypeContext used)
    {
        return Target.Selects(used, [used.Place], subject)
            && Subject.Selects(subject, subject.Place.Path().ToArray(), subject);
    }
}
