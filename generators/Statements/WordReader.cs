using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Generators.Statements;

internal sealed class WordReader(INamedTypeSymbol namedTypeSymbol)
{
    private static readonly string[] baseNames = ["TargetSelector", "ConceptSelector", "RelationEvaluator", "Evaluator", "Trait", "Selector", "ConnectionKind"];

    public Word? Read()
    {
        INamedTypeSymbol? baseType = BaseTypes().FirstOrDefault(type => baseNames.Contains(type.Name));
        if(namedTypeSymbol.IsAbstract || namedTypeSymbol.DeclaredAccessibility != Accessibility.Public || baseType is null)
        {
            return null;
        }
        IParameterSymbol[] parameters = Parameters();
        return new Word(
            namedTypeSymbol.Name,
            namedTypeSymbol.ToDisplayString(),
            baseType.Name,
            baseType.TypeArguments.FirstOrDefault()?.ToDisplayString() ?? string.Empty,
            string.Join(", ", parameters.Select(Declaration)),
            string.Join(", ", parameters.Select(Argument)),
            string.Join(",", parameters.Select(parameter => parameter.Type.Name)));
    }

    private IEnumerable<INamedTypeSymbol> BaseTypes()
    {
        for(INamedTypeSymbol? baseType = namedTypeSymbol.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            yield return baseType;
        }
    }

    private IParameterSymbol[] Parameters()
    {
        return namedTypeSymbol.InstanceConstructors
            .First(constructor => constructor.DeclaredAccessibility == Accessibility.Public)
            .Parameters
            .ToArray();
    }

    private string Declaration(IParameterSymbol parameterSymbol)
    {
        string prefix = parameterSymbol.Type.Name == "IReadOnlyList" ? "params " : string.Empty;
        return $"{prefix}{parameterSymbol.Type.ToDisplayString()} {Argument(parameterSymbol)}";
    }

    private string Argument(IParameterSymbol parameterSymbol)
    {
        return char.ToLowerInvariant(parameterSymbol.Name[0]) + parameterSymbol.Name.Substring(1);
    }
}
