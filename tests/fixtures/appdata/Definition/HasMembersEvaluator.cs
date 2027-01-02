using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace AppData.Definition;

public sealed record HasMembersEvaluator(int Min, int Max): Evaluator<TypeContext>
{
    protected override string SentenceText => $"have {Min} to {Max} members";

    protected override string StatementArguments => $"{Min} to {Max}";

    protected override void WriteFinding(Finding finding, TypeContext context)
    {
        finding.Join($"It has {Count(context)}.");
    }

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        int count = Count(context);
        return count >= Min && count <= Max ? [context] : [];
    }

    private int Count(TypeContext context)
    {
        return context.NamedTypeSymbol.GetMembers().Count(member => member.CanBeReferencedByName && !member.IsImplicitlyDeclared);
    }
}
