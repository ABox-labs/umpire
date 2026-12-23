using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules;

namespace App.Definition;

public sealed class GenerationArchitecture: Architecture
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
