using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace AppData.Definition;

public sealed partial class AppDataArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.AddGroup<Feature>(Flat & NamedAsFolder);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().DeniesNamespace("System.Text").And("System.Net");
        ruleBook.For<Feature>().NameStartsWith("Cart").Or("Order").Are(!Public);
        ruleBook.For<Feature>().WithAttribute<ObsoleteAttribute>().Or<SerializableAttribute>(Sealed).IsInNamespace("AppData.Kernel");
        ruleBook.For<Feature>().NameStartsWith("Cart").DeniesNamespace("System.Net").Nor("System.Text");
        ruleBook.For<Feature>(Public).HasMembers(3, 4).Or(6, 7);
    }
}
