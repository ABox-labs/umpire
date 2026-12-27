using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Immutable: Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return !context.NamedTypeSymbol.GetMembers().Any(CanChange);
    }

    private bool CanChange(ISymbol symbol)
    {
        return symbol switch
        {
            IFieldSymbol fieldSymbol => fieldSymbol is { IsImplicitlyDeclared: false, IsReadOnly: false, IsConst: false },
            IPropertySymbol propertySymbol => propertySymbol.SetMethod is { IsInitOnly: false },
            IEventSymbol eventSymbol => eventSymbol is { IsAbstract: false, AddMethod.IsImplicitlyDeclared: true },
            _ => false
        };
    }
}
