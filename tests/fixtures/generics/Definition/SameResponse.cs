using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using Generics.Kernel;
using Microsoft.CodeAnalysis;

namespace Generics.Definition;

public sealed record SameResponse: Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "GEN001",
        "Different response",
        "Handler '{0}' and its command must name the same response. Fix: change the response of '{0}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        return context.Types
            .Where(handler => Arguments(context, handler, typeof(IHandler<,>), 0).Any(command => !Arguments(context, command, typeof(ICommand<>), 0).SetEquals(Arguments(context, handler, typeof(IHandler<,>), 1))))
            .Select(handler => Diagnostic.Create(diagnosticDescriptor, handler.Locations[0], handler.Name));
    }

    private HashSet<INamedTypeSymbol> Arguments(PlaceContext context, INamedTypeSymbol owner, Type contract, int position)
    {
        return context.AppModel.Get(new TypeConnectionsQuery(new GenericArgument())).From[owner]
            .Where(connection => connection.IsFrom(contract) && connection.Position == position)
            .Select(connection => connection.Type)
            .ToHashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
    }
}
