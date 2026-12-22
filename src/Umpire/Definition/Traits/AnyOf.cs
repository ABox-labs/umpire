namespace Umpire.Definition.Traits;

public sealed record AnyOf<T>(Trait<T> Left, Trait<T> Right): Trait<T>
{
    public override string Text => $"({Left.Text} | {Right.Text})";

    public override bool Fits(T context)
    {
        return Left.Fits(context) || Right.Fits(context);
    }
}
