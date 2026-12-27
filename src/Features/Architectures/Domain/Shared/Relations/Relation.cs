using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed record Relation
{
    private readonly Selector target;
    private readonly Selection limits;

    internal Relation(Selection subject, Selector target, Selection limits)
    {
        Subject = subject;
        this.target = target;
        this.limits = limits;
    }

    internal Selection Subject
    {
        get;
    }

    internal string TargetText => limits.IsEmpty ? target.Text : $"{target.Text} {limits.Text}";

    internal IEnumerable<Trait<TypeContext>> AllTraits => Subject.AllTraits.Concat(target.AllTraits).Concat(limits.AllTraits);

    internal bool Covers(TypeContext subject, TypeContext used)
    {
        return target.Selects(used, [used.Place], subject)
            && limits.Selects(used, [used.Place], subject)
            && Subject.Selects(subject, subject.Place.Path().ToArray(), subject);
    }
}
