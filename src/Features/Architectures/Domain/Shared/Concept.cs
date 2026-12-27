using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public abstract class Concept
{
    internal virtual Type? RealType => null;

    internal bool IsChildOf(Concept other)
    {
        return GetType().IsSubclassOf(other.GetType()) || (RealType is not null && other.RealType is not null && RealType != other.RealType && other.RealType.IsAssignableFrom(RealType));
    }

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
    internal override Type RealType => typeof(T);

    public bool Resolve(INamedTypeSymbol type)
    {
        return type.Is<T>();
    }
}
