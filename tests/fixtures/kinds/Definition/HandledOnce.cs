using ABox.Umpire.Architectures;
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

    public override IEnumerable<Diagnostic> Findings(TypeContext context)
    {
        int count = context.ConceptMap.Types.Count(type => Handles(type, context));
        if(count == 1)
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, count)];
    }

    private bool Handles(INamedTypeSymbol type, TypeContext message)
    {
        return type.AllInterfaces.Any(contract => contract.Is<IHandler>() && contract.TypeArguments.OfType<INamedTypeSymbol>().Any(argument => IsMessage(message.ConceptMap.Source(argument), message)));
    }

    private bool IsMessage(INamedTypeSymbol argument, TypeContext message)
    {
        return SymbolEqualityComparer.Default.Equals(argument, message.NamedTypeSymbol);
    }
}
