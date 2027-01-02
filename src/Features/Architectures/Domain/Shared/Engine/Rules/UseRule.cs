using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Sentences;
using ABox.Umpire.Architectures.Walk.Traits;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class UseRule(SentenceWriter sentenceWriter): EngineRule
{
    public override IEnumerable<Finding> Check(EngineContext context)
    {
        Permissions permissions = new(context.Rules.Of<TypeRule>().ToArray(), context.Options);
        return context.Types.SelectMany(type => Check(type, permissions));
    }

    private IEnumerable<Finding> Check(TypeContext type, Permissions permissions)
    {
        return type.Relations()
            .Where(use => !permissions.Permits(use) && !permissions.IsDenied(use))
            .OnePerLine()
            .Select(line => Finding(type, line.Location, Message(line.Relation, permissions)));
    }

    private string Message(TypeRelation use, Permissions permissions)
    {
        (string subject, string used) = (sentenceWriter.Write(use.Subject), sentenceWriter.Write(use.Used));
        if(permissions.Permits(use with { Traits = [] }))
        {
            return $"{subject} exposes {used}. The rules permit only a use that is not exposed.";
        }
        string limit = permissions.Permits(use with { Traits = [new Inherited()] }) ? "The rules permit only inheritance" : "No rule and no default permits this use";
        return $"{subject} uses {used}. {limit}.";
    }
}
