using ABox.Umpire.Architectures.Models;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

public sealed record TypeConnections(ILookup<INamedTypeSymbol, Connection> From, ILookup<INamedTypeSymbol, Connection> To): IRuleModel;
