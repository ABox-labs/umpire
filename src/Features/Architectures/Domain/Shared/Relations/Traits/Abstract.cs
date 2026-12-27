using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Abstract: Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsAbstract;
    }
}
