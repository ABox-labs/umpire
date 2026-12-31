namespace ABox.Umpire.Architectures.Rules;

public abstract record ResultTrait: Trait<ResultTrait>
{
    public virtual bool AcceptsMatches => true;

    public abstract bool Check(IReadOnlyList<IRuleContext> matches);
}
