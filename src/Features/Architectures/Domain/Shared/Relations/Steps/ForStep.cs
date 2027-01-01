using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Statements;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static partial class ForStep
{
    public static TypeSubject For(this RuleBook ruleBook, Type type, FilterTrait? trait = null)
    {
        TypeRule typeRule = ruleBook.Add(new TypeRule(ruleBook, new OfSubjectSelector(type, trait)) { Author = StatementAuthor.Find() });
        return new TypeSubject(typeRule, (operation, other, limit) => typeRule.Selector = typeRule.Selector.Add(operation, new OfSubjectSelector(other, limit)));
    }
}
