using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class TypeRule: Rule<TypeContext>
{
    private readonly Selection subject;

    internal TypeRule(Selection subject)
    {
        this.subject = subject;
    }

    private protected override bool Covers(TypeContext context)
    {
        Place[] places = Evaluator!.CoversNested ? context.Place.Path().ToArray() : [context.Place];
        return subject.Selects(context, places, context);
    }
}
