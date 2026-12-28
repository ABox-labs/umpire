using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Microsoft.AspNetCore.Components;

namespace Razor.Definition;

public sealed class RazorArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Views>(Closed).And<Domain>();
        placement.For<Views>().Has<ComponentBase>(AtMostOne);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Views>().Denies<Domain>();
    }
}
