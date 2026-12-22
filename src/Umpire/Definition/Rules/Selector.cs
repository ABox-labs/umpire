using Umpire.Definition.Concepts;
using Umpire.Definition.Rules.Descriptors;

namespace Umpire.Definition.Rules;

public sealed class Selector
{
    private readonly Type subject;
    private readonly RuleBook ruleBook;

    internal Selector(Type subject, RuleBook ruleBook)
    {
        this.subject = subject;
        this.ruleBook = ruleBook;
    }

    public void Denies<TConcept>() where TConcept : Concept
    {
        ruleBook.Add(new Denies(subject, typeof(TConcept)));
    }
}
