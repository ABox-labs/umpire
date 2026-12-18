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

## Where new code goes

Use the first step that applies:

1. If one project uses the code, put it in a folder of that project.
2. If the code is part of the runtime core, put it in `Umpire`.
3. If a consumer installs it separately, or it brings a dependency that the core must not have, make a project in its top folder of `src/`.
4. If it belongs to one pack, put it in the folder of that pack.
5. If projects in two top folders of `src/` use it, make it its own project on `netstandard2.0`, with no packages.

## Folders

```
src/runtime/       the runtime projects
src/rules/         the rule projects and the tool
src/packs/<pack>/  all projects of one pack
tests/             the test projects and the test apps
```
