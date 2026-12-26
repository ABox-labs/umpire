using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Trait(string Name, Func<INamedTypeSymbol, bool> Matches)
{
    public static Trait operator &(Trait left, Trait right) => new($"({left.Name} & {right.Name})", type => left.Matches(type) && right.Matches(type));

    public static Trait operator |(Trait left, Trait right) => new($"({left.Name} | {right.Name})", type => left.Matches(type) || right.Matches(type));

    public static Trait operator !(Trait trait) => new($"!{trait.Name}", type => !trait.Matches(type));
}
