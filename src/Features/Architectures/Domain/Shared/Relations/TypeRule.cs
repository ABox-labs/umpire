using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class TypeRule: Rule<TypeContext>
{
    internal TypeRule(Selector selector)
    {
        Selector = selector;
    }

    public Selector Selector
    {
        get; internal set;
    }

    private protected override bool Covers(TypeContext context)
    {
        return Selector.Selects(context, context);
    }
}
