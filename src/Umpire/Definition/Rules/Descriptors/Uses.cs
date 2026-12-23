using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules.Descriptors;

public sealed class Uses(Selector target): RelationDescriptor(target)
{
    internal override IEnumerable<Diagnostic> Check(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return [];
    }
}
