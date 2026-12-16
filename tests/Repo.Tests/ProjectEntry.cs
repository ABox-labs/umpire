using System.Collections.Generic;

namespace Repo.Tests;

internal sealed record ProjectEntry
{
    public required string Name { get; init; }

    public required string Folder { get; init; }

    public required string Reason { get; init; }

    public required IReadOnlyList<string> References { get; init; }
}
