using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules;

public sealed class Rule
{
    internal Rule(Selector subject)
    {
        Subject = subject;
    }

    public Selector Subject
    {
        get;
    }

    public Descriptor? Descriptor
    {
        get; private set;
    }

    internal TDescriptor Then<TDescriptor>(TDescriptor descriptor) where TDescriptor : Descriptor
    {
        Descriptor = descriptor;
        return descriptor;
    }

    internal IEnumerable<Diagnostic> Check(IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return Descriptor?.Check(this, typeContexts, typeUses) ?? [];
    }

    internal bool Covers(TypeUse typeUse)
    {
        return Descriptor is RelationDescriptor relationDescriptor && relationDescriptor.Covers(this, typeUse);
    }
}
