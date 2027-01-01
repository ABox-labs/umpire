namespace ABox.Umpire.Architectures.Rules.Traits;

public sealed record AtMostOne: ResultTrait
{
    public override bool Check(IReadOnlyList<IRuleContext> matches)
    {
        return matches.Count <= 1;
    }
}
