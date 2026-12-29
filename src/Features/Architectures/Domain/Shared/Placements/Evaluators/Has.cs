using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record Has(Type Type, Trait<PlaceContext>? Trait): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP017",
        "Wrong number of types",
        "{0} place '{1}' has {2} {3}, and {3} must be {4}. Fix: change the number of {3} in '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor noArgument = new(
        "UMP021",
        "No generic argument of the place",
        "{0} type '{1}' has no {2} of place '{3}' as a generic argument. Fix: change the generic arguments of '{1}', or move '{1}' to the place of its {2}.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal IReadOnlyList<Type> Arguments
    {
        get; init;
    } = [];

    protected override string Phrase => $"Has {Type.Title()}{string.Concat(Arguments.Select(argument => $" with generic argument {argument.Title()}"))}";

    internal override object Topic => Type;

    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        PlaceContext contents = context with { Types = context.Types.Where(namedTypeSymbol => Selects(context.Placement, namedTypeSymbol)).ToArray() };
        return new Count(Trait).Unmet(contents)
            .Select(trait => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, contents.Types.Count, Type.Title(), trait))
            .Concat(contents.Types.Where(namedTypeSymbol => !namedTypeSymbol.IsAbstract).SelectMany(namedTypeSymbol => Missing(context, namedTypeSymbol)));
    }

    internal bool Selects(Placement placement, INamedTypeSymbol namedTypeSymbol)
    {
        return IsType(namedTypeSymbol) || placement.Resolves(Type, namedTypeSymbol);
    }

    private IEnumerable<Diagnostic> Missing(PlaceContext context, INamedTypeSymbol owner)
    {
        INamedTypeSymbol[] arguments = context.GenericArguments.Of(owner).Select(genericArgument => genericArgument.Type).Where(context.Contains).ToArray();
        return Arguments
            .Where(type => !arguments.Any(argument => new Has(type, null).Selects(context.Placement, argument)))
            .Select(type => Diagnostic.Create(noArgument, owner.SourceLocation(), context.ConceptName, owner.Name, type.Title(), context.Name));
    }

    private bool IsType(INamedTypeSymbol namedTypeSymbol)
    {
        if(Trait?.Includes<OwnType<PlaceContext>>() == true)
        {
            return namedTypeSymbol.HasName(Type);
        }
        return namedTypeSymbol.Is(Type);
    }
}
