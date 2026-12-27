using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Record: Trait<TypeContext>
{
    public override bool Matches(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
