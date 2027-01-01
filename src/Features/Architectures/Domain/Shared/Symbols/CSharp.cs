using System.Collections;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis.CSharp;

namespace ABox.Umpire.Architectures.Symbols;

internal static class CSharp
{
    public static string Call(string step, IReadOnlyCollection<KeyValuePair<string, object>> arguments)
    {
        Type[] types = arguments.Select(argument => argument.Value).OfType<Type>().ToArray();
        bool isGeneric = types.Length > 0 && !types.Any(type => type.IsGenericTypeDefinition);
        string typeArguments = isGeneric ? $"<{string.Join(", ", types.Select(Name))}>" : string.Empty;
        IEnumerable<string> values = arguments.Where(argument => !isGeneric || argument.Value is not Type).SelectMany(Argument);
        return $"{step}{typeArguments}({string.Join(", ", values)})";
    }

    public static string Name(Type type)
    {
        if(!type.IsGenericType || type.IsGenericTypeDefinition)
        {
            return type.Title();
        }
        return $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(Name))}>";
    }

    private static IEnumerable<string> Argument(KeyValuePair<string, object> argument)
    {
        if(argument.Value is IEnumerable values and not string)
        {
            return values.Cast<object>().Select(Value);
        }
        return [argument.Key.Length == 0 ? Value(argument.Value) : $"{argument.Key}: {Value(argument.Value)}"];
    }

    private static string Value(object value)
    {
        return value switch
        {
            Type type => $"typeof({Name(type)})",
            IRulePart part => part.Code,
            Enum => $"{value.GetType().Name}.{value}",
            _ => SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false) ?? $"{value}"
        };
    }
}
