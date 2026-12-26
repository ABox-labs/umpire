using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class TypeRule: Rule<TypeContext>
{
    internal TypeRule(Selector subject)
    {
        Subject = subject;
    }

    public Selector Subject
    {
        get; internal set;
    }

    internal TEvaluator Then<TEvaluator>(TEvaluator evaluator) where TEvaluator : Evaluator<TypeContext>
    {
        Evaluator = evaluator;
        return evaluator;
    }

    private protected override bool Covers(TypeContext context)
    {
        return Evaluator is RelationEvaluator ? Subject.SelectsAround(context.Place) : Subject.Selects(context.Place);
    }
}
