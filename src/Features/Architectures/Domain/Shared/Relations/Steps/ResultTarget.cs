using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed partial class ResultTarget: Chain<ResultTarget>, ITypeTarget
{
    private readonly TypeRule typeRule;
    private readonly Action<Operation, Type, ResultTrait?, FilterTrait?> append;

    internal ResultTarget(TypeRule typeRule, Action<Operation, Type, ResultTrait?, FilterTrait?> append)
        : base((operation, type, trait) => append(operation, type, null, trait))
    {
        this.typeRule = typeRule;
        this.append = append;
    }

    TypeRule ITypeTarget.TypeRule => typeRule;

    public ResultTarget And(Type type, ResultTrait result, FilterTrait? trait = null)
    {
        return Join(Operation.And, type, result, trait);
    }

    public ResultTarget Or(Type type, ResultTrait result, FilterTrait? trait = null)
    {
        return Join(Operation.Or, type, result, trait);
    }

    public ResultTarget Nor(Type type, ResultTrait result, FilterTrait? trait = null)
    {
        return Join(Operation.Nor, type, result, trait);
    }

    private ResultTarget Join(Operation operation, Type type, ResultTrait result, FilterTrait? trait)
    {
        append(operation, type, result, trait);
        return this;
    }
}
