namespace ABox.Umpire.Architectures.Rules.Traits;

public sealed record Forbidden: ResultTrait
{
    public override bool AcceptsMatches => false;

    public override bool Check(IReadOnlyList<IRuleContext> matches)
    {
        return matches.Count == 0;
    }
}
