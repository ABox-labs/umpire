namespace ABox.Umpire.Definition.Rules.Traits;

public static class RuleTraits
{
    public static RuleTrait Record { get; } = new Record();

    public static RuleTrait Abstract { get; } = new Abstract();

    public static RuleTrait Sealed { get; } = new Sealed();
}
