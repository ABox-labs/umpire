using Umpire.Definition.Concepts;

namespace Umpire.Definition.Rules;

public sealed class RuleBook
{
    private readonly List<Denies> denies = new List<Denies>();

    internal RuleBook()
    {
    }

    public IReadOnlyList<Denies> Denies => denies;

    public Selector For<TConcept>() where TConcept : Concept
    {
        return new Selector(typeof(TConcept), this);
    }

    internal void Add(Denies rule)
    {
        denies.Add(rule);
    }
}
