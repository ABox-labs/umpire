using ABox.Umpire.Definition.Conditions;
using ABox.Umpire.Definition.Rules.Descriptors;

namespace ABox.Umpire.Definition.Rules;

public static class AreStep
{
    public static void Are(this Rule rule, Condition<TypeContext> condition)
    {
        rule.Then(new Are(condition));
    }
}
