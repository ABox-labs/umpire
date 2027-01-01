namespace ABox.Umpire.Architectures.Rules;

public abstract record Trait<TTrait>: RulePart<TTrait> where TTrait : Trait<TTrait>;
