namespace ABox.Umpire.Architectures;

internal static class Folders
{
    public static Type RequireFolder(this Type concept)
    {
        return concept.IsAssignableTo(typeof(IConceptResolver))
            ? throw new ArgumentException($"{concept.Name} has no folder, because it implements {nameof(IConceptResolver)}. AddGroup, Under, InOther and InSame need a concept with a folder.")
            : concept;
    }
}
