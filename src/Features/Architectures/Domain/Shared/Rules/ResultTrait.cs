namespace ABox.Umpire.Architectures.Rules;

public abstract record ResultTrait: Trait<ResultTrait>
{
    public abstract bool Check(IReadOnlyList<IRuleContext> matches);
}
