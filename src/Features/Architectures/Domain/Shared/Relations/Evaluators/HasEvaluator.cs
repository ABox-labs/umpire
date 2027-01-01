using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record HasEvaluator(Type Type, ResultTrait? Result = null, FilterTrait? Trait = null): Evaluator<PlaceContext>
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

    public HasEvaluator(Type type, FilterTrait trait) : this(type, null, trait)
    {
    }

    internal IReadOnlyList<Named> Named
    {
        get; init;
    } = [];

    protected override ResultTrait? Expected => Result;

    protected override string Phrase => $"Has {Type.Title()}{string.Concat(Named.Select(named => $" with {named.ConnectionKind.Name} {named.Type.Title()}"))}";

    protected override string Object => $"{Target.Describe("type", Result?.Determiner)}{string.Concat(Named.Select(named => $", with {named.Type.Noun("type")} of the same place as {English.WithArticle(named.ConnectionKind.Name)}"))}";

    internal override object Topic => Type;

    private MemberSelector Target => new(Type, Trait);

    protected override IEnumerable<IRuleContext> Matches(PlaceContext context)
    {
        return context.Types.Select(context.TypeOf).Where(Selects);
    }

    protected override IEnumerable<Diagnostic> Report(PlaceContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, matches.Count, Type.Title(), expected)];
    }

    private protected override IEnumerable<Diagnostic> CheckMatches(PlaceContext context, IReadOnlyList<IRuleContext> matches)
    {
        return matches.OfType<TypeContext>().Select(type => type.NamedTypeSymbol).Where(type => !type.IsAbstract).SelectMany(type => Missing(context, type));
    }

    private protected override bool Meets(PlaceContext context)
    {
        return base.Meets(context) && (Result is { AcceptsMatches: false } || Matches(context).Any());
    }

    internal override Evaluator<PlaceContext> WithDefault(ResultTrait defaultResult)
    {
        return Result is null ? this with { Result = defaultResult } : this;
    }

    internal HasEvaluator With(ConnectionKind connectionKind, Type type)
    {
        return this with { Named = [.. Named, new Named(connectionKind, type)] };
    }

    internal bool Selects(TypeContext type)
    {
        return Target.Selects(type, type);
    }

    private IEnumerable<Diagnostic> Missing(PlaceContext context, INamedTypeSymbol owner)
    {
        return Named
            .Where(named => !context.Get<TypeConnections>().From[owner].Where(connection => connection.Kind == named.ConnectionKind).Select(connection => connection.Type).Where(context.Contains).Any(type => new HasEvaluator(named.Type).Selects(context.TypeOf(type))))
            .Select(named => Diagnostic.Create(noConnection, owner.SourceLocation(), context.ConceptName, owner.Name, named.Type.Title(), context.Name, named.ConnectionKind.Name));
    }
}
