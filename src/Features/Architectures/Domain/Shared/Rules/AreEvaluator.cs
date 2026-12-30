using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public sealed record AreEvaluator<TContext>(Trait<TContext> Trait): Evaluator<TContext> where TContext : IRuleContext
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP010",
        "Trait does not match",
        "{0} {1} must be {2}{4}. Fix: change {3} to make it {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private string? Subject
    {
        get; init;
    }

    protected override string Phrase => $"Are {Trait}";

    internal override object Topic => Trait.Topic;

    internal override Evaluator<TContext> For(Rule<TContext> rule)
    {
        return this with { Subject = rule.Subject };
    }

    internal override IEnumerable<Evaluator<TContext>> Split()
    {
        if(IsJoined)
        {
            return [this];
        }
        return Trait.Parts(Operation.And).Select(trait => this with { Trait = trait });
    }

    protected override IEnumerable<Diagnostic> Check(TContext context)
    {
        return Trait.Parts(Operation.And)
            .Where(trait => !trait.Matches(context))
            .Select(trait => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Description, trait, context.FixTarget, Subject is null ? string.Empty : $", and {Subject} requires {trait}"));
    }
}
