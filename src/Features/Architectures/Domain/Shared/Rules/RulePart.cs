using System.Diagnostics.CodeAnalysis;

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

    internal IEnumerable<TPart> Parts(Operation operation)
    {
        if(!IsJoined || Operation != operation)
        {
            return [(TPart)this];
        }
        return Left.Parts(operation).Concat(Right.Parts(operation));
    }

    private protected TPart Alone()
    {
        return (TPart)(this with { Operation = null, Left = null, Right = null });
    }

    private protected virtual string Describe()
    {
        return Phrase;
    }
}
