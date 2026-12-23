namespace ABox.Umpire.Definition.Conditions;

public abstract record Condition<T>
{
    public virtual string Text => GetType().Name;

    public abstract bool Fits(T context);

    public static Condition<T> operator &(Condition<T> left, Condition<T> right) => new AllOf<T>(left, right);

    public static Condition<T> operator |(Condition<T> left, Condition<T> right) => new AnyOf<T>(left, right);

    public static Condition<T> operator !(Condition<T> condition) => new Not<T>(condition);
}
