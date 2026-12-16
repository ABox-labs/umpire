# Projects

`ProjectMapTests` reads this table. A project or a reference that is not here fails the test. References go down only, and no product project uses `InternalsVisibleTo`.

A project exists for one reason: Base, Dependency, Load place, Install or Executable. Else the code goes in a folder of an existing project.

## Map

The names are working names. `planned` marks a project with no code yet.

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
