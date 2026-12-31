namespace ABox.Umpire.Architectures.Relations;

public abstract record PlaceSelector(Type Type, Trait? Trait): TypeSelector(Type, Trait);
