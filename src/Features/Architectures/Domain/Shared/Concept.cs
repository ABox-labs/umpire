using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public abstract class Concept
{
    internal ConceptOptions Options(ArchitectureOptions architectureOptions)
    {
        ConceptOptions conceptOptions = new(GetType().Name)
        {
            ParentRules = architectureOptions.DefaultParentRules,
            OuterRules = architectureOptions.DefaultOuterRules,
            ApplyRulesToNested = architectureOptions.DefaultApplyRulesToNested
        };
        Configure(conceptOptions);
        return conceptOptions;
    }

    protected virtual void Configure(ConceptOptions conceptOptions)
    {
    }
}

public abstract class Concept<T>: Concept, IConceptResolver
{
    public bool Resolve(INamedTypeSymbol type)
    {
        return type.Is<T>();
    }
}
