using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ABox.Umpire.Generators.Statements;

internal sealed class WordReader(INamedTypeSymbol namedTypeSymbol)
{
    private static readonly string[] baseNames = ["TargetSelector", "PlaceSelector", "TypeSelector", "RelationEvaluator", "Evaluator", "TypeTrait", "FilterTrait", "ResultTrait", "Contents", "PlacementTrait", "Selector", "ConnectionKind"];
    private static readonly SymbolDisplayFormat format = SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);
    private static readonly string[] suffixes = ["Evaluator", "Selector"];

    public IEnumerable<Word> Read()
    {
        INamedTypeSymbol? baseType = BaseTypes().FirstOrDefault(type => baseNames.Contains(type.Name) && type.IsInEngine());
        if(namedTypeSymbol.DeclaredAccessibility != Accessibility.Public || baseType is null || (namedTypeSymbol.IsAbstract && !IsShared(baseType)))
        {
            return [];
        }
        IMethodSymbol[] constructors = Constructors();
        return constructors.Select((constructor, index) => Read(baseType, constructor, index, constructors.Length == 1));
    }

    private Word Read(INamedTypeSymbol baseType, IMethodSymbol constructor, int index, bool isOnly)
    {
        return new Word(
            Name(),
            namedTypeSymbol.ToDisplayString(format),
            baseType.Name,
            baseType.TypeArguments.FirstOrDefault()?.ToDisplayString(format) ?? string.Empty,
            index,
            namedTypeSymbol.IsAbstract,
            isOnly && constructor.Parameters.Select(parameter => parameter.Type.Name).SequenceEqual(["Type", "FilterTrait"]) && !IsPlace(baseType),
            isOnly ? ValueType(constructor) : string.Empty,
            IsPlace(baseType) ? " where T : Concept" : string.Empty,
            new Signature(Parameters(constructor)));
    }

    private static bool IsPlace(INamedTypeSymbol baseType)
    {
        return baseType.Name is "TargetSelector" or "PlaceSelector";
    }

    private string ValueType(IMethodSymbol constructor)
    {
        ImmutableArray<IParameterSymbol> parameters = constructor.Parameters;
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
        return baseType.Name == "Evaluator" && Constructors().Any(constructor => constructor.Parameters.Any(parameter => parameter.Type.Name == "ConnectionKind"));
    }

    private IEnumerable<INamedTypeSymbol> BaseTypes()
    {
        for(INamedTypeSymbol? baseType = namedTypeSymbol.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            yield return baseType;
        }
    }

    private Parameter[] Parameters(IMethodSymbol constructor)
    {
        return constructor.Parameters
            .Where(parameter => parameter.Type.Name != "ConnectionKind")
            .Select(parameter => new Parameter(TypeOf(parameter), Name(parameter), Value(parameter), namedTypeSymbol.IsAbstract ? parameter.Name : string.Empty))
            .ToArray();
    }

    private IMethodSymbol[] Constructors()
    {
        IMethodSymbol[] constructors = namedTypeSymbol.InstanceConstructors.Where(constructor => constructor.DeclaredAccessibility == Accessibility.Public).ToArray();
        return constructors.Length > 0 ? constructors : namedTypeSymbol.InstanceConstructors.Take(1).ToArray();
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
