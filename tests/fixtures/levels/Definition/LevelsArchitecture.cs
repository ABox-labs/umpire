using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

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
        ruleBook.For<Reader>().Uses<Model>(Required);
        ruleBook.For<Contract>().Exposes<Model>(Required);
        ruleBook.For<Contract>().Uses<Model>(One).And<Free>(Optional);
        ruleBook.For<Contract>().Inherits<Model>(Required);
        ruleBook.For<Handler>().Inherits<Model>();
        ruleBook.For<Worker>().Inherits<Model>(One, !Abstract);
        ruleBook.For<Worker>().Uses<Model>();
    }
}
