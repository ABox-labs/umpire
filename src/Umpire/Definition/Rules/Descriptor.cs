using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules;

public abstract class Descriptor
{
    internal abstract IEnumerable<Diagnostic> Check(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses);
}
