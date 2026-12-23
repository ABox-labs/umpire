namespace ABox.Umpire.Definition.Concepts;

public abstract class Concept
{
    internal ConceptOptions Options()
    {
        ConceptOptions conceptOptions = new(GetType().Name);
        Configure(conceptOptions);
        return conceptOptions;
    }

    protected virtual void Configure(ConceptOptions conceptOptions)
    {
    }
}
