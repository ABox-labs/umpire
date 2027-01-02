using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record DeniesNamespaceEvaluator(string Name): Evaluator<TypeContext>
{
    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return Uses(context).Any() ? [] : [context];
    }

    protected override IEnumerable<Finding> Report(TypeContext context, IReadOnlyList<IRuleContext> matches)
    {
        return Uses(context)
            .DistinctBy(location => location.GetLineSpan().StartLinePosition.Line)
            .Select(location => new Finding(context, location, []));
    }

    protected override IEnumerable<FindingLine> Lines(TypeContext context, Finding finding)
    {
        return [new FindingLine("Fix", $"Move the code that uses '{Name}' out of {context.Place.Name}.")];
    }

    private IEnumerable<Location> Uses(TypeContext context)
    {
        IEnumerable<Location> usingLines = context.Get<UsingLines>().ByOwner[context.NamedTypeSymbol]
            .Where(usingLine => IsDenied(usingLine.Name))
            .Select(usingLine => usingLine.Location);
        IEnumerable<Location> typeUses = context.Get<TypeUses>().ByOwner[context.NamedTypeSymbol]
            .Where(typeUse => IsDenied(typeUse.Type.ContainingNamespace.ToDisplayString()))
            .SelectMany(typeUse => typeUse.Locations);
        return usingLines.Concat(typeUses);
    }

    private bool IsDenied(string name)
    {
        return name == Name || name.StartsWith(Name + ".", StringComparison.Ordinal);
    }
}
