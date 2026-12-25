using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationDescriptor(Selector Subject, Selector Target, DiagnosticDescriptor? DiagnosticDescriptor = null): Descriptor<TypeContext>(DiagnosticDescriptor)
{
    public override bool Fits(TypeContext context)
    {
        return true;
    }

    internal abstract bool Permits(TypeUse typeUse);

    internal bool Covers(Place subject, Place used)
    {
        return Subject.Contains(subject) && Target.Matches(used, subject);
    }
}
