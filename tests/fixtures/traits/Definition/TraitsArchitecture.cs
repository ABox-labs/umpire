using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules;
using static ABox.Umpire.Definition.Rules.Traits.RuleTraits;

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
