using ABox.Types.Generics;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Map;

internal static class ConceptTypes
{
    public static string Noun(this Type concept)
    {
        return (concept.RealType() ?? concept).Title();
    }

    public static string Noun(this Type concept, string noun, string? determiner = null)
    {
        return English.Count(determiner, $"{concept.Noun()} {noun}");
    }

    public static Type? RealType(this Type concept)
    {
        return ClosedBase.OfSelfOrBase(concept, typeof(Concept<>))?.GenericTypeArguments[0];
    }

    public static bool IsChildOf(this Type concept, Type other)
    {
        return concept.IsSubclassOf(other)
            || (concept.RealType() is Type child && other.RealType() is Type parent && child != parent && parent.IsAssignableFrom(child));
    }
}
