using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public abstract record Descriptor
{
    internal virtual IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses)
    {
        return [];
    }
}
