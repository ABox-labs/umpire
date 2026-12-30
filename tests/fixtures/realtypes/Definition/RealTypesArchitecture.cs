using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using RealTypes.Domain;
using RealTypes.Hosting;

namespace RealTypes.Definition;

public sealed class RealTypesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Domain>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Denies<Clock>();
        ruleBook.For<ClockConcept>().Are(Sealed);
        ruleBook.For<Worker>().Denies<Domain>();
        ruleBook.For<Importer>().Uses<Price>();
        ruleBook.For<Importer>().Are(Sealed);
    }
}
