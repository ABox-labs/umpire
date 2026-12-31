namespace ABox.Umpire.Architectures.Rules.Traits;

public sealed record Never: ResultTrait
{
    public override bool AcceptsMatches => false;

    public override bool Check(IReadOnlyList<IRuleContext> matches)
    {
        return matches.Count == 0;
    }
}
