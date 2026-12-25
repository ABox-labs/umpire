namespace ABox.Umpire.Architectures.Rules.Conditions;

public abstract record Condition<T>
{
    public virtual string Text => GetType().Name;

    public abstract bool Fits(T context);

    internal virtual IEnumerable<Condition<T>> Parts()
    {
        return [this];
    }

    public static Condition<T> operator &(Condition<T> left, Condition<T> right) => new AllOf<T>(left, right);

    public static Condition<T> operator |(Condition<T> left, Condition<T> right) => new AnyOf<T>(left, right);

    public static Condition<T> operator !(Condition<T> condition) => new Not<T>(condition);
}
