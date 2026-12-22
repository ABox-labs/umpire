using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.Definition.Rules.Descriptors;

public sealed class Uses(Selector target): RelationDescriptor(target)
{
    internal override IEnumerable<Diagnostic> Check(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return [];
    }
}
