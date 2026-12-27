using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

internal sealed record JoinedEvaluator<TContext>(Operation Operation, IReadOnlyList<Evaluator<TContext>> Sides): Evaluator<TContext> where TContext : IRuleContext
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP016",
        "Nor does not hold",
        "{0} '{1}' must not match {2}, and the rule is '{3}'. Fix: change '{1}' so that it does not match {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override string Text => $"({string.Join($" {Operation.Name} ", Sides.Select(side => side.Text))})";

    internal override bool CoversNested => Sides[0].CoversNested;

    public override IEnumerable<Diagnostic> Findings(TContext context)
    {
        if(Operation == Operation.Nor)
        {
            return Sides.Where(side => side.IsMet(context)).Select(side => Finding(context, side));
        }
        if(Operation == Operation.Or && Sides.Any(side => !side.Findings(context).Any()))
        {
            return [];
        }
        return Sides.SelectMany(side => side.Findings(context));
    }

    internal override Evaluator<TContext> Join(Operation operation, Evaluator<TContext> evaluator)
    {
        return operation == Operation ? this with { Sides = [.. Sides, evaluator] } : base.Join(operation, evaluator);
    }

    internal override IEnumerable<Evaluator<TContext>> Parts()
    {
        if(Operation == Operation.Nor)
        {
            return [];
        }
        return Sides.SelectMany(side => side.Parts());
    }

    private Diagnostic Finding(TContext context, Evaluator<TContext> side)
    {
        return Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, side.Text, Text);
    }
}
