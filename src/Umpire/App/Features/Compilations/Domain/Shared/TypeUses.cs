using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Umpire.App.Features.Compilations.Domain.Shared;

internal sealed class TypeUses(IReadOnlyList<Compilation> compilations)
{
    private readonly Dictionary<INamedTypeSymbol, ILookup<INamedTypeSymbol, Location>> uses = new(SymbolEqualityComparer.Default);

    public ILookup<INamedTypeSymbol, Location> Of(INamedTypeSymbol namedTypeSymbol)
    {
        if(!uses.TryGetValue(namedTypeSymbol, out ILookup<INamedTypeSymbol, Location>? typeUses))
        {
            typeUses = Walk(namedTypeSymbol);
            uses.Add(namedTypeSymbol, typeUses);
        }
        return typeUses;
    }

    private ILookup<INamedTypeSymbol, Location> Walk(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.DeclaringSyntaxReferences
            .SelectMany(Uses)
            .ToLookup<TypeUse, INamedTypeSymbol, Location>(typeUse => typeUse.NamedTypeSymbol, typeUse => typeUse.Location, SymbolEqualityComparer.Default);
    }

    private IEnumerable<TypeUse> Uses(SyntaxReference syntaxReference)
    {
        SemanticModel semanticModel = compilations.First(compilation => compilation.ContainsSyntaxTree(syntaxReference.SyntaxTree)).GetSemanticModel(syntaxReference.SyntaxTree);
        foreach(SimpleNameSyntax simpleNameSyntax in syntaxReference.GetSyntax().DescendantNodes().OfType<SimpleNameSyntax>())
        {
            if(semanticModel.GetSymbolInfo(simpleNameSyntax).Symbol is INamedTypeSymbol namedTypeSymbol)
            {
                yield return new TypeUse(Source(namedTypeSymbol.OriginalDefinition), simpleNameSyntax.GetLocation());
            }
        }
    }

    private INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        Compilation? compilation = compilations.FirstOrDefault(compilation => compilation.AssemblyName == namedTypeSymbol.ContainingAssembly?.Name);
        return compilation is null || SymbolEqualityComparer.Default.Equals(compilation.Assembly, namedTypeSymbol.ContainingAssembly)
            ? namedTypeSymbol
            : DocumentationCommentId.GetFirstSymbolForDeclarationId(namedTypeSymbol.GetDocumentationCommentId()!, compilation) as INamedTypeSymbol ?? namedTypeSymbol;
    }
}
