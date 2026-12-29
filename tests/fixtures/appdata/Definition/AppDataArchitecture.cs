using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace AppData.Definition;

public sealed class AppDataArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.AddGroup<Feature>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().DeniesNamespace("System.Text");
    }
}
