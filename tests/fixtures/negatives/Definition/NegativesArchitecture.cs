using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Negatives.Free;
using Negatives.Shared;

namespace Negatives.Definition;

public sealed class NegativesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Model>();
        placement.Add<Contract>();
        placement.Add<Handler>();
        placement.Add<Reader>();
        placement.Add<Worker>();
        placement.Add<Free>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Contract>().Exposes<Model>(Forbidden);
        ruleBook.For<Handler>().Inherits<Model>(Forbidden);
        ruleBook.For<Handler>().Uses<Model>();
        ruleBook.For<Reader>().Uses<Model>(Forbidden);
        ruleBook.For<Worker>().Denies<Model>();
        ruleBook.For<Model>().Has<IJob>();
        ruleBook.For<Free>().Has<IReport>().Nor<IJob>();
    }
}
