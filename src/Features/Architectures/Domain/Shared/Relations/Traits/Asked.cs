namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record Asked(Type Type, Trait Trait): Trait
{
    protected override bool Check(TypeContext context)
    {
        return Trait.Matches(context with { Asked = Type });
    }
}
