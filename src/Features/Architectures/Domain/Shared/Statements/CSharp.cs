using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis.CSharp;

namespace ABox.Umpire.Architectures.Statements;

internal static class CSharp
{
    internal sealed record Code(string Text);

    public static string Call(string step, IReadOnlyCollection<object> arguments)
    {
        Type[] types = arguments.OfType<Type>().ToArray();
        bool isGeneric = types.Length > 0 && !types.Any(type => type.IsGenericTypeDefinition);
        string typeArguments = isGeneric ? $"<{string.Join(", ", types.Select(Name))}>" : string.Empty;
        return $"{char.ToUpperInvariant(step[0])}{step[1..]}{typeArguments}({string.Join(", ", arguments.Where(argument => !isGeneric || argument is not Type).Select(Write))})";
    }

    public static string Write(object value)
    {
        return value switch
        {
            Code code => code.Text,
            Type type => $"typeof({Name(type)})",
            Enum => $"{value.GetType().Name}.{value}",
            _ => SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false) ?? $"{value}"
        };
    }

    private static string Name(Type type)
    {
        if(!type.IsGenericType || type.IsGenericTypeDefinition)
        {
            return type.Title();
        }
        return $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(Name))}>";
    }
}
