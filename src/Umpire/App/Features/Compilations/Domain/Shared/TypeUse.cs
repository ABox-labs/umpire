using Microsoft.CodeAnalysis;
using Umpire.Definition.Rules;

namespace Umpire.App.Features.Compilations.Domain.Shared;

internal sealed record TypeUse(TypeContext Subject, TypeContext Used, Location Location);
