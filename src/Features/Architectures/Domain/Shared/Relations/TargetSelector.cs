namespace ABox.Umpire.Architectures.Relations;

public abstract record TargetSelector(Type Type, Trait? Trait): PlaceSelector(Type, Trait);
