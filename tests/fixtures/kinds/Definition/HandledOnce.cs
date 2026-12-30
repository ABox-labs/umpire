using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Kinds.Kernel;
using Microsoft.CodeAnalysis;

namespace Kinds.Definition;

public sealed record HandledOnce: Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "KIND001",
        "Wrong number of handlers",
        "{0} type '{1}' has {2} handlers. Fix: give '{1}' one handler.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        int count = context.AppModel.Get(new TypeConnectionsQuery(new GenericArgument())).To[context.NamedTypeSymbol].Count(connection => connection.IsFrom(typeof(IHandler<>)));
        if(count == 1)
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, count)];
    }
}
