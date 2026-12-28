namespace ABox.Umpire.Architectures.Placements;

public sealed record Place
{
    internal Place(Placement placement, string name, Place? parent)
    {
        Placement = placement;
        Name = name;
        Parent = parent;
    }

    public Type? Concept => Placement.Concept?.GetType();

    public string Name
    {
        get; internal init;
    }

    public Place? Parent
    {
        get;
    }

    internal Placement Placement
    {
        get; init;
    }

    public Place? Of(Type concept)
    {
        Place? place = this;
        while(place is not null && !place.Placement.Concepts.Contains(concept))
        {
            place = place.Parent;
        }
        return place;
    }

    internal IEnumerable<Place> Path()
    {
        for(Place? place = this; place is not null; place = place.Parent)
        {
            yield return place;
        }
    }
}
