namespace ABox.Umpire.Architectures.Placements;

public sealed record Place(Placement Placement, string Address, Place? Parent)
{
    public Type? Concept => Placement.Concept?.GetType();

    public string ConceptName => Concept!.Name;

    public Place? Of(Type concept)
    {
        return Path().FirstOrDefault(place => place.Concept == concept);
    }

    internal IEnumerable<Place> Path()
    {
        for(Place? place = this; place is not null; place = place.Parent)
        {
            yield return place;
        }
    }
}
