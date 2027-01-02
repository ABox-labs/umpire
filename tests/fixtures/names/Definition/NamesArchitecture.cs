using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Names.Definition;

public sealed class NamesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Job>().And<Store>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Job>().NameStartsWith("Clean").Or("Send");
        ruleBook.For<Job>().WithNamePrefix("Clean").Or("Send").Are(Sealed);
        ruleBook.For<Store>().WithNameSuffix("Cache").Are(Record);
        ruleBook.For<Job>().Denies<Store>().WithNameSuffix("Cache");
    }
}
