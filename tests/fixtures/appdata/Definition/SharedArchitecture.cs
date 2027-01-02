using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace AppData.Definition;

public abstract class SharedArchitecture: Architecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().DeniesNamespace("System.Text").And("System.Net");
    }
}
