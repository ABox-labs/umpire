using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations;

public abstract record Selector: RulePart<Selector>
{
    internal IReadOnlyList<Type> Concepts
    {
        get
        {
            if(!IsJoined)
            {
                return OwnConcepts;
            }
            return IsLimited ? Left.Concepts : [.. Left.Concepts, .. Right.Concepts];
        }
    }

    internal bool IsLimited => IsJoined && Operation == Operation.Limit;

    private protected virtual IReadOnlyList<Type> OwnConcepts => [];

    internal bool Selects(TypeContext type, TypeContext subject)
    {
        if(!IsJoined)
        {
            return Check(type, subject);
        }
        return Operation.Holds(Parts(Operation).Select(selector => selector.Selects(type, subject)));
    }

    internal bool? Reaches(Place place)
    {
        if(!IsJoined)
        {
            return Includes(place);
        }
        return Operation.HoldsIfKnown(Parts(Operation).Select(selector => selector.Reaches(place)).ToArray());
    }

    internal IEnumerable<Selector> Split()
    {
        if(Operation == Operation.Or)
        {
            return Parts(Operation).SelectMany(selector => selector.Split());
        }
        if(IsLimited)
        {
            return Left!.Split().Select(selector => selector.Limit(Right!));
        }
        return [this];
    }

    internal IEnumerable<ITypeFilter> Filters()
    {
        if(!IsJoined)
        {
            return OwnFilters();
        }
        return Parts(Operation).SelectMany(selector => selector.Filters());
    }

    internal string Describe(string noun, string? determiner = null)
    {
        if(!IsJoined)
        {
            return SentenceText is null ? Name(noun, determiner) : SentenceText + OwnClause(noun);
        }
        if(IsLimited)
        {
            Selector[] limits = Parts(Operation).ToArray();
            return $"{limits[0].Describe(noun, determiner)} {string.Join(", ", limits.Skip(1).Select(limit => limit.Describe(noun)))}";
        }
        string[] parts = Parts(Operation).Select(selector => selector.Describe(noun)).ToArray();
        if(Operation == Operation.Nor)
        {
            return $"{(IsNoun ? $"a {noun} that is " : string.Empty)}neither {string.Join(" nor ", parts)}";
        }
        return Operation == Operation.And && IsNoun ? string.Join(" that is also ", parts) : English.List(parts, Operation.Name);
    }

    internal string Clause(string noun)
    {
        return IsLimited ? Left!.Clause(noun) : IsJoined ? string.Empty : OwnClause(noun);
    }

    private protected virtual string OwnClause(string noun)
    {
        return string.Empty;
    }

    internal Selector Limit(Selector? selector)
    {
        return selector is null ? this : Join(Operation.Limit, selector);
    }

    internal Selector After(Selector? selector)
    {
        return selector is null ? this : selector.Limit(this);
    }

    internal Selector Add(Operation operation, Selector selector)
    {
        return IsLimited ? this with { Right = Right!.Add(operation, selector) } : Join(operation, selector);
    }

    private protected override string Words => English.Modifier(Word);

    private protected virtual bool IsNoun => false;

    private protected virtual string Name(string noun, string? determiner)
    {
        return Words + Values;
    }

    protected virtual void WriteFinding(Finding finding)
    {
    }

    private protected override void Write(Finding finding, IRuleContext context)
    {
        WriteFinding(finding);
    }

    protected abstract bool Check(TypeContext type, TypeContext subject);

    private protected virtual bool? Includes(Place place)
    {
        return null;
    }

    private protected virtual IEnumerable<ITypeFilter> OwnFilters()
    {
        return [];
    }
}
