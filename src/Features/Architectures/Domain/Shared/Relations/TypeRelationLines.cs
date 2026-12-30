using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

internal sealed record RelationLine(TypeRelation Relation, Location Location);

internal static class TypeRelationLines
{
    public static IEnumerable<RelationLine> OnePerLine(this IEnumerable<TypeRelation> typeRelations)
    {
        return typeRelations
            .SelectMany(typeRelation => typeRelation.Locations.Select(location => new RelationLine(typeRelation, location)))
            .GroupBy(line => new { line.Relation.Subject, line.Relation.Used, line.Location.GetLineSpan().Path })
            .SelectMany(group => Innermost(group).DistinctBy(line => line.Location.GetLineSpan().StartLinePosition.Line));
    }

    private static IEnumerable<RelationLine> Innermost(IEnumerable<RelationLine> lines)
    {
        return lines.Where(line => !lines.Any(other => other.Location.SourceSpan.Length < line.Location.SourceSpan.Length && line.Location.SourceSpan.Contains(other.Location.SourceSpan)));
    }
}
