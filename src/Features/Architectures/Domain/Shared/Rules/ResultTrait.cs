namespace ABox.Umpire.Architectures.Rules;

public abstract record ResultTrait: Trait<ResultTrait>
{
    public virtual bool AcceptsMatches => true;

    protected internal virtual string Modal => AcceptsMatches ? "must" : "must not";

    internal string? Determiner => Modal == "must" ? Sentence : null;

    public abstract bool Check(IReadOnlyList<IRuleContext> matches);
}
