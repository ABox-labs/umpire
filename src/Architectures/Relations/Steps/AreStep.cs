using ABox.Umpire.Architectures.Rules.Conditions;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class AreStep
{
    public static void Are(this TypeRule typeRule, Condition<TypeContext> condition)
    {
        typeRule.Then(condition);
    }
}
