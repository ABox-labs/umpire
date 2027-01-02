using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures;

internal sealed record Definition(Placement Placement, RuleBook Written, RuleBook RuleBook);
