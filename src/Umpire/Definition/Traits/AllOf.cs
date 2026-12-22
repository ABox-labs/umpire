namespace Umpire.Definition.Traits;

public sealed record AllOf<T>(Trait<T> Left, Trait<T> Right): Trait<T>
{
    public override string Text => $"{Left.Text} & {Right.Text}";

    public override bool Fits(T context)
    {
        return Left.Fits(context) && Right.Fits(context);
    }

    internal override IEnumerable<Trait<T>> Misfits(T context)
    {
        return Left.Misfits(context).Concat(Right.Misfits(context));
    }
}
