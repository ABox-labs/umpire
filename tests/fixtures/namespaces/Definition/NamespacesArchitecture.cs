using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;
using Umpire.Definition.Placements.Strategies;
using Umpire.Definition.Rules;
using static Umpire.Definition.Placements.Traits.PlacementTraits;

namespace Namespaces.Definition;

public sealed class NamespacesArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.PlacementStrategy = new NamespaceStrategy();
    }

    protected override void DefinePlacement(Placement placement)
    {
        placement.AddGroup<Feature>().Add<Handler>(Required);
        placement.Add<Storage>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Handler>().Under<Feature>().Denies<Storage>();
    }
}
