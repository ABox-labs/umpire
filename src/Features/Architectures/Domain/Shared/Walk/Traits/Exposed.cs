using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Walk.Traits;

public sealed record Exposed: RelationTrait
{
    public override bool Check(SyntaxContext context)
    {
        return context.SyntaxNode.IsInSignature() && context.SemanticModel.MemberOf(context.SyntaxNode).IsVisible();
    }
}
