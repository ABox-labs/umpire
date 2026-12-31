using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public abstract partial class Chain<TStep> where TStep : Chain<TStep>
{
    private readonly Action<Operation, Type, Trait?> append;

    private protected Chain(Action<Operation, Type, Trait?> append)
    {
        this.append = append;
    }

    public TStep And(Type type, Trait? trait = null)
    {
        return Join(Operation.And, type, trait);
    }

    public TStep Or(Type type, Trait? trait = null)
    {
        return Join(Operation.Or, type, trait);
    }

    public TStep Nor(Type type, Trait? trait = null)
    {
        return Join(Operation.Nor, type, trait);
    }

    private TStep Join(Operation operation, Type type, Trait? trait)
    {
        append(operation, type, trait);
        return (TStep)this;
    }
}
