using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Findings;

internal sealed record FindingSource(object Part, IRuleContext Context);
