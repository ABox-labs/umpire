namespace ABox.Umpire.Architectures.Relations;

public abstract record TargetSelector(Type Type, FilterTrait? Trait): PlaceSelector(Type, Trait);
