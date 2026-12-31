using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Engine;

internal sealed record EngineContext(RuleBook Rules, ArchitectureOptions Options, IReadOnlyList<PlaceContext> Places, IReadOnlyList<TypeContext> Types);
