using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ABox.Umpire.Generators.Statements;

internal sealed class WordReader(INamedTypeSymbol namedTypeSymbol)
{
    private static readonly string[] baseNames = ["TargetSelector", "ConceptSelector", "RelationEvaluator", "Evaluator", "Trait", "Selector", "ConnectionKind"];
    private static readonly SymbolDisplayFormat format = SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);
    private static readonly string[] suffixes = ["Evaluator", "Selector"];

    public Word? Read()
    {
        INamedTypeSymbol? baseType = BaseTypes().FirstOrDefault(type => baseNames.Contains(type.Name) && type.IsInEngine());
        if(namedTypeSymbol.DeclaredAccessibility != Accessibility.Public || baseType is null || (namedTypeSymbol.IsAbstract && !IsShared(baseType)))
        {
            return null;
        }
        return new Word(
            Name(),
            namedTypeSymbol.ToDisplayString(format),
            baseType.Name,
            baseType.TypeArguments.FirstOrDefault()?.ToDisplayString(format) ?? string.Empty,
            namedTypeSymbol.IsAbstract,
            Constructor().Parameters.Select(parameter => parameter.Type.Name).SequenceEqual(["Type", "Trait"]),
            ValueType(),
            new Signature(Parameters()));
    }

    private string ValueType()
    {
        ImmutableArray<IParameterSymbol> parameters = Constructor().Parameters;
        return parameters.Length == 1 && parameters[0].Type.Name != "Type" ? parameters[0].Type.ToDisplayString(format) : string.Empty;
    }

    private string Name()
    {
        if(namedTypeSymbol.IsAbstract)
        {
            return namedTypeSymbol.Name;
        }
        return suffixes.Aggregate(namedTypeSymbol.Name, (name, suffix) => name.EndsWith(suffix, StringComparison.Ordinal) ? name.Substring(0, name.Length - suffix.Length) : name);
    }

    private bool IsShared(INamedTypeSymbol baseType)
    {
        return baseType.Name == "Evaluator" && Constructor().Parameters.Any(parameter => parameter.Type.Name == "ConnectionKind");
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
        return Constructor().Parameters
            .Where(parameter => parameter.Type.Name != "ConnectionKind")
            .Select(parameter => new Parameter(TypeOf(parameter), Name(parameter), Value(parameter), namedTypeSymbol.IsAbstract ? parameter.Name : string.Empty))
            .ToArray();
    }

    private IMethodSymbol Constructor()
    {
        return namedTypeSymbol.InstanceConstructors.OrderBy(constructor => constructor.DeclaredAccessibility == Accessibility.Public ? 0 : 1).First();
    }

    private string TypeOf(IParameterSymbol parameterSymbol)
    {
        string prefix = parameterSymbol.Type.Name == "IReadOnlyList" ? "params " : string.Empty;
        return prefix + parameterSymbol.Type.ToDisplayString(format);
    }

    private string Name(IParameterSymbol parameterSymbol)
    {
        string name = char.ToLowerInvariant(parameterSymbol.Name[0]) + parameterSymbol.Name.Substring(1);
        return SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : $"@{name}";
    }

    private string Value(IParameterSymbol parameterSymbol)
    {
        if(parameterSymbol.HasExplicitDefaultValue && parameterSymbol.ExplicitDefaultValue is object value)
        {
            return $"({parameterSymbol.Type.ToDisplayString(format)})({SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false)})";
        }
        return parameterSymbol.NullableAnnotation == NullableAnnotation.Annotated ? "null" : string.Empty;
    }
}
