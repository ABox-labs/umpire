using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Walk;

public sealed record SyntaxContext(SyntaxNode SyntaxNode, SemanticModel SemanticModel);
