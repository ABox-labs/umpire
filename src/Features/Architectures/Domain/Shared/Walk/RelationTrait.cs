namespace ABox.Umpire.Architectures.Walk;

public abstract record RelationTrait
{
    public abstract bool Check(SyntaxContext context);
}
