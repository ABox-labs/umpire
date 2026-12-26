using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public abstract record RelationEvaluator(Selector Subject, Selector Target): Evaluator<TypeContext>
{
    private readonly List<Type> boundaries = new();

    public Selector Target { get; internal set; } = Target;

    internal string TargetText => Target.Text + string.Concat(boundaries.Select(boundary => $" in other {boundary.Name}"));

    public override IEnumerable<Diagnostic> Findings(TypeContext context)
    {
        return [];
    }

    internal abstract bool Permits(TypeUse typeUse);

    internal void Cross(Type boundary)
    {
        boundaries.Add(boundary);
    }

    internal bool Covers(Place subject, Place used)
    {
        return Subject.SelectsAround(subject) && Target.Selects(used) && boundaries.All(boundary => IsCrossed(boundary, subject, used));
    }

    private bool IsCrossed(Type boundary, Place subject, Place used)
    {
        return used.Of(boundary) is Place to && subject.Of(boundary) is Place from && to.Address != from.Address;
    }
}
