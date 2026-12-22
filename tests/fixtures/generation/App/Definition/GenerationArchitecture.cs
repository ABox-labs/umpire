using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;
using Umpire.Definition.Rules;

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
