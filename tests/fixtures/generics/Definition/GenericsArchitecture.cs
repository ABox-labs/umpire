using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Generics.Kernel;

namespace Generics.Definition;

public sealed class GenericsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement feature = placement.AddGroup<Feature>();
        feature.AddGroup<Slice>();
        feature.Add<Domain>();
        feature.Add<Repository>();
        placement.For<Slice>().Has(typeof(IHandler<,>), AtMostOne).WithGenericArgument(typeof(ICommand<>));
        placement.For<Slice>().Then(new SameResponseEvaluator());
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Slice>().InOther<Feature>().Except(typeof(ICommand<>)).ExceptGenericArgumentOf(typeof(ICommand<>));
        ruleBook.For<Domain>().Denies(typeof(ICommand<>)).And(typeof(IHandler<,>));
        ruleBook.For(typeof(ICommand<>), !Abstract).IsGenericArgumentOf(typeof(IHandler<,>), One).InSame<Slice>();
        ruleBook.For(typeof(ICommand<>), !Abstract).IsGenericArgumentOf(typeof(IValidator<>), AtMostOne);
        ruleBook.For(typeof(ICommand<>), !Abstract).HasGenericArgument<IResponse>();
        ruleBook.For(typeof(IHandler<,>), !Abstract).HasGenericArgument(typeof(ICommand<>), One);
        ruleBook.For<IEvent>().IsGenericArgumentOf(typeof(IEventHandler<>)).Or<IValidator>();
        ruleBook.For<IEntity>().IsGenericArgumentOf<Repository>(One).And(typeof(Mapper<,>), AtMostOne).InSame<Feature>();
        ruleBook.For<IEntity>().IsGenericArgumentOf(typeof(Mapper<,>), One, at: 0);
        ruleBook.For<IEvent>().IsGenericArgumentOf<Domain>();
        ruleBook.For<IEntity>().IsGenericArgumentOf<MapperConcept>(One, at: 0);
    }
}
