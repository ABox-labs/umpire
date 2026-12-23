using ABox.Umpire.Definition.Conditions;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Traits;

public abstract record Trait<T>(DiagnosticDescriptor DiagnosticDescriptor): Condition<T> where T : ITraitContext
{
    public virtual IReadOnlyList<object> Details(T context)
    {
        return [];
    }
}
