using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Traits;
using Kinds.Kernel;
using Microsoft.CodeAnalysis;

namespace Kinds.Definition;

public sealed record AreHandledOnceEvaluator: Evaluator<TypeContext>
{
    protected override ResultTrait? Expected => new One();

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Get<TypeConnections>().To[context.NamedTypeSymbol].Where(connection => connection.IsFrom(typeof(IHandler<>))).Select(connection => context.TypeOf(connection.Owner));
    }
}
