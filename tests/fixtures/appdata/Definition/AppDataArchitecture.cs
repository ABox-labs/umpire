using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace AppData.Definition;

public sealed partial class AppDataArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.AddGroup<Feature>(Closed | Records);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().DeniesNamespace("System.Text").And("System.Net");
        ruleBook.For<Feature>().NameStartsWith("Cart").Or("Order").Are(!Public);
        ruleBook.For<Feature>().WithAttribute<ObsoleteAttribute>().Or<SerializableAttribute>(Sealed).Are(InNamespace("AppData.Kernel"));
        ruleBook.For<Feature>(Public).HasMembers(3, 4).Or(6, 7);
    }
}
