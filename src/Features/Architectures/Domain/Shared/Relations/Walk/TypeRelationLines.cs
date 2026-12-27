namespace ABox.Umpire.Architectures.Relations.Walk;

internal static class TypeRelationLines
{
    public static IEnumerable<TypeRelation> OnePerLine(this IEnumerable<TypeRelation> typeRelations)
    {
        return typeRelations
            .GroupBy(typeRelation => new { typeRelation.Subject, typeRelation.Used, typeRelation.Location.GetLineSpan().Path })
            .SelectMany(group => Innermost(group).DistinctBy(typeRelation => typeRelation.Location.GetLineSpan().StartLinePosition.Line));
    }

    private static IEnumerable<TypeRelation> Innermost(IEnumerable<TypeRelation> typeRelations)
    {
        return typeRelations.Where(typeRelation => !typeRelations.Any(other => other.Location.SourceSpan.Length < typeRelation.Location.SourceSpan.Length && typeRelation.Location.SourceSpan.Contains(other.Location.SourceSpan)));
    }
}
