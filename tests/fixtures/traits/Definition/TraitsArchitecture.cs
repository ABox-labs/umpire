using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;
using Umpire.Definition.Rules;
using static Umpire.Definition.Rules.Traits.RuleTraits;

namespace Traits.Definition;

public sealed class TraitsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Request>();
        placement.Add<Handler>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Request>().Are(Record & Sealed);
        ruleBook.For<Handler>().Are(!Abstract);
    }
}
