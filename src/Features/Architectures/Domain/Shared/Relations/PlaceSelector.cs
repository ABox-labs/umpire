namespace ABox.Umpire.Architectures.Relations;

public abstract record PlaceSelector(Type Type, FilterTrait? Trait): TypeSelector(Type, Trait);
