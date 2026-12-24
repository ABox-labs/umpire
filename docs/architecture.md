# Architecture

This document says how projects reference each other, when to make a project, and where new code goes. Read it before you add a project or code that is not in an existing project.

This repository holds one project: the library. Its build also writes the app of the `umpire` command, from `src/apphost.json`. An architecture implementation, and the code that apps run, has its own repository: VSA is in [ABox-labs/vsa](https://github.com/ABox-labs/vsa).

## References

- References go down only.
- `ABox.Umpire` never references AppHost. The generated app references both.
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
  Architectures/      what an architecture is, and how to write one
    Rules/            what each rule shares: rule, rule book, descriptor, conditions
    Placements/       the rules for places, and the map from type to place
    Relations/        the rules for types and their uses
    LoadArchitecture/ finds and loads the architecture of an app
  Compilations/       reads the solution
  Validation/         runs the rules and makes the report
  Plugins/            settings and the dotnet command
tests/
  Umpire.Tests/       the tests of the library
  fixtures/<name>/    the test apps, each with its test architecture
scripts/              file-based C# scripts
docs/                 the guides
```

## Rules

A rule is a subject and a condition. Placements and relations use the same steps:

| Step | Placements | Relations |
|---|---|---|
| Statement | `Add<Handler>(One)` | `For<Handler>().Are(Sealed)`, `For<Feature>().Denies<Storage>()` |
| Rule | `PlaceRule` | `TypeRule` |
| Context | `PlaceContext`: one place | `TypeContext`: one type |
| Descriptor | `One` | `Sealed`, `Denies` |
| Default | `Placed` | `Covered` |

- `RuleBook` holds all rules and runs them. `Requirement` turns a condition into findings.
- A context holds only general data. A descriptor reads what it needs, for example `Denies` reads the uses of the type.
- `Rules/` never references `Placements/` or `Relations/`. `Relations/` can reference `Placements/`.

## Domain and infrastructure

The domain decides. The infrastructure reads files, runs processes and loads assemblies.

## Where new code goes

A project is one DLL and one package. Use the first row that fits the new code:

| New code | Place | Reason |
|---|---|---|
| Code that one project uses | A folder in that project | No new project |
| A rule for places | A descriptor in `src/Architectures/Placements/Descriptors/` | One class for each rule |
| A rule for types or uses | A descriptor in `src/Architectures/Relations/Descriptors/` | One class for each rule |
| A word of a rule statement | A step in `src/Architectures/Relations/Steps/` | It adds the descriptor to the rule |
| A tool command | A `Command<T>` with its handler, in a folder of its domain, for example `src/Validation/Validate/`. Its `Key` is the name of the command | AppHost finds it |
| The API to write an architecture, and the validation of an app with it | `src/` | Installed separately |
| A host of the tool | `src/apphost.json` | The build adds its package |

## Code that two projects use

1. If one project uses the code, put it in a folder in that project.
2. If two projects use it, and it fits the job of the lower project, put it in a folder in the lower project. The upper project gets it through its reference.
3. If it is outside the job of the lower project, or a consumer needs it without `ABox.Umpire`, make a library project. First move the library to its own folder, so that each project of `src/` has one: `src/<Name>/`.

When you add a project, add its row to `docs/map.md`: folder, reason, references and package. The first project makes the file.

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
