using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Razor.Definition;

public sealed class RazorArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Views>(Exclusive).And<Domain>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Views>().Denies<Domain>();
    }
}
