using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Messages.Definition;

public sealed class MessagesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Domain>().Add<Shared>();
        placement.Add<Infra>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Are(Record);
        ruleBook.For<MessageConcept>(!Abstract).Are(Sealed & Immutable);
        ruleBook.For<RequestConcept>().Are(!Sealed);
        ruleBook.For<AuditConcept>().Under<Shared>().Are(Abstract);
        ruleBook.For<Infra>().Denies<MessageConcept>().Except<RequestConcept>();
        ruleBook.For<Job>().Under<Infra>().Are(Sealed);
        ruleBook.For<NightJob>().Under<Infra>().Are(!Sealed);
    }
}
