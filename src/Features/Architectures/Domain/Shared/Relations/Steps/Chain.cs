using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public abstract partial class Chain<TStep> where TStep : Chain<TStep>
{
    private readonly Action<Operation, Type, FilterTrait?> append;

    private protected Chain(Action<Operation, Type, FilterTrait?> append)
    {
        this.append = append;
    }

    public TStep And(Type type, FilterTrait? trait = null)
    {
        return Join(Operation.And, type, trait);
    }

    public TStep Or(Type type, FilterTrait? trait = null)
    {
        return Join(Operation.Or, type, trait);
    }

    public TStep Nor(Type type, FilterTrait? trait = null)
    {
        return Join(Operation.Nor, type, trait);
    }

    private TStep Join(Operation operation, Type type, FilterTrait? trait)
    {
        append(operation, type, trait);
        return (TStep)this;
    }
}
