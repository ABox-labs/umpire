# Architecture

This document lists the projects and the folders, and says how they reference each other, when to make a project, and where new code goes. Read it before you add a project, a folder or code. `docs/rules.md` says how the rules work.

This repository holds two projects: the library and its generators. The build of the library also writes the app of the `umpire` command, from `src/apphost.json`. An architecture implementation, and the code that apps run, has its own repository: VSA is in [ABox-labs/vsa](https://github.com/ABox-labs/vsa).

## Projects

| Folder | Reason | References | Package |
|---|---|---|---|
| `generators/` | Different load place: the compiler loads it | None | Inside `ABox.Umpire` |
| `src/` | Installed separately | `ABox.Umpire.Generators`, as an analyzer | `ABox.Umpire`, and `ABox.Umpire.Host` for the `umpire` tool |
| `tests/Umpire.Tests/` | Tests of `ABox.Umpire` | `ABox.Umpire` | None |

## References

- References go down only.
- `ABox.Umpire` never references AppHost or another ABox package. The generated app references AppHost and `ABox.Umpire`.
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
        Models/                 the base of the models and queries, and the types of the app
        Symbols/                the names, files and tests for the symbols of Roslyn
        Rules/                  what each rule shares: rule, rule book, evaluator
        Findings/               the finding, and one class in `Writers/` for each text that all findings have. `PartFindings` calls `WriteFinding` of each part
        Statements/             the text of a statement, written from its rule
        Sentences/              the sentence of a rule, written from its rule
        Connections/            the kinds of connection between two types, and their search
        Walk/                   the uses in the code of a type
        Engine/                 the base of the engine rules, and one class for each rule in `Rules/`
        Placements/             the places and their traits
        Map/                    the map from type to place
        Relations/              the rules for types and their uses
      Slices/LoadArchitecture/  loads an app and its architecture
    Compilations/
      Domain/Shared/            the build options and the build error
      Slices/ReadSolution/      reads the solution
    Validation/
      Domain/                   runs the rules and makes the report
      Slices/Validate/          the `validate` command
    Documentation/
      Slices/Describe/          the `describe` command, which writes the rules document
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

## Generated code

The generator reads the library when it builds. The package also contains the generator, so it reads the rule parts of each project that references `ABox.Umpire`:

| New class | Generated code |
|---|---|
| An evaluator | Its step after `For` |
| A selector | Its step after `For` and after a relation such as `Denies`. The step of a `PlaceSelector` accepts only a `Concept`. The step of a `TargetSelector` does too, and it follows only a relation |
| A `ConnectionKind`, for example `GenericArgument` | `IsGenericArgumentOf`, `HasGenericArgument`, `WithGenericArgument` and `ExceptGenericArgumentOf` |
| A selector or an evaluator with two or more parameters, other than `Type` and `FilterTrait` | Its own chain: `And`, `Or` and `Nor` with its parameters. A class with only a `Type`, or an evaluator with two or more public constructors, and a `PlaceSelector`, also get one |
| A trait | A member of `Architecture`, so an architecture writes only `Sealed`. In a project, a member of each `partial` architecture class |

The library has two chains, and the parts share them. `Chain` in `Relations/Steps/` is for a type and a trait. `ValueChain` is for one parameter of any other type, such as the `string` of `NameEndsWith`. A step gives its chain the action that adds the next part. After a step, only the chain of its own parameters is available.

The base class of a part is in the folder of its subject, and the parts are in a subfolder. For example, `TypeSelector` is in `Relations/`, and each selector is in `Relations/Selectors/`.

Each generated step is an extension method. The steps for the checked types extend `ITypeSubject`, and the steps for the targets of a relation extend `ITypeTarget`. The steps only write in the rule: `TypeRule` holds the selector, the evaluator and the limit of the target, and `RulePart` joins the parts.

A step has the parameters of the class. A `Type` parameter gives a second form: `Has(typeof(X))` and `Has<X>()`.

The name of an evaluator or a selector has the suffix `Evaluator` or `Selector`, and the generator removes it: `UnderSelector` gives `Under`. To change the form of the steps, change `Step` in `generators/Statements/`. The steps that belong to no rule are in `src/`: `For`, `Add` and `InSame` after a connection. The generator adds the `<T>` form of `For` and `Add`.

## References in `Architectures`

```text
Rules ← Connections, Walk ← Placements ← Map ← Relations
```

- Each folder uses only the folders on its left. `Map/` is not in `Placements/`, because only the rules for types and `Validation` use the map.
- `Engine/` is on the right of all of them, because its rules read the other rules.
- `Sentences/` and `Statements/` read the rules and write their text. `SentenceWriter` and `StatementWriter` are their entries, and no evaluator, selector or trait calls them. To change how the text is made, change only that folder.
- `Models/` and `Symbols/` have no rules, and each folder can use them.
- `Architecture`, `ArchitectureOptions` and `Direct` connect the folders.

## Domain and infrastructure

The domain decides. The infrastructure reads files, runs processes and loads assemblies.

## Where new code goes

A project is one DLL and one package. Use the first row that fits the new code:

| New code | Place | Reason |
|---|---|---|
| Code that one project uses | A folder in that project | No new project |
| A rule for places | An evaluator of `PlaceContext` in `src/Features/Architectures/Domain/Shared/Relations/Evaluators/` | One class for each rule |
| A rule that checks an option, a placement trait or other rules | An `EngineRule` in `src/Features/Architectures/Domain/Shared/Engine/Rules/` | One class for each rule |
| A rule for types or uses | An evaluator of `TypeContext` in `src/Features/Architectures/Domain/Shared/Relations/Evaluators/` | One class for each rule |
| A filter on one type | A `TypeTrait` in `Relations/Traits/` | The generator adds it to `Architecture` |
| A fact about one use in the code | A `RelationTrait` in `Walk/Traits/` | Umpire finds the class |
| A text in all findings | A `FindingWriter` in `Findings/Writers/` | Umpire finds the class |
| A text in the findings of one rule | `WriteFinding` of its evaluator, selector or trait | No other class changes |
| A check of the matches of a statement | A `ResultTrait` in `Rules/Traits/` | The generator adds it to `Architecture` |
| A limit on the types of a place | A `PlacementTrait` in `Placements/Traits/` | No other class changes |
| An internal filter on one type, which no rule names | An `ITypeFilter` in `Relations/Filters/` | `Permissions` groups the types by the answers of all filters |
| A kind of connection between two types | A `ConnectionKind` in `Connections/` | The rules and the search are shared, and the generator writes the steps |
| Data about the code that many rules share | A model and its `IQuery<TModel>`, in the folder of its subject | Umpire finds and registers the query |
| Data about places that many rules share | A property of `ConceptMap` | The models of the code do not know the architecture |
| A way to select types | A selector in `src/Features/Architectures/Domain/Shared/Relations/Selectors/` | The generator writes its step |
| A tool command | A public method of a class in a slice of its feature, for example `Validator.Validate` in `src/Features/Validation/Slices/Validate/`. `src/apphost.json` gives it its name. The `ExitCode` property of its result is the exit code of the tool | AppHost runs it |
| The API to write an architecture, and the validation of an app with it | `src/` | Installed separately |
| A host of the tool | `src/apphost.json` | The build adds its package |

## Code that two projects use

1. If one project uses the code, put it in a folder in that project.
2. If two projects use it, and it fits the job of the lower project, put it in a folder in the lower project. The upper project gets it through its reference.
3. If it is outside the job of the lower project, or a consumer needs it without `ABox.Umpire`, make a library project. First move the library to its own folder, so that each project of `src/` has one: `src/<Name>/`.

When you add a project, add its row to the table in "Projects".

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
