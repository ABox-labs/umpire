using ABox.Umpire.Architectures.Models;

namespace ABox.Umpire.Architectures.Map;

internal sealed class ConceptMapQuery(AppLayout appLayout, Model<AppTypes> appTypes): IQuery<ConceptMap>
{
    public ConceptMap Run()
    {
        return new PlaceWalk(appLayout.PlacementStrategy, appLayout.Folder, appTypes.Value).Map(appLayout.Placement);
    }
}
