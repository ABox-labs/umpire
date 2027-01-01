using System.Diagnostics.CodeAnalysis;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Rules;

public abstract record RulePart<TPart> where TPart : RulePart<TPart>
{
    private static readonly string[] suffixes = ["Evaluator", "Selector"];

    private protected RulePart()
    {
    }

    public string Text => IsJoined ? Operation.Describe(Parts(Operation).Select(part => part.Text)) : Describe();

    [MemberNotNullWhen(true, nameof(Operation), nameof(Left), nameof(Right))]
    internal bool IsJoined => Operation is not null;

    internal Operation? Operation
    {
        get; private init;
    }

    protected virtual string Phrase => Word;

    protected string Word => suffixes.Aggregate(GetType().Name, (name, suffix) => name.EndsWith(suffix, StringComparison.Ordinal) ? name[..^suffix.Length] : name);

    protected virtual string Words => string.Join(" ", Values().Prepend(English.Split(Word)));

    private protected TPart? Left
    {
        get; private init;
    }

    private protected TPart? Right
    {
        get; init;
    }

    public sealed override string ToString()
    {
        return Text;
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

    private protected virtual string Describe()
    {
        return Phrase;
    }

    private IEnumerable<string> Values()
    {
        return GetType().GetConstructors()[0].GetParameters()
            .Select(parameter => GetType().GetProperty(parameter.Name!)?.GetValue(this))
            .Where(value => value is string or int)
            .Select(value => value is string ? $"'{value}'" : $"{value}");
    }
}
