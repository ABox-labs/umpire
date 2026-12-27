using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Walk;

internal sealed record TypeRelation(TypeContext Subject, TypeContext Used, Location Location, bool IsExposed, bool IsInherited);
