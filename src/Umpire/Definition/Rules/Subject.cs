using Umpire.Definition.Concepts;
using Umpire.Definition.Rules.Descriptors;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Rules;

public sealed class Subject
{
    private readonly Selector selector;
    private readonly RuleBook ruleBook;

    internal Subject(Selector selector, RuleBook ruleBook)
    {
        this.selector = selector;
        this.ruleBook = ruleBook;
    }

    public Subject And<TConcept>() where TConcept : Concept
    {
        selector.Add(typeof(TConcept));
        return this;
    }

    public Subject Under<TConcept>() where TConcept : Concept
    {
        selector.Narrow(typeof(TConcept));
        return this;
    }

    public Target Denies<TConcept>() where TConcept : Concept
    {
        return Relation<TConcept>(target => new Denies(selector, target));
    }

    public void Are(Trait<TypeContext> trait)
    {
        ruleBook.Add(new Are(selector, trait));
    }

    public Target Uses<TConcept>() where TConcept : Concept
    {
        return Relation<TConcept>(target => new Uses(selector, target));
    }

    private Target Relation<TConcept>(Func<Target, RelationDescriptor> relationDescriptor) where TConcept : Concept
    {
        Target target = new(new Selector(typeof(TConcept)));
        ruleBook.Add(relationDescriptor(target));
        return target;
    }
}
