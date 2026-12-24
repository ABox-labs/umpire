namespace ABox.Umpire.Architectures.Rules.Conditions;

public sealed record AllOf<T>(Condition<T> Left, Condition<T> Right): Condition<T>
{
    public override string Text => $"({Left.Text} & {Right.Text})";

    public override bool Fits(T context)
    {
        return Left.Fits(context) && Right.Fits(context);
    }

    internal override IEnumerable<Condition<T>> Parts()
    {
        return Left.Parts().Concat(Right.Parts());
    }
}
