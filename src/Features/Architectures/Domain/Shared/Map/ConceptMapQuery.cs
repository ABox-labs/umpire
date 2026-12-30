using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Map;

internal sealed record ConceptMapQuery(Placement Placement, IPlacementStrategy PlacementStrategy, string Folder): IQuery<ConceptMap>
{
    public ConceptMap Run(AppModel appModel)
    {
        return new PlaceWalk(PlacementStrategy, Folder, appModel).Map(Placement);
    }
}
