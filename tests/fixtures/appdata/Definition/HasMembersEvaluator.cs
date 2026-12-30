using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record HasMembersEvaluator(int Min, int Max): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "DATA002",
        "Wrong number of members",
        "Type '{0}' has {1} members. Fix: give '{0}' {2} to {3} members.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        int count = context.NamedTypeSymbol.GetMembers().Count(member => member.CanBeReferencedByName && !member.IsImplicitlyDeclared);
        if(count >= Min && count <= Max)
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.Name, count, Min, Max)];
    }
}
