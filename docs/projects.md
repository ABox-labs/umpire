# Projects

This file is the project map. `ProjectMapTests` reads the table below. If a project or a project reference is not in the table, the test fails.

## Rules

- References go down only. The runtime never reaches Roslyn.
- Inside the repository, a reference is a `ProjectReference`. No source mode.
- No `InternalsVisibleTo` between product projects. Tests use the public API.
- A new project goes in the table first, in the PR of its spec (`docs/playbooks/plan.md`).

## Reasons

A project exists only for one of these five reasons. Else the code is a folder of a project that exists.

| Reason | Meaning |
|---|---|
| Base | The first project of a side or a pack |
| Dependency | Its dependency must not reach another DLL |
| Load place | It loads into another process or target |
| Install | A consumer adds it on its own |
| Executable | It is a program |

## Place of new code

Use the first step that applies:

1. If one project uses the code, put it in a folder of that project.
2. If the code is part of the runtime core, put it in `Umpire`.
3. If it belongs to one pack, put it in a project of that pack.
4. If a consumer installs it separately, or it brings a dependency that the core must not have, make a project. Add it to the table.
5. If two sides use it, make one project on `netstandard2.0` with no packages.

## Map

The status `planned` marks a project that has no code yet. The names are working names until the naming pass. `Umpire.Tool` takes `Umpire.Hosting.Console` as a package at the last release, not as a project reference (D8 in `docs/decisions.md`).

| Project | Folder | Reason | References | Status |
|---|---|---|---|---|
| `Umpire` | `src/runtime/` | Base | None | planned |
| `Umpire.Hosting.Console` | `src/runtime/` | Install | `Umpire` | planned |
| `Umpire.Hosting.Web` | `src/runtime/` | Install | `Umpire` | planned |
| `Umpire.Rules` | `src/rules/` | Dependency | None | planned |
| `Umpire.Rules.Paths` | `src/rules/` | Load place | None | planned |
| `Umpire.Tool` | `src/rules/` | Executable | `Umpire.Rules` | planned |
| `Umpire.Vsa` | `src/packs/vsa/` | Base | `Umpire` | planned |
| `Umpire.Vsa.Rules` | `src/packs/vsa/` | Dependency | `Umpire.Vsa`, `Umpire.Rules` | planned |
| `Umpire.Vsa.Blazor` | `src/packs/vsa/` | Install | `Umpire.Vsa`, `Umpire.Hosting.Web` | planned |
| `Umpire.Vsa.Testing` | `src/packs/vsa/` | Install | `Umpire.Vsa` | planned |
| `Repo.Tests` | `tests/` | Executable | None | active |
