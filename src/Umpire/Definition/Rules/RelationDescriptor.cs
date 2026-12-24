using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.Definition.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules;

public abstract class RelationDescriptor(Selector target): Descriptor
{
    public Selector Target { get; } = target;

    internal override IEnumerable<Diagnostic> Check(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return [];
    }

    internal abstract bool Permits(TypeUse typeUse);

    internal bool Covers(Rule rule, Place subject, Place used)
    {
        return rule.Subject.Contains(subject) && Target.Matches(used, subject);
    }

    private protected IEnumerable<TypeUse> Covered(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return typeContexts
            .Where(typeContext => rule.Subject.Contains(typeContext.Place))
            .SelectMany(typeUses.Of)
            .Where(typeUse => Covers(rule, typeUse.Subject.Place, typeUse.Used.Place))
            .OnePerLine();
    }
}
