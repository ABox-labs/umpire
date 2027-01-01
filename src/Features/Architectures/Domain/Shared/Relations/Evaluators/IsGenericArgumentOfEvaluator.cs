using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record IsGenericArgumentOfEvaluator(ConnectionKind ConnectionKind, Type Type, ResultTrait? Result, int? At): ConnectionEvaluator(ConnectionKind, Type, Result, At)
{
    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return new GenericArgumentOf(ConnectionKind, Type, null, At).Owners(context).Where(owner => !owner.NamedTypeSymbol.IsAbstract);
    }
}
