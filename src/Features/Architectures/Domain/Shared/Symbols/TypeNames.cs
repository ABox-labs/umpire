namespace ABox.Umpire.Architectures.Symbols;

internal static class TypeNames
{
    private static readonly string[] suffixes = ["Evaluator", "Selector", "Rule"];

    public static string Word(this Type type)
    {
        string suffix = suffixes.FirstOrDefault(suffix => type.Name.EndsWith(suffix, StringComparison.Ordinal), string.Empty);
        return type.Name[..^suffix.Length];
    }

    public static Type Outermost(this Type type)
    {
        return type.DeclaringType?.Outermost() ?? type;
    }

    public static string Title(this Type type)
    {
        if(!type.IsGenericType)
        {
            return type.Name;
        }
        string commas = new(',', type.GetGenericArguments().Length - 1);
        return $"{type.Name.Split('`')[0]}<{commas}>";
    }
}
