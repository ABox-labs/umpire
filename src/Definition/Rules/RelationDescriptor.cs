using ABox.Umpire.App.Features.Compilations.Domain.Shared;

namespace ABox.Umpire.Definition.Rules;

public abstract class RelationDescriptor(Selector target): Descriptor
{
    public Selector Target { get; } = target;

    internal bool Covers(Rule rule, TypeUse typeUse)
    {
        return rule.Subject.Contains(typeUse.Subject.Place) && Target.Matches(typeUse.Used.Place, typeUse.Subject.Place);
    }

    private protected IEnumerable<TypeUse> Covered(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return typeContexts
            .Where(typeContext => rule.Subject.Contains(typeContext.Place))
            .SelectMany(typeUses.Of)
            .Where(typeUse => Covers(rule, typeUse));
    }
}
