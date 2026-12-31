using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Counts;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record HasEvaluator(Type Type, Count? Count = null, Trait? Trait = null): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP017",
        "Wrong number of types",
        "{0} place '{1}' has {2} {3}, and {3} must be {4}. Fix: change the number of {3} in '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor noConnection = new(
        "UMP021",
        "No connected type of the place",
        "{0} type '{1}' has no {2} of place '{3}' as a {4}. Fix: change the {4} of '{1}', or move '{1}' to the place of its {2}.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public HasEvaluator(Type type, Trait trait) : this(type, null, trait)
    {
    }

    internal IReadOnlyList<Named> Named
    {
        get; init;
    } = [];

    protected override string Phrase => $"Has {Type.Title()}{string.Concat(Named.Select(named => $" with {named.ConnectionKind.Name} {named.Type.Title()}"))}";

    internal override object Topic => Type;

    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        INamedTypeSymbol[] found = context.Types.Where(type => Selects(context.TypeOf(type))).ToArray();
        Count count = Count ?? new Required();
        IEnumerable<Diagnostic> missing = found.Where(type => !type.IsAbstract).SelectMany(type => Missing(context, type));
        return count.Accepts(found.Length)
            ? missing
            : missing.Prepend(Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, found.Length, Type.Title(), count));
    }

    internal HasEvaluator With(ConnectionKind connectionKind, Type type)
    {
        return this with { Named = [.. Named, new Named(connectionKind, type)] };
    }

    internal bool Selects(TypeContext type)
    {
        return new Member(Type).Matches(type) && (Trait is null || new Asked(Type, Trait).Matches(type));
    }

    private IEnumerable<Diagnostic> Missing(PlaceContext context, INamedTypeSymbol owner)
    {
        return Named
            .Where(named => !context.Get<TypeConnections>().From[owner].Where(connection => connection.Kind == named.ConnectionKind).Select(connection => connection.Type).Where(context.Contains).Any(type => new HasEvaluator(named.Type).Selects(context.TypeOf(type))))
            .Select(named => Diagnostic.Create(noConnection, owner.SourceLocation(), context.ConceptName, owner.Name, named.Type.Title(), context.Name, named.ConnectionKind.Name));
    }
}
