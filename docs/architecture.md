# Architecture

This document says how projects reference each other, when to make a project, and where new code goes. Read it before you add a project or code that is not in an existing project.

This repository holds two projects: the library and its generators. The build of the library also writes the app of the `umpire` command, from `src/apphost.json`. An architecture implementation, and the code that apps run, has its own repository: VSA is in [ABox-labs/vsa](https://github.com/ABox-labs/vsa).

## References

- References go down only.
- `ABox.Umpire` never references AppHost. The generated app references both.
- `ABox.Umpire` uses `ABox.Umpire.Generators` as an analyzer, so the package does not contain it.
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
generators/
  Statements/           writes the steps and the trait members of an architecture
src/
  Features/
    Architectures/
      Domain/Shared/            what an architecture is, and how to write one
        Rules/                  what each rule shares: rule, rule book, evaluator, trait, chain
        Placements/             the rules for places, and the map from type to place
        Relations/              the rules for types and their uses
      Slices/LoadArchitecture/  finds and loads the architecture of an app
    Compilations/
      Domain/Shared/            the build options, and the request to read a solution
      Slices/ReadSolution/      reads the solution
    Validation/
      Domain/                   runs the rules and makes the report
      Slices/Validate/          the `validate` command
  Plugins/
    Dotnet/Domain/Shared/       the dotnet command
    Settings/Domain/Shared/     the settings of `.umpireconfig`
tests/
  Umpire.Tests/       the tests of the library
  fixtures/<name>/    the test apps, each with its test architecture
scripts/              file-based C# scripts
docs/                 the guides
```

The folders of `src/` follow the structure of [VSA](https://github.com/ABox-labs/vsa/blob/main/docs/app.md). Only code that another feature or plugin uses goes in `Domain/Shared/`.

The namespaces are the public API, so they do not have the folders `Features`, `Domain`, `Shared` and `Slices`: `Features/Architectures/Domain/Shared/Rules/` has the namespace `ABox.Umpire.Architectures.Rules`. No analyzer checks this, because `src/.editorconfig` turns off `IDE0130`.

## Rules

A rule connects a selector to an evaluator. Places and types use the same parts:

| Part | Places | Types |
|---|---|---|
| Statement | `Add<Handler>(One)` | `For<Handler>().Are(Sealed)`, `For<Feature>().Denies<Storage>()` |
| Rule | `PlaceRule` | `TypeRule` |
| Context | `PlaceContext`: one place | `TypeContext`: one type |
| Trait | `Required`, `AtMostOne` | `Sealed`, `Record` |
| Evaluator | `Are` | `Are`, `Denies` |
| Default | `Placed` | `Covered` |

- `RuleBook` holds all rules and runs them. Only an evaluator makes findings, with its code and message.
- A trait only answers yes or no about one place or one type. It has no code, message or parameter. `Are` asks the traits of a place and of a type.
- If a trait needs more than its context to answer, or its own message, write an evaluator.
- Each step takes traits as optional parameters, for example `Denies<Storage>(Abstract)`.
- A context holds only general data: a place context has its folders, its types and its unplaced types. An evaluator reads what it needs, for example `Denies` reads the uses of the type.
- `Rules/` never references `Placements/` or `Relations/`. `Relations/` can reference `Placements/`.

## Chains

`And`, `Or` and `Nor` repeat the last step with another concept, and join the answers. `Chain` and `LogicChain` in `Rules/` have the only code for them, so a new selector or evaluator needs none.

| Step | Answer of a selector | Answer of an evaluator |
|---|---|---|
| `And` | All select the type | The type meets all |
| `Or` | One or more select it | The type meets one or more |
| `Nor` | None selects it | The type meets none |

- `For<Job>().Or<Report>()` selects the types of the two concepts. `For<Job>().And<Report>()` selects only a type that is in both.
- `Denies<Model>().And<Store>()` denies the two. `Denies<Model>().Or<Store>()` finds only a type that uses the two.
- `InOther` and `Under` after an evaluator apply to each concept of the evaluator.
- A placement has only `And`, which adds the next place.

## Generated code

The generator reads each public selector, evaluator and trait of the library:

| New class | Generated code |
|---|---|
| A selector or an evaluator for types | Its step, for example `UnderStep` |
| A trait | A member of `Architecture`, so an architecture writes only `Sealed` |

## Domain and infrastructure

The domain decides. The infrastructure reads files, runs processes and loads assemblies.

## Where new code goes

A project is one DLL and one package. Use the first row that fits the new code:

| New code | Place | Reason |
|---|---|---|
| Code that one project uses | A folder in that project | No new project |
| A rule for places | An evaluator in `src/Features/Architectures/Domain/Shared/Placements/Evaluators/` | One class for each rule |
| A rule for types or uses | An evaluator in `src/Features/Architectures/Domain/Shared/Relations/Evaluators/` | One class for each rule |
| A yes or no question about one place or type | A trait in `Placements/Traits/` or `Relations/Traits/` | The generator adds it to `Architecture` |
| A way to select types | A selector in `src/Features/Architectures/Domain/Shared/Relations/Selectors/` | The generator writes its step |
| A tool command | A `Command<T>` with its handler, in a slice of its feature, for example `src/Features/Validation/Slices/Validate/`. Its `Key` is the name of the command | AppHost finds it |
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
