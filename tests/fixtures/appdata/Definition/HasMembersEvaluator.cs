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

    protected override string Object => $"{Min} to {Max} members";

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        int count = Count(context);
        return count >= Min && count <= Max ? [context] : [];
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.Name, Count(context), Min, Max)];
    }

    private int Count(TypeContext context)
    {
        return context.NamedTypeSymbol.GetMembers().Count(member => member.CanBeReferencedByName && !member.IsImplicitlyDeclared);
    }
}
