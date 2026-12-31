namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record PlaceSelector(Type Type, Trait? Trait): TypeSelector(Type, Trait);
