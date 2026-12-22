namespace Umpire.Definition.Placements;

public sealed record Place(Placement Placement, string Address, Place? Parent)
{
    public Place? Of(Type concept)
    {
        Place? place = this;
        while(place is not null && place.Placement.Concept?.GetType() != concept)
        {
            place = place.Parent;
        }
        return place;
    }
}
