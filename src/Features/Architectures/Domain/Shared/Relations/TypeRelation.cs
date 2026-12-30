using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

internal sealed record TypeRelation(TypeContext Subject, TypeContext Used, IReadOnlyList<Location> Locations, bool IsExposed, bool IsInherited);
