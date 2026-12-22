namespace Umpire.Definition.Placements;

public sealed record Place(Placement Placement, string Address, Place? Parent)
{
    public Type? Concept => Placement.Concept?.GetType();

    public string ConceptName => Concept!.Name;

    public Place? Of(Type concept)
    {
        Place? place = this;
        while(place is not null && place.Concept != concept)
        {
            place = place.Parent;
        }
        return place;
    }
}
