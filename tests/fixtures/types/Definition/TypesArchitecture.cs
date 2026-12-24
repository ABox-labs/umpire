using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using static ABox.Umpire.Architectures.Relations.Descriptors.TypeDescriptors;

namespace Types.Definition;

public sealed class TypesArchitecture: Architecture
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
