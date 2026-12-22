using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.Definition.Rules;

public abstract class Descriptor
{
    internal abstract IEnumerable<Diagnostic> Check(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses);
}
