# Architecture

The plan artifact holds the project list and the project graph. This file holds the rules that each project follows. The names are working names until the naming pass.

## Sides

- The repository has three sides: the runtime, the rules and the packs.
- References go down only. A project never references a project above it.
- No runtime project references Roslyn or the rules side.
- The tool takes the console host as a package at the last release, not as a project reference.

## When a project exists

Make a project only for one of these reasons:

| Reason | Meaning |
|---|---|
| Base of its side | The first project of a side or a pack |
| Keeps a dependency out | Its dependency must not reach another DLL |
| Different load place | It loads into another process or target |
| Installed separately | A consumer adds it on its own |
| Executable | It is a program |

## Where new code goes

Use the first step that applies:

1. If one project uses the code, put it in a folder of that project.
2. If the code is part of the runtime core, put it in `Umpire`.
3. If a consumer installs it separately, or it brings a dependency that the core must not have, make a project in the folder of its side.
4. If it belongs to one pack, put it in the folder of that pack.
5. If two sides use it, make it its own project on `netstandard2.0`, with no packages.

## Folders

```
src/runtime/       the runtime side
src/rules/         the rules side and the tool
src/packs/<pack>/  all projects of one pack
tests/             one test project for each side, and the test apps
```
