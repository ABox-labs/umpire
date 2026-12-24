using ABox.Umpire.Architectures.Rules.Conditions;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Descriptor<TContext>(DiagnosticDescriptor? DiagnosticDescriptor = null): Condition<TContext> where TContext : IRuleContext
{
    public virtual IReadOnlyList<object> Details(TContext context)
    {
        return [];
    }

    public virtual IEnumerable<Diagnostic> Findings(TContext context)
    {
        return Fits(context) || DiagnosticDescriptor is null
            ? []
            : [Diagnostic.Create(DiagnosticDescriptor, context.Location, [context.ConceptName, context.Name, .. Details(context)])];
    }
}
