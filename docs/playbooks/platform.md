# Playbook: use the platform

Trap: fighting the platform. The old `Directory.Build.props` selected 23 projects by name, and 87 commits only rebuilt generated `State/` files.

## Checklist

1. Before you write a mechanism, find the standard one: .NET, the SDK, MSBuild, NuGet, Roslyn or the test framework.
2. Use the standard mechanism with its default settings.
3. If the standard mechanism does not fit, examine the design first. The design often needs a change, not the platform.
4. If the design needs a custom mechanism, write a decision entry in `docs/decisions.md` with the reason and the standard option that failed.
5. If a fix fails twice, stop. Write down what the platform does, then change the approach.

## Examples

| Need | Standard mechanism | Not this |
|---|---|---|
| Shared build settings | One `Directory.Build.props`, no conditions on names | Conditions on project names |
| Package versions | `Directory.Packages.props` | Versions in each project |
| Build output | `UseArtifactsOutput` | Custom output paths |
| Code style | `.editorconfig` and the built-in analyzers | Custom style rules |
| Public API changes | `Microsoft.CodeAnalysis.PublicApiAnalyzers` | A hand-kept API list |
| Type facts | Roslyn symbols | A fact model of our own |

## Guards

- `BuildFileTests` fails on a `.props` or `.targets` file that is not on its allow list.
- `BuildFileTests` fails on a condition on `MSBuildProjectName`.
