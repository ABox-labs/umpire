using Umpire.Definition.Concepts;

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

    internal void Add(Descriptor descriptor)
    {
        descriptors.Add(descriptor);
    }
}
