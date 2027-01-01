using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations;

public abstract record PlaceSelector(Type Type, FilterTrait? Trait): TypeSelector(Type, Trait)
{
    private protected override string Object => Word.EndsWith("Other", StringComparison.Ordinal) || Word.EndsWith("Same", StringComparison.Ordinal) ? Type.Noun() : English.WithArticle(Type.Noun());
}
