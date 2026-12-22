namespace Umpire.Definition.Rules.Descriptors;

public sealed record Uses(Selector Subject, Target Target): RelationDescriptor(Subject, Target);
