using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Walk;

public sealed record TypeUsesQuery: IQuery<TypeUses>
{
    public TypeUses Run(AppModel appModel)
    {
        return new TypeUses(appModel.Get(new AppTypesQuery()).All
            .SelectMany(type => new TypeWalk(appModel.Solution, type.Symbol).Read())
            .ToLookup(typeUse => typeUse.Owner, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default));
    }
}
