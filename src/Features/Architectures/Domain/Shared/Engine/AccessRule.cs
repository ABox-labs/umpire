using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class AccessRule: EngineRule
{
    public sealed override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        Permissions permissions = new(context.Rules.Of<TypeRule>().ToArray(), context.Options);
        return context.Types.SelectMany(type => Findings(type, permissions));
    }

    private protected abstract IEnumerable<Diagnostic> Findings(TypeContext type, Permissions permissions);

    private protected static Diagnostic Finding(DiagnosticDescriptor diagnosticDescriptor, RelationLine line, params string[] details)
    {
        TypeRelation use = line.Relation;
        return Diagnostic.Create(diagnosticDescriptor, line.Location, [use.Subject.ConceptName, use.Subject.Name, use.Used.ConceptName, use.Used.Name, .. details]);
    }
}
