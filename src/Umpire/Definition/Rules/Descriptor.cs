using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public abstract record Descriptor(Type Subject)
{
    internal abstract IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses);
}
