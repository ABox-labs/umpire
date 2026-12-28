namespace ABox.Umpire.Architectures.Placements;

internal static class ConceptTypes
{
    public static Type? RealType(this Type concept)
    {
        for(Type? type = concept; type is not null; type = type.BaseType)
        {
            if(type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Concept<>))
            {
                return type.GenericTypeArguments[0];
            }
        }
        return null;
    }

    public static bool IsChildOf(this Type concept, Type other)
    {
        return concept.IsSubclassOf(other)
            || (concept.RealType() is Type child && other.RealType() is Type parent && child != parent && parent.IsAssignableFrom(child));
    }
}
