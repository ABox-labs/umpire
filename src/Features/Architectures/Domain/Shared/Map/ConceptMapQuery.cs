using ABox.Umpire.Architectures.Models;

namespace ABox.Umpire.Architectures.Map;

internal sealed class ConceptMapQuery(AppLayout appLayout, Model<AppTypes> appTypes, IServiceProvider models): IQuery<ConceptMap>
{
    public ConceptMap Run()
    {
        return new PlaceWalk(appLayout.PlacementStrategy, appLayout.Folder, appTypes.Value, models).Map(appLayout.Placement);
    }
}
