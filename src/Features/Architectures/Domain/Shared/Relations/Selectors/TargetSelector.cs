namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record TargetSelector(Type Type, Trait? Trait): ConceptSelector(Type, Trait);
