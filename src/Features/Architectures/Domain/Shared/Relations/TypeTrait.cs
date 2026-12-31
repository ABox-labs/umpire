namespace ABox.Umpire.Architectures.Relations;

public abstract record TypeTrait: FilterTrait
{
    public static TypeTrait operator &(TypeTrait left, TypeTrait right) => (TypeTrait)((FilterTrait)left & right);

    public static TypeTrait operator |(TypeTrait left, TypeTrait right) => (TypeTrait)((FilterTrait)left | right);

    public static TypeTrait operator !(TypeTrait trait) => (TypeTrait)!(FilterTrait)trait;
}
