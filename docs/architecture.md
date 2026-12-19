# Architecture

This document says how projects reference each other, when to make a project, and where new code goes. Read it before you add a project or code that is not in an existing project.

## References

- References go down only. A project never references a project above it.
- No runtime project references Roslyn or a rules project.
- Each project references other projects of this repository as project references. The tool is the one exception: see the next section.

## The tool and the console host

- The `umpire` tool runs on the console host, `Umpire.Hosting.Console`.
- The tool references the console host as a package at the last released version, not as a project reference. The package also brings `Umpire`.
- Reason: the tool checks the projects of this repository, and the host is one of them. A project reference makes the tool build and run the same code that it checks.
- The tool loads the DLLs of the checked app in their own load context, so two versions of `Umpire` do not clash.
- This exception applies only to the tool and only to the host packages.
- After each release, update the version of the host package in the tool.

## When a project exists

Make a project only for one of these reasons:

| Reason | Meaning |
|---|---|
| First of its folder | The first project of a top folder of `src/`, or of a pack |
| Keeps a dependency out | Its dependency must not reach another DLL |
| Different load place | It loads into another process or target |
| Installed separately | A consumer adds it on its own |
| Executable | It is a program |

## Folders

```
src/
  runtime/            the runtime projects: the core and the hosts
  rules/              the rule projects: the rule model, the engine, generators
  tool/               the umpire tool
  packs/<pack>/       all projects of one pack
tests/
  <Folder>.Tests/     one test project for each top folder of src/
  fixtures/<pack>/    the test apps of one pack
scripts/              file-based C# scripts
docs/                 the guides
```

## Where new code goes

A project is one DLL and one package. Use the first row that fits the new code:

| New code | Place | Reason |
|---|---|---|
| Code that one project uses | A folder in that project | No new project |
| A tool command or template | A folder in `Umpire.Tool` | No new project |
| Runtime core code | `src/runtime/Umpire/` | First of its folder |
| A host | `src/runtime/Umpire.Hosting.<Host>/` | Installed separately |
| Rule model and engine | `src/rules/Umpire.Rules/` | Keeps a dependency out |
| A source generator | `src/rules/<Name>/` | Different load place |
| The tool | `src/tool/Umpire.Tool/` | Executable |
| Runtime bases of a pack | `src/packs/<pack>/Umpire.<Pack>/` | First of its folder |
| Rules of a pack | `src/packs/<pack>/Umpire.<Pack>.Rules/` | Keeps a dependency out |
| Pack code for one host | `src/packs/<pack>/Umpire.<Pack>.<Host>/` | Installed separately |
| Test bases of a pack | `src/packs/<pack>/Umpire.<Pack>.Testing/` | Installed separately |

- If projects in two top folders of `src/` use the same code, ask the owner. The first case sets the rule.
- When you add a project, add its row to `docs/map.md`: folder, reason, references and package. The first project makes the file.

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
