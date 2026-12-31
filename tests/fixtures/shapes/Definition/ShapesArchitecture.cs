using ABox.Composition.Installers;
using ABox.Composition.Services;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Shapes.Definition;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions) { conceptOptions.Folder = "Features"; }
}

public sealed partial class ShapesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement) { placement.AddGroup<Feature>(); }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Installer>().Are(Sealed);
        ruleBook.For<Installer>().DeclaresOnly(["Install"]);
        ruleBook.For<Installer>().CallsOnly([typeof(InstallContext), typeof(IServiceCollection)]);
        ruleBook.For<Installer>().Prefers(typeof(Registrations), "Scoped", "Single");
        ruleBook.For<Installer>().Prefers(typeof(IServiceCollection), "AddScoped", "AddSingleton");
    }
}
