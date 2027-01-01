namespace ABox.Umpire.Architectures.Rules;

public abstract record ResultTrait: Trait<ResultTrait>
{
    public virtual bool AcceptsMatches => true;

    internal virtual string Modal => AcceptsMatches ? "must" : "must not";

    internal virtual string? Determiner => Modal == "must" ? Sentence : null;

    public abstract bool Check(IReadOnlyList<IRuleContext> matches);
}
