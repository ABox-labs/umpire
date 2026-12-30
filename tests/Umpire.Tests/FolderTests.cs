using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Tests;

public sealed class FolderTests
{
    [Test]
    public void AddGroup_stops_on_a_concept_with_no_folder()
    {
        Placement placement = new(new RuleBook(), new ArchitectureOptions());

        Assert.That(() => placement.AddGroup<Job>(), Throws.ArgumentException.With.Message.StartsWith("Job has no folder"));
    }

    [Test]
    public void Add_stops_below_a_type()
    {
        Placement placement = new(new RuleBook(), new ArchitectureOptions());

        Assert.That(() => placement.Add<Uri>().Add<Layer>(), Throws.ArgumentException.With.Message.StartsWith("Uri has no folder"));
    }

    [Test]
    public void Add_stops_on_an_abstract_concept()
    {
        Placement placement = new(new RuleBook(), new ArchitectureOptions());

        Assert.That(() => placement.Add<Outline>(), Throws.ArgumentException.With.Message.StartsWith("Outline is abstract"));
    }

    public abstract class Outline: Concept;

    public sealed class Layer: Concept;

    public sealed class Job: Concept, IConceptResolver
    {
        public bool Resolve(INamedTypeSymbol type)
        {
            return true;
        }
    }
}
