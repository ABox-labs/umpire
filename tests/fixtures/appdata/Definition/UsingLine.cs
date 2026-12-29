using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record UsingLine(string Name, Location Location);
