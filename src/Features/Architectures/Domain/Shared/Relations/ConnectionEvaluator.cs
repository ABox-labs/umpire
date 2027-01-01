using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record ConnectionEvaluator(ConnectionKind ConnectionKind, Type Type, ResultTrait? Result, int? At): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor otherPlace = new(
        "UMP019",
        "Connected type in another place",
        "{0} type '{1}' and {2} type '{3}' must be in the same {4}, because one is a {5} of the other. Fix: move '{1}' or '{3}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public Type? Same
    {
        get; init;
    }

    internal override object Topic => this with { Result = null, Same = null };

    protected override ResultTrait? Expected => Result ?? base.Expected;

    protected override string Phrase => $"{Word} {Type.Title()} as {ConnectionKind.Name}";

    private protected string Connected => Type.Noun("type", Expected?.Determiner);

    private protected string Position => At is int at ? $"{ConnectionKind.Name} number {at + 1}" : English.WithArticle(ConnectionKind.Name);

    private protected string InSame => Same is null ? string.Empty : $" in the same {Same.Name}";

    private protected abstract DiagnosticDescriptor NumberDescriptor
    {
        get;
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [Diagnostic.Create(NumberDescriptor, context.Location, context.ConceptName, context.Name, matches.Count, Type.Title(), expected, ConnectionKind.Name)];
    }

    private protected override IEnumerable<Diagnostic> CheckMatches(TypeContext context, IReadOnlyList<IRuleContext> matches)
    {
        return matches.OfType<TypeContext>()
            .Where(other => !IsInSame(context, other))
            .Select(other => Diagnostic.Create(otherPlace, context.Location, context.ConceptName, context.Name, other.ConceptName, other.Name, Same!.Name, ConnectionKind.Name));
    }

    private bool IsInSame(TypeContext context, TypeContext other)
    {
        return Same is null || (context.PlaceOf(Same) is Place place && other.PlaceOf(Same)?.Name == place.Name);
    }
}
