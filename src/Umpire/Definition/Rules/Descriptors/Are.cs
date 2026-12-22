using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Conditions;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Rules.Descriptors;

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
