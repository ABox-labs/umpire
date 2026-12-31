using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Traits;
using Kinds.Kernel;
using Microsoft.CodeAnalysis;

namespace Kinds.Definition;

public sealed record AreHandledOnceEvaluator: Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "KIND001",
        "Wrong number of handlers",
        "{0} type '{1}' has {2} handlers. Fix: give '{1}' one handler.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override ResultTrait? Expected => new One();

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Get<TypeConnections>().To[context.NamedTypeSymbol].Where(connection => connection.IsFrom(typeof(IHandler<>))).Select(connection => context.TypeOf(connection.Owner));
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, matches.Count)];
    }
}
