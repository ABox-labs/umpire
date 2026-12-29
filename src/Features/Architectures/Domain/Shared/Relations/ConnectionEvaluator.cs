using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

internal abstract record ConnectionEvaluator(ConnectionKind ConnectionKind, Type Type, Trait<PlaceContext>? Trait, int? Position): Evaluator<TypeContext>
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

    internal override object Topic => this with { Trait = null, Same = null };

    protected override string Phrase => $"{GetType().Name} {Type.Title()} as {ConnectionKind.Name}";

    private protected abstract DiagnosticDescriptor WrongNumber
    {
        get;
    }

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        TypeContext[] connected = Connected(context).ToArray();
        return new Count(Trait).Unmet(context.With(connected))
            .Select(trait => Diagnostic.Create(WrongNumber, context.Location, context.ConceptName, context.Name, connected.Length, Type.Title(), trait, ConnectionKind.Name))
            .Concat(connected.Where(other => !IsInSame(context, other)).Select(other => Diagnostic.Create(otherPlace, context.Location, context.ConceptName, context.Name, other.ConceptName, other.Name, Same!.Name, ConnectionKind.Name)));
    }

    private protected abstract IEnumerable<TypeContext> Connected(TypeContext context);

    private bool IsInSame(TypeContext context, TypeContext other)
    {
        return Same is null || (context.Place.Of(Same) is Place place && other.Place.Of(Same)?.Name == place.Name);
    }
}
