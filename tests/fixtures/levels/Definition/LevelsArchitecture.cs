using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules;

namespace Levels.Definition;

public sealed class LevelsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Model>();
        placement.Add<Reader>();
        placement.Add<Contract>();
        placement.Add<Handler>();
        placement.Add<Worker>();
        placement.Add<Free>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Reader>().Uses<Model>();
        ruleBook.For<Contract>().Exposes<Model>();
        ruleBook.For<Handler>().Inherits<Model>();
        ruleBook.For<Worker>().Inherits<Model>();
        ruleBook.For<Worker>().Uses<Model>();
    }
}
