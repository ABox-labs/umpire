using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record Selector
{
    public abstract string Text
    {
        get;
    }

    public abstract bool Selects(Place place);

    internal virtual Selector And(Selector selector)
    {
        return new Either(this, selector);
    }

    internal bool SelectsAround(Place place)
    {
        return place.Path().Any(Selects);
    }
}
