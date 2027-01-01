using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal record MemberSelector(Type Type, FilterTrait? Trait): TypeSelector(Type, Trait)
{
    protected override string Phrase => Type.Title();

    private Member Member => new(Type);

    private protected override bool IsNoun => true;

    private protected override string Name(string noun, string? determiner)
    {
        return Type.Noun(noun, determiner) + Trait?.Clause(noun);
    }

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return Member.Matches(type);
    }

    private protected override IEnumerable<ITypeFilter> OwnFilters()
    {
        return base.OwnFilters().Prepend(Member);
    }
}
