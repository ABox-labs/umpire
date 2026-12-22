namespace Umpire.Definition.Traits;

public abstract record Trait<T>
{
    public virtual string Text => GetType().Name;

    public abstract bool Fits(T context);

    internal virtual IEnumerable<Trait<T>> Misfits(T context)
    {
        return Fits(context) ? [] : [this];
    }

    public static Trait<T> operator &(Trait<T> left, Trait<T> right) => new AllOf<T>(left, right);

    public static Trait<T> operator |(Trait<T> left, Trait<T> right) => new AnyOf<T>(left, right);

    public static Trait<T> operator !(Trait<T> trait) => new Not<T>(trait);
}
