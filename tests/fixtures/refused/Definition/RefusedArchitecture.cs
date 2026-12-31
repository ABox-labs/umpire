using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Refused.Slices;

namespace Refused.Definition;

public sealed class RefusedArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Slices>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Slices>(Own).Has<Handler>();
        ruleBook.For<Slices>().Or<Slices>(Own | Sealed).Has<Handler>();
    }
}
