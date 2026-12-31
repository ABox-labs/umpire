namespace ABox.Umpire.Architectures.Symbols;

internal static class TypeNames
{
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
