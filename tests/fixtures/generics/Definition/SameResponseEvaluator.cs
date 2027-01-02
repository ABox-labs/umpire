using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Generics.Kernel;
using Microsoft.CodeAnalysis;

namespace Generics.Definition;

public sealed record SameResponseEvaluator: Evaluator<PlaceContext>
{
    protected override IEnumerable<IRuleContext> Matches(PlaceContext context)
    {
        return Different(context).Any() ? [] : [context];
    }

    protected override IEnumerable<Finding> Report(PlaceContext context, IReadOnlyList<IRuleContext> matches)
    {
        return Different(context).Select(handler => new Finding(handler));
    }

    private IEnumerable<IRuleContext> Different(PlaceContext context)
    {
        return context.Types
            .Where(handler => Arguments(context, handler, typeof(IHandler<,>), 0).Any(command => !Arguments(context, command, typeof(ICommand<>), 0).SetEquals(Arguments(context, handler, typeof(IHandler<,>), 1))))
            .Select(context.TypeOf);
    }

    private HashSet<INamedTypeSymbol> Arguments(PlaceContext context, INamedTypeSymbol owner, Type contract, int position)
    {
        return context.Get<TypeConnections>().From[owner]
            .Where(connection => connection.IsFrom(contract) && connection.Position == position)
            .Select(connection => connection.Type)
            .ToHashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
    }
}
