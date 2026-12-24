using ABox.Umpire.Definition.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Compilations.Domain.Shared;

internal sealed record TypeUse(TypeContext Subject, TypeContext Used, Location Location, bool IsExposed, bool IsInherited);
