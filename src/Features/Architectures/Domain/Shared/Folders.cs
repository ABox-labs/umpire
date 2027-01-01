using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures;

internal static class Folders
{
    public static TConcept RequireFolder<TConcept>(this TConcept concept) where TConcept : ConceptBase
    {
        return concept is IConceptResolver
            ? throw new ArgumentException($"{(concept is NamedType namedType ? namedType.Type : concept.GetType()).Name} has no folder, because it selects types. A group, and a concept that contains others, needs a folder.")
            : concept;
    }
}
