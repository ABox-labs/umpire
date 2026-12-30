using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record Selector(Type Type, Trait<TypeContext>? Trait): RulePart<Selector>
{
    internal IReadOnlyList<Type> Concepts
    {
        get
        {
            if(!IsJoined)
            {
                return [Type];
            }
            return Operation == Operation.Limit ? Left.Concepts : [.. Left.Concepts, .. Right.Concepts];
        }
    }

    internal bool Selects(TypeContext type, TypeContext subject)
    {
        if(!IsJoined)
        {
            return Check(type, subject);
        }
        return Operation.Holds(Parts(Operation).Select(selector => selector.Selects(type, subject)));
    }

    internal bool Names(TypeContext type)
    {
        if(!IsJoined)
        {
            return Check(type, type);
        }
        return Operation == Operation.Limit ? Left.Names(type) : Parts(Operation).Any(selector => selector.Names(type));
    }

    internal IEnumerable<Selector> Split()
    {
        if(Operation == Operation.Or)
        {
            return Parts(Operation).SelectMany(selector => selector.Split());
        }
        if(IsJoined && Operation == Operation.Limit)
        {
            return Left.Split().Select(selector => selector.Limit(Right));
        }
        return [this];
    }

    internal IEnumerable<Trait<TypeContext>> Traits()
    {
        if(!IsJoined)
        {
            return OwnTraits();
        }
        return Parts(Operation).SelectMany(selector => selector.Traits());
    }

    internal Selector Limit(Selector? selector)
    {
        return selector is null ? this : Join(Operation.Limit, selector);
    }

    internal Selector Repeat(Operation operation, Type type, Trait<TypeContext>? trait)
    {
        if(IsJoined && Operation == Operation.Limit)
        {
            return this with { Right = Right.Repeat(operation, type, trait) };
        }
        return Join(operation, Alone() with { Type = type, Trait = trait });
    }

    private protected abstract bool Check(TypeContext type, TypeContext subject);

    private protected virtual IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return Trait is null ? [] : [Trait];
    }
}
