using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class CountRule: PlaceSettingRule
{
    public override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        return context.Places
            .Where(place => place.Placement.Count is not null && place.IsGroup == place.Placement.Group)
            .Where(place => !place.Placement.Count!.Accepts(place.IsGroup ? place.Places.Count : place.Types.Count))
            .Select(place => Finding(place, place.Placement.Count!));
    }
}
