using System.Text;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Kinds.Kernel;

namespace Kinds.Definition;

public sealed class KindsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement feature = placement.AddGroup<Feature>();
        feature.Add<Domain>();
        feature.AddGroup<Slice>();
        placement.For<Slice>().Has<PublicMessage>(AtMostOne);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Slice>().InOther<Feature>().Except<PublicMessage>();
        ruleBook.For<Feature>().Denies<IBehaviour>().Except<IHandler>().And<Presenter>();
        ruleBook.For<Feature>().Denies<StringBuilder>();
        ruleBook.For<PublicMessage>().Are(Record);
        ruleBook.For<IRequest>(!Abstract).Or<ICommand>(!Abstract).AreHandledOnce();
        ruleBook.For<Domain>().Are(Immutable);
        ruleBook.For<Domain>().Denies<PublicMessage>();
    }
}
