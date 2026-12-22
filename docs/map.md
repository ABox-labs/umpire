# Map

This document lists the projects of this repository. Read it to find a project, its reason and its references. Change it when you add or remove a project.

| Folder | Reason | References | Package |
|---|---|---|---|
| `src/Umpire.Definition/` | Installed separately | None | `Umpire.Definition` |
| `src/Umpire.Engine/` | Keeps a dependency out: Roslyn | `Umpire.Definition` | `Umpire.Engine` |
| `src/Umpire.Tool/` | Executable | `Umpire.Engine` | `Umpire.Tool`, the `umpire` tool |
| `tests/Umpire.Engine.Tests/` | Tests of `Umpire.Engine` | `Umpire.Engine` | None |
