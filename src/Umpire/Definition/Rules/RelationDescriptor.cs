using Microsoft.CodeAnalysis;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public abstract record RelationDescriptor(Selector Subject, Target Target): Descriptor
{
    internal bool Covers(INamedTypeSymbol namedTypeSymbol, INamedTypeSymbol used, ConceptMap conceptMap)
    {
        return Subject.Contains(namedTypeSymbol, conceptMap) && Target.Matches(namedTypeSymbol, used, conceptMap);
    }
}
