namespace Umpire.Definition.Traits;

public sealed record Not<T>(Trait<T> Trait): Trait<T>
{
    public override string Text => $"!{Trait.Text}";

    public override bool Fits(T context)
    {
        return !Trait.Fits(context);
    }
}
