# Architecture

This document says how projects reference each other, when to make a project, and where new code goes. Read it before you add a project or code that is not in an existing project.

This repository holds three projects: the definition API, the check engine and the tool. Architecture implementations, for example VSA, and the code that apps run, are in the architectures repository (name and link come when it exists).

## References

- References go down only: `Umpire.Tool` → `Umpire.Engine` → `Umpire.Definition`.
- A project never references a project above it.
- Each project references other projects of this repository as project references.

## When a project exists

Make a project only for one of these reasons:

| Reason | Meaning |
|---|---|
| Keeps a dependency out | Its dependency must not reach another DLL |
| Different load place | It loads into another process or target |
| Installed separately | A consumer adds it on its own |
| Executable | It is a program |
| Shared library | Two projects use it, and it is outside the job of the lower one |

## Folders

```
src/
  <Project>/          one folder for each project
tests/
  <Project>.Tests/    one test project for each project of src/
  fixtures/<name>/    the test apps, each with its test architecture
scripts/              file-based C# scripts
docs/                 the guides
```

## Modules of `Umpire.Engine`

`Umpire.Engine` uses VSA modules. A feature module holds one feature. A plugin module holds the plumbing that the features use.

```
App/
  Features/<Feature>/   one module for each feature
    Domain/             the logic of the feature
    Domain/Shared/      the data that other modules read, for example a result
    Infrastructure/     the access to processes, files and assemblies
    Slices/<Slice>/     one command record and its handler
  Plugins/<Plugin>/     plumbing, with the same folders as a feature
```

## Where new code goes

A project is one DLL and one package. Use the first row that fits the new code:

| New code | Place | Reason |
|---|---|---|
| Code that one project uses | A folder in that project | No new project |
| A tool command or template | A folder in `Umpire.Tool` | No new project |
| The API to write an architecture: concepts and rules | `src/Umpire.Definition/` | Installed separately |
| The check: read the DLLs, map code to concepts, run the rules, make the findings | `src/Umpire.Engine/` | Keeps a dependency out |
| The `umpire` command | `src/Umpire.Tool/` | Executable |

## Code that two projects use

1. If one project uses the code, put it in a folder in that project.
2. If two projects use it, and it fits the job of the lower project, put it in a folder in the lower project. The upper project gets it through its reference.
3. If it is outside the job of the lower project, or a consumer needs it without `Umpire.Definition`, make a library project: `src/<Name>/`.

When you add a project, add its row to `docs/map.md`: folder, reason, references and package. The first project makes the file.

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
