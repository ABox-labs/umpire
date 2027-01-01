using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record AreEvaluator(TypeTrait Trait): Evaluator<TypeContext>
{
    internal override object Topic => Trait.Topic;

    internal override IEnumerable<Evaluator<TypeContext>> Split()
    {
        if(IsJoined)
        {
            return [this];
        }
        return Trait.Parts(Operation.And).Select(trait => this with { Trait = (TypeTrait)trait });
    }

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return Trait.Matches(context) ? [context] : [];
    }
}
