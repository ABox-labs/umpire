using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Engine;

internal sealed record EngineContext(AppModel AppModel, RuleBook Rules, ArchitectureOptions Options, IReadOnlyList<PlaceContext> Places, IReadOnlyList<TypeContext> Types)
{
    public TModel Get<TModel>() where TModel : class, IModel
    {
        return AppModel.Get<TModel>();
    }
}
