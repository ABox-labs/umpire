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
    public HasEvaluator(Type type, FilterTrait trait) : this(type, null, trait)
    {
    }

    internal IReadOnlyList<Named> Named
    {
        get; init;
    } = [];

    protected override ResultTrait? Expected => Result;

    private protected override string Limits => string.Concat(Named.Select(named => $", with {named.Type.Noun("type")} as {English.WithArticle(named.ConnectionKind.Name)}"));

    private protected override string Tail => string.Concat(Named.Select(named => "." + CSharp.Call($"With{named.ConnectionKind.GetType().Name}", [KeyValuePair.Create<string, object>(string.Empty, named.Type)])));

    internal override object Topic => Type;

    private MemberSelector Member => new(Type, Trait);

    protected override IEnumerable<IRuleContext> Matches(PlaceContext context)
    {
        return context.Types.Select(context.TypeOf).Where(Selects);
    }

    private protected override IEnumerable<Finding> CheckMatches(PlaceContext context, IReadOnlyList<IRuleContext> matches)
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
        return Member.Selects(type, type);
    }

    private IEnumerable<Finding> Missing(PlaceContext context, INamedTypeSymbol owner)
    {
        return Named
            .Where(named => !context.Get<TypeConnections>().From[owner].Where(connection => connection.Kind == named.ConnectionKind).Select(connection => connection.Type).Where(context.Contains).Any(type => new HasEvaluator(named.Type).Selects(context.TypeOf(type))))
            .Select(named => new Finding(context, owner.SourceLocation(), [context.TypeOf(owner)]));
    }
}
