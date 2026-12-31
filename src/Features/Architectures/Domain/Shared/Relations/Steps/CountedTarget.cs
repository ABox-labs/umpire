using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed partial class CountedTarget: Chain<CountedTarget>, ITypeTarget
{
    private readonly TypeRule typeRule;
    private readonly Action<Operation, Type, Count?, FilterTrait?> append;

    internal CountedTarget(TypeRule typeRule, Action<Operation, Type, Count?, FilterTrait?> append)
        : base((operation, type, trait) => append(operation, type, null, trait))
    {
        this.typeRule = typeRule;
        this.append = append;
    }

    TypeRule ITypeTarget.TypeRule => typeRule;

    public CountedTarget And(Type type, Count count, FilterTrait? trait = null)
    {
        return Join(Operation.And, type, count, trait);
    }

    public CountedTarget Or(Type type, Count count, FilterTrait? trait = null)
    {
        return Join(Operation.Or, type, count, trait);
    }

    public CountedTarget Nor(Type type, Count count, FilterTrait? trait = null)
    {
        return Join(Operation.Nor, type, count, trait);
    }

    private CountedTarget Join(Operation operation, Type type, Count count, FilterTrait? trait)
    {
        append(operation, type, count, trait);
        return this;
    }
}
