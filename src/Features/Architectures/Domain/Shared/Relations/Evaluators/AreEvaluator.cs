using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record AreEvaluator(TypeTrait Trait): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP010",
        "Trait does not match",
        "{0} type '{1}' must be {2}{3}. Fix: change '{1}' to make it {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private string? Subject
    {
        get; init;
    }

    protected override string Phrase => $"Are {Trait}";

    protected override string Verb => "be";

    protected override string Object => (IsNegative ? !Trait : Trait).Sentence;

    private protected override string Modal => IsNegative ? "must not" : "must";

    private bool IsNegative => Trait.Operation == Operation.Not;

    internal override object Topic => Trait.Topic;

    internal override Evaluator<TypeContext> For(Rule<TypeContext> rule)
    {
        return this with { Subject = rule.Subject };
    }

    internal override IEnumerable<Evaluator<TypeContext>> Split()
    {
        if(IsJoined)
        {
            return [this];
        }
        return Trait.Parts(Operation.And).Select(trait => this with { Trait = (TypeTrait)trait });
    }

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return Trait.Matches(context) ? [context] : [];
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return Trait.Parts(Operation.And)
            .Where(trait => !trait.Matches(context))
            .Select(trait => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, trait, Subject is null ? string.Empty : $", and {Subject} requires {trait}"));
    }
}
