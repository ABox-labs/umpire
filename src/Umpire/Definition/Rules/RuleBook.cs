using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;
using Umpire.Definition.Architectures;
using Umpire.Definition.Concepts;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public sealed class RuleBook
{
    private readonly List<Descriptor> descriptors = new();

    internal RuleBook()
    {
    }

    public IReadOnlyList<Descriptor> Descriptors => descriptors;

    public Subject For<TConcept>() where TConcept : Concept
    {
        return new Subject(new Selector(typeof(TConcept)), this);
    }

    internal IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses, Relation relation)
    {
        IEnumerable<Diagnostic> diagnostics = descriptors.SelectMany(descriptor => descriptor.Check(conceptMap, typeUses));
        return relation == Relation.Denied
            ? diagnostics.Concat(new RelationCheck(conceptMap, typeUses).Check(descriptors.OfType<RelationDescriptor>().ToArray()))
            : diagnostics;
    }

    internal void Add(Descriptor descriptor)
    {
        descriptors.Add(descriptor);
    }
}
