using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ABox.Umpire.Generators.Statements;

internal sealed class WordReader(INamedTypeSymbol namedTypeSymbol)
{
    private static readonly string[] baseNames = ["TargetSelector", "ConceptSelector", "RelationEvaluator", "Evaluator", "Trait", "Selector", "ConnectionKind"];
    private static readonly string[] suffixes = ["Evaluator", "Selector"];

    public Word? Read()
    {
        INamedTypeSymbol? baseType = BaseTypes().FirstOrDefault(type => baseNames.Contains(type.Name));
        if(namedTypeSymbol.IsAbstract || namedTypeSymbol.DeclaredAccessibility != Accessibility.Public || baseType is null)
        {
            return null;
        }
        return new Word(
            Name(),
            namedTypeSymbol.ToDisplayString(),
            baseType.Name,
            baseType.TypeArguments.FirstOrDefault()?.ToDisplayString() ?? string.Empty,
            new Signature(Parameters()));
    }

    private string Name()
    {
        return suffixes.Aggregate(namedTypeSymbol.Name, (name, suffix) => name.EndsWith(suffix, StringComparison.Ordinal) ? name.Substring(0, name.Length - suffix.Length) : name);
    }

    private IEnumerable<INamedTypeSymbol> BaseTypes()
    {
        for(INamedTypeSymbol? baseType = namedTypeSymbol.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            yield return baseType;
        }
    }

    private Parameter[] Parameters()
    {
        return namedTypeSymbol.InstanceConstructors
            .First(constructor => constructor.DeclaredAccessibility == Accessibility.Public)
            .Parameters
            .Select(parameter => new Parameter(TypeOf(parameter), Name(parameter), Value(parameter)))
            .ToArray();
    }

    private string TypeOf(IParameterSymbol parameterSymbol)
    {
        string prefix = parameterSymbol.Type.Name == "IReadOnlyList" ? "params " : string.Empty;
        return prefix + parameterSymbol.Type.ToDisplayString();
    }

    private string Name(IParameterSymbol parameterSymbol)
    {
        return char.ToLowerInvariant(parameterSymbol.Name[0]) + parameterSymbol.Name.Substring(1);
    }

    private string Value(IParameterSymbol parameterSymbol)
    {
        if(parameterSymbol.HasExplicitDefaultValue && parameterSymbol.ExplicitDefaultValue is object value)
        {
            return $"({parameterSymbol.Type.ToDisplayString()})({SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false)})";
        }
        return parameterSymbol.NullableAnnotation == NullableAnnotation.Annotated ? "null" : string.Empty;
    }
}
