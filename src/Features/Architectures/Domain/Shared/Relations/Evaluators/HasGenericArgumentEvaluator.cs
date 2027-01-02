using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record HasGenericArgumentEvaluator(ConnectionKind ConnectionKind, Type Type, ResultTrait? Result, int? At): ConnectionEvaluator(ConnectionKind, Type, Result, At)
{
    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Get<TypeConnections>().From[context.NamedTypeSymbol]
            .Where(connection => connection.Kind == ConnectionKind && connection.IsAt(At))
            .Select(connection => context.TypeOf(connection.Type))
            .Where(argument => new OfConceptSelector(Type, null).Selects(argument, context))
            .Distinct();
    }
}
