using Microsoft.CodeAnalysis;
using Umpire.Definition.Conditions;

namespace Umpire.Definition.Traits;

public abstract record Trait<T>(DiagnosticDescriptor DiagnosticDescriptor): Condition<T> where T : ITraitContext
{
    public virtual IReadOnlyList<object> Details(T context)
    {
        return [];
    }
}
