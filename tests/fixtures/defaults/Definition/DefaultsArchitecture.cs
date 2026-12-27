using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Defaults.Definition;

public sealed class DefaultsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Domain>().Add<Shared>();
        placement.Add<Infra>().Add<Adapter>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Layer>().Are(Sealed);
        ruleBook.For<Domain>().Are(Record & Abstract);
        ruleBook.For<Shared>().Are(!Record);
    }
}
