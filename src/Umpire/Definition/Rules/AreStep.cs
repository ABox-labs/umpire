using Umpire.Definition.Conditions;
using Umpire.Definition.Rules.Descriptors;

namespace Umpire.Definition.Rules;

public static class AreStep
{
    public static void Are(this Rule rule, Condition<TypeContext> condition)
    {
        rule.Then(new Are(condition));
    }
}
