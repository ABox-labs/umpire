namespace ABox.Umpire.App.Features.Compilations.Domain.Shared;

internal static class TypeUseLines
{
    public static IEnumerable<TypeUse> OnePerLine(this IEnumerable<TypeUse> typeUses)
    {
        return typeUses
            .GroupBy(typeUse => new { typeUse.Subject, typeUse.Used, typeUse.Location.SourceTree })
            .SelectMany(group => Innermost(group).DistinctBy(typeUse => typeUse.Location.GetLineSpan().StartLinePosition.Line));
    }

    private static IEnumerable<TypeUse> Innermost(IEnumerable<TypeUse> typeUses)
    {
        return typeUses.Where(typeUse => !typeUses.Any(other => other.Location.SourceSpan.Length < typeUse.Location.SourceSpan.Length && typeUse.Location.SourceSpan.Contains(other.Location.SourceSpan)));
    }
}
