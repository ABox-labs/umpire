using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Tests;

public sealed class FolderTests
{
    [Test]
    public void Under_stops_on_a_concept_with_no_folder()
    {
        RuleBook ruleBook = new();

        Assert.That(() => ruleBook.For<Layer>().Under<Job>(), Throws.ArgumentException.With.Message.StartsWith("Job has no folder"));
    }

    public sealed class Layer: Concept;

    public sealed class Job: Concept, IConceptResolver
    {
        public bool Resolve(INamedTypeSymbol type)
        {
            return true;
        }
    }
}
