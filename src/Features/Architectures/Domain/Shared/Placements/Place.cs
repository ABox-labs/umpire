namespace ABox.Umpire.Architectures.Placements;

public sealed record Place(Placement Placement, string Address, Place? Parent)
{
    public Type? Concept => Placement.Concept?.GetType();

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
