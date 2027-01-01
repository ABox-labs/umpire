using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Walk.Traits;

public sealed record Inherited: RelationTrait
{
    public override bool Check(SyntaxContext context)
    {
        return context.SyntaxNode.IsInBaseList()
            || (context.SyntaxNode.IsInSignature() && context.SemanticModel.MemberOf(context.SyntaxNode).IsRequired());
    }
}
