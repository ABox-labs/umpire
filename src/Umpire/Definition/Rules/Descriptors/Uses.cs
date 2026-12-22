using Microsoft.CodeAnalysis;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record Uses(Selector Subject, Target Target): Descriptor
{
    internal bool Allows(INamedTypeSymbol namedTypeSymbol, INamedTypeSymbol used, ConceptMap conceptMap)
    {
        return Subject.Contains(namedTypeSymbol, conceptMap) && Target.Matches(namedTypeSymbol, used, conceptMap);
    }
}
