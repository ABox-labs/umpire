using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Denies.Definition;

public sealed class DeniesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Feature>();
        placement.Add<Storage>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Storage>();
    }
}
