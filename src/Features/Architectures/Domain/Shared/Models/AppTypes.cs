namespace ABox.Umpire.Architectures.Models;

public sealed record AppTypes(IReadOnlyList<AppType> All): IRuleModel;
