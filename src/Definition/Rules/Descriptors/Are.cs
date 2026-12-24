using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.Definition.Conditions;
using ABox.Umpire.Definition.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules.Descriptors;

public sealed class Are(Condition<TypeContext> condition): Descriptor
{
    private readonly Requirement<TypeContext> requirement = new(condition);

    internal override IEnumerable<Diagnostic> Check(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return typeContexts
            .Where(typeContext => rule.Subject.Matches(typeContext.Place, typeContext.Place))
            .SelectMany(requirement.Check);
    }
}
