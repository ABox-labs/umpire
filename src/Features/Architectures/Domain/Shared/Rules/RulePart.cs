using System.Diagnostics.CodeAnalysis;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Rules;

public abstract record RulePart
{
    private protected RulePart()
    {
    }

    protected internal virtual string? SentenceText => null;

    internal string Word => GetType().Word();

    internal abstract Operation? Operation
    {
        get; private protected init;
    }

    internal abstract IReadOnlyList<RulePart> Operands
    {
        get;
    }

    internal IEnumerable<KeyValuePair<string, object>> Arguments => GetType().GetConstructors()
        .MaxBy(constructor => constructor.GetParameters().Length)!
        .GetParameters()
        .Select(parameter => KeyValuePair.Create(parameter.Name!, GetType().GetProperty(parameter.Name!)?.GetValue(this)))
        .Where(argument => argument.Value is not null)
        .Select(argument => KeyValuePair.Create(argument.Key, argument.Value!));
}

public abstract record RulePart<TPart>: RulePart where TPart : RulePart<TPart>
{
    private protected RulePart()
    {
    }

    [MemberNotNullWhen(true, nameof(Operation), nameof(Left), nameof(Right))]
    internal bool IsJoined => Operation is not null;

    internal override Operation? Operation
    {
        get; private protected init;
    }

    internal override IReadOnlyList<RulePart> Operands => IsJoined ? [Left, Right] : [];

    internal TPart? Left
    {
        get; private init;
    }

    internal TPart? Right
    {
        get; private protected init;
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
}
