using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Messages.Contracts;

namespace Messages.Definition;

public sealed class MessagesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement domain = placement.Add<Domain>();
        domain.Add<Shared>();
        domain.Add<Job>();
        placement.For<Shared>().Has<IMessage>(!Required).And<MessageConcept>(!Required);
        Placement infra = placement.Add<Infra>();
        infra.Add<Job>();
        infra.Add<NightJob>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Are(Record);
        ruleBook.For<MessageConcept>(!Abstract).Are(Sealed & Immutable);
        ruleBook.For<RequestConcept>().Are(!Sealed);
        ruleBook.For<AuditConcept>().Under<Shared>().Are(Abstract);
        ruleBook.For<Infra>().Denies<MessageConcept>().Except<RequestConcept>();
        ruleBook.For<Job>().Are(Sealed);
        ruleBook.For<Job>().Under<Domain>().Are(Immutable);
        ruleBook.For<Layer>().Are(Abstract);
        ruleBook.For<NightJob>().Are(!Sealed);
    }
}
