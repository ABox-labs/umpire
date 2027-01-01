using System.Diagnostics.CodeAnalysis;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Rules;

public abstract record RulePart<TPart> where TPart : RulePart<TPart>
{
    private protected RulePart()
    {
    }

    [MemberNotNullWhen(true, nameof(Operation), nameof(Left), nameof(Right))]
    internal bool IsJoined => Operation is not null;

    internal Operation? Operation
    {
        get; private init;
    }

    internal string Word => GetType().Word();

    private protected virtual string Words => English.Split(Word);

    private protected string Values
    {
        get
        {
            KeyValuePair<string, object>[] values = Arguments.Where(argument => argument.Value is IConvertible).ToArray();
            return values.Length == 1 && !Arguments.Any(argument => argument.Value is Type) ? $" {English.Value(values[0].Value)}" : Named(values);
        }
    }

    private protected IEnumerable<KeyValuePair<string, object>> Arguments => GetType().GetConstructors()
        .MaxBy(constructor => constructor.GetParameters().Length)!
        .GetParameters()
        .Select(parameter => KeyValuePair.Create(parameter.Name!, GetType().GetProperty(parameter.Name!)?.GetValue(this)))
        .Where(argument => argument.Value is not null)
        .Select(argument => KeyValuePair.Create(argument.Key, argument.Value!));

    private protected TPart? Left
    {
        get; private init;
    }

    private protected TPart? Right
    {
        get; init;
    }

    internal TPart Join(Operation operation, TPart part)
    {
        return (TPart)(this with { Operation = operation, Left = (TPart)this, Right = part });
    }

    internal TPart Last => IsJoined ? Right.Last : (TPart)this;

    internal TPart Change(Func<TPart, TPart> change)
    {
        return IsJoined ? (TPart)(this with { Left = Left.Change(change), Right = Right.Change(change) }) : change((TPart)this);
    }

    internal TPart ChangeLast(Func<TPart, TPart> change)
    {
        return IsJoined ? (TPart)(this with { Right = Right.ChangeLast(change) }) : change((TPart)this);
    }

    internal IEnumerable<TPart> Parts(Operation operation)
    {
        if(!IsJoined || Operation != operation)
        {
            return [(TPart)this];
        }
        return Left.Parts(operation).Concat(Right.Parts(operation));
    }

    private static string Named(IReadOnlyCollection<KeyValuePair<string, object>> values)
    {
        return values.Count == 0 ? string.Empty : $" ({string.Join(", ", values.Select(value => $"{English.Split(value.Key)} {English.Value(value.Value)}"))})";
    }
}
