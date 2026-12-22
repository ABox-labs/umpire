using Concepts;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;
using Umpire.Definition.Rules;

namespace Definition;

public sealed class ConceptsArchitecture: Architecture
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
