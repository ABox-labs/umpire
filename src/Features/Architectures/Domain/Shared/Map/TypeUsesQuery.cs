using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Map;

public sealed class TypeUsesQuery(Solution solution, Model<ConceptMap> conceptMap, IEnumerable<RelationTrait> relationTraits): IQuery<TypeUses>
{
    public TypeUses Run()
    {
        return new TypeUses(conceptMap.Value.TypesInRoot
            .SelectMany(type => new TypeWalk(solution, relationTraits.ToArray(), type).Read())
            .ToLookup(typeUse => typeUse.Owner, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default));
    }
}
