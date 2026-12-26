using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Traits;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class AreStep
{
    public static void Are(this TypeRule typeRule, params Trait[] traits)
    {
        typeRule.Then(new Are(traits));
    }
}
