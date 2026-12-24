using ABox.Umpire.Definition.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Placements.Traits;

public abstract record PlacementTrait(DiagnosticDescriptor DiagnosticDescriptor): Trait<PlaceContext>(DiagnosticDescriptor);
