namespace ABox.Umpire.Architectures.Rules.Conditions;

public sealed record Not<T>(Condition<T> Condition): Condition<T>
{
    public override string Text => $"!{Condition.Text}";

    public override bool Fits(T context)
    {
        return !Condition.Fits(context);
    }
}
