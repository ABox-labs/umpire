using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Conditions;

namespace ABox.Umpire.Architectures.Relations;

public sealed class TypeRule: Rule<TypeContext>
{
    internal TypeRule(Selector subject)
    {
        Subject = subject;
    }

    public Selector Subject
    {
        get;
    }

    internal TCondition Then<TCondition>(TCondition condition) where TCondition : Condition<TypeContext>
    {
        Condition = condition;
        return condition;
    }

    private protected override bool Covers(TypeContext context)
    {
        return Condition is RelationDescriptor ? Subject.Contains(context.Place) : Subject.Matches(context.Place, context.Place);
    }
}
