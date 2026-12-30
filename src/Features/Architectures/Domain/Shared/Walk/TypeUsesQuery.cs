using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Walk;

public sealed class TypeUsesQuery(Solution solution, Model<AppTypes> appTypes): IQuery<TypeUses>
{
    public TypeUses Run()
    {
        return new TypeUses(appTypes.Value.All
            .SelectMany(type => new TypeWalk(solution, type.Symbol).Read())
            .ToLookup(typeUse => typeUse.Owner, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default));
    }
}
