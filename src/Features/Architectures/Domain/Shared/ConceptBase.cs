namespace ABox.Umpire.Architectures;

public abstract class ConceptBase
{
    private protected ConceptBase()
    {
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
