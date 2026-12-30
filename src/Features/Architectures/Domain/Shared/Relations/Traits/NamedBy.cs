using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record NamedBy(ConnectionKind ConnectionKind, Type Type, int? Position): Trait<TypeContext>
{
    public IEnumerable<TypeContext> Owners(TypeContext context)
    {
        return context.Get<TypeConnections>().To[context.NamedTypeSymbol]
            .Where(connection => connection.Kind == ConnectionKind && connection.IsAt(Position) && IsOwned(connection, context))
            .Select(connection => context.Other(connection.Owner))
            .Distinct();
    }

    protected override bool Check(TypeContext context)
    {
        return Owners(context).Any();
    }

    private bool IsOwned(Connection connection, TypeContext context)
    {
        Type named = Type.RealType() ?? Type;
        return named.IsSubclassOf(typeof(ConceptBase))
            ? new OfConceptSelector(named, null).Selects(context.Other(connection.Owner), context)
            : connection.IsFrom(named);
    }
}
