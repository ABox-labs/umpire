using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Filters;

internal sealed record GenericArgumentOf(ConnectionKind ConnectionKind, Type Type, FilterTrait? Trait, int? Position): ITypeFilter
{
    public IEnumerable<TypeContext> Owners(TypeContext context)
    {
        return context.Get<TypeConnections>().To[context.NamedTypeSymbol]
            .Where(connection => connection.Kind == ConnectionKind && connection.IsAt(Position) && IsOwned(connection, context))
            .Select(connection => context.TypeOf(connection.Owner))
            .Where(owner => Trait is null || new Asked(Type, Trait).Matches(owner))
            .Distinct();
    }

    public bool Matches(TypeContext context)
    {
        return Owners(context).Any();
    }

    private bool IsOwned(Connection connection, TypeContext context)
    {
        Type named = Type.RealType() ?? Type;
        return named.IsSubclassOf(typeof(ConceptBase))
            ? new OfConceptSelector(named, null).Selects(context.TypeOf(connection.Owner), context)
            : connection.IsFrom(named);
    }
}
