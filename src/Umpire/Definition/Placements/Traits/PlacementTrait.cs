using Microsoft.CodeAnalysis;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Placements.Traits;

public abstract record PlacementTrait(DiagnosticDescriptor DiagnosticDescriptor): Trait<PlaceContext>(DiagnosticDescriptor);
