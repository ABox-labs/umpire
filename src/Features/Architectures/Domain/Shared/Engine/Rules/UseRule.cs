using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Walk.Traits;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class UseRule: EngineRule
{
    public override IEnumerable<FindingContext> Check(EngineContext context)
    {
        Permissions permissions = new(context.Rules.Of<TypeRule>().ToArray(), context.Options);
        return context.Types.SelectMany(type => Check(type, permissions));
    }

    private IEnumerable<FindingContext> Check(TypeContext type, Permissions permissions)
    {
        return type.Relations()
            .Where(use => !permissions.Permits(use) && !permissions.IsDenied(use))
            .OnePerLine()
            .Select(line => Finding(line.Location, Message(line.Relation, permissions)));
    }

    private static string Message(TypeRelation use, Permissions permissions)
    {
        (IRuleContext subject, IRuleContext used) = (use.Subject, use.Used);
        if(permissions.Permits(use with { Traits = [] }))
        {
            return $"{subject.Title} exposes {used.Title}. The rules permit only a use that is not exposed.";
        }
        string limit = permissions.Permits(use with { Traits = [new Inherited()] }) ? "The rules permit only inheritance" : "No rule and no default permits this use";
        return $"{subject.Title} uses {used.Title}. {limit}.";
    }
}
