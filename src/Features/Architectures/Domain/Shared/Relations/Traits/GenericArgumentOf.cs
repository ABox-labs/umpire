using ABox.Umpire.Architectures.Generics;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record GenericArgumentOf(Type Type, int? Position): Trait<TypeContext>
{
    public IEnumerable<TypeContext> Owners(TypeContext context)
    {
        return context.ConceptMap.GenericArguments.With(context.NamedTypeSymbol)
            .Where(genericArgument => genericArgument.IsAt(Position) && IsOwned(genericArgument, context))
            .Select(genericArgument => context.Other(genericArgument.Owner))
            .Distinct();
    }

    protected override bool Check(TypeContext context)
    {
        return Owners(context).Any();
    }

    private bool IsOwned(GenericArgument genericArgument, TypeContext context)
    {
        return Type.IsSubclassOf(typeof(Concept))
            ? new OfConcept(Type, null).Selects(context.Other(genericArgument.Owner), context)
            : genericArgument.Contract.Is(Type);
    }
}
