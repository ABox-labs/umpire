using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public abstract record Descriptor(Type Subject)
{
    internal abstract IEnumerable<Diagnostic> Check(ConceptMap conceptMap, CSharpCompilation compilation);
}
