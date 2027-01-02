using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Sentences;

internal static class ConceptText
{
    public static string Noun(this Type concept)
    {
        return (concept.RealType() ?? concept).Title();
    }
}
