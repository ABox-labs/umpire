# Architecture

This file holds the rules that each project follows.

## References

- References go down only. A project never references a project above it.
- No runtime project references Roslyn or a rules project.
- The tool takes the console host as a package at the last release, not as a project reference.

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
