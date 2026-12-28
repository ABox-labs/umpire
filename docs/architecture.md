# Architecture

This document says how projects reference each other, when to make a project, and where new code goes. Read it before you add a project or code that is not in an existing project.

This repository holds two projects: the library and its generators. The build of the library also writes the app of the `umpire` command, from `src/apphost.json`. An architecture implementation, and the code that apps run, has its own repository: VSA is in [ABox-labs/vsa](https://github.com/ABox-labs/vsa).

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
        Rules/                  what each rule shares: rule, rule book, evaluator, trait, chain
        Placements/             the rules for places, and the map from type to place
        Relations/              the rules for types and their uses
      Slices/LoadArchitecture/  finds and loads the architecture of an app
    Compilations/
      Domain/Shared/            the build options and the build error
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
| Statement | `Add<Handler>(One)`, `For<Feature>().Has<Installer>(One)` | `For<Handler>().Are(Sealed)`, `For<Feature>().Denies<Storage>()` |
| Rule | `PlaceRule`, `FolderRule` | `TypeRule` |
| Context | `PlaceContext`: one place | `TypeContext`: one type |
| Trait | `Required`, `AtMostOne` | `Sealed`, `Record` |
| Evaluator | `Are`, `Has` | `Are`, `Denies` |
| Default | `Placed` | `Covered` |

- `RuleBook` holds all rules and runs them. Only an evaluator makes findings, with its code and message.
- A trait only answers yes or no about one place or one type. It has no code, message or parameter. `Are` asks the traits of a place and of a type.
- If a trait needs more than its context to answer, or its own message, write an evaluator.
- Each step takes one trait as an optional parameter, for example `Denies<Storage>(Abstract)`. Operators combine traits into one: `Are(Record & Sealed)`.
- A selector, an evaluator and a trait are each a `RulePart`. Its own logic is in `Check`. A part can hold two others, joined with an `Operation`, so a rule has one selector and one evaluator.
- A context holds only general data: a place context has its folders, its types and its unplaced types. An evaluator reads what it needs, for example `Denies` reads the uses of the type.
- If the folder of a place is inside the folder of a sibling place, only the inner place has its types. For example, `Add<SharedSlice>()` with the folder `Slices/Shared` is not a slice of `AddGroup<Slice>()`. The order of the statements has no effect.
- A group has one place context for its own folder, and one for each folder in it. `Required`, `One`, `AtMostOne` and `Optional` count the folders of the group. Umpire asks all other traits for each context, so a `Closed` finding shows the folder with the problem.
- `Rules/` never references `Placements/` or `Relations/`. `Relations/` can reference `Placements/`.

## Concepts and real types

`For`, `Denies`, `Has`, `Except` and the chains accept a concept or a real type. `Under`, `InOther`, `Add` and `placement.For` accept only a concept.

| Written type | It selects |
|---|---|
| A concept | The types in its folder, and in the folders of its child concepts |
| A concept with `IConceptResolver` | The types in its parent place for which `Resolve` is true. They keep their place, so a type can be in two concepts |
| A concept for a real type, for example `MessageConcept: Concept<IMessage>` | The same types as `IMessage`, in all places of the app |
| A real type, for example `IRequest` | The type, and each type that derives from it or implements it |

- `Denies` and `Uses` also find the types of a package, for example `Denies<PipelineBuilder>()`. A finding calls them `Package` types.
- A real type can come from a shared framework, for example `Has<ComponentBase>()` of ASP.NET Core. Umpire loads it from the installed runtime, which must have the same .NET version as the runtime of the tool.
- Umpire compares real types by full name. It ignores the type arguments of a generic type.
- `Resolve` gets a Roslyn symbol. `type.Is<IRequest>()` compares it with a real type.
- `Denies<Slice>().Except<PublicMessage>()` permits a part of the target. `For<Layer>().Except<Infra>()` keeps a part of the subject out of the rule. `And` after `Except` adds an exception.
- The trait `Own` limits the concept or type that has it to itself: `For<Domain>(Own)`, `Denies<Domain>(Own)`, `placement.For<Domain>(Own)`, `Has<Installer>(Own)`. It has no use in `Are`.

## Inheritance and nesting

A rule also applies to concepts below its concept, in two ways:

| Way | Code | Names |
|---|---|---|
| Inheritance | `class Domain: Layer` | `Layer` is the parent, `Domain` is the child |
| Nesting | `Add<Domain>().Add<Shared>()` | `Domain` is the outer concept, `Shared` is the nested concept |

This is the same for rules on types and on places. No rule has its own behavior. By default all rules apply, and a type or a place must meet each of them. If two rules contradict each other, each type has a finding. The options of a concept change this:

```csharp
conceptOptions.ParentRules = Propagation.Override;
conceptOptions.OuterRules = Propagation.Ignore;
conceptOptions.ApplyRulesToNested = false;
```

| `Propagation` | The rules that arrive |
|---|---|
| `Apply` | All apply |
| `Override` | A rule of this concept replaces the one with the same topic. The others apply |
| `Ignore` | None applies |

- `ApplyRulesToNested = false` is a stopping point: no rule of this concept, or from above it, goes to its nested concepts.
- `ArchitectureOptions` has the defaults: `DefaultParentRules`, `DefaultOuterRules` and `DefaultApplyRulesToNested`. A child concept inherits `Configure` of its parent, as in C#.
- Two rules have the same topic if they have the same trait (`Sealed` and `!Sealed`), the same target (`Denies<Storage>` and `Uses<Storage>`), or the same other evaluator. `Override` can replace one part of `Are(Sealed & Record)`, and `For<A>().Or<B>()` for `A` only. It never replaces an evaluator with `Or` or `Nor`.
- A type has the rules of its parent concept on two ways if its outer concept has the same parent. To refuse them, set the two options.
- The options change only the subject of a rule. A target always includes the child and nested concepts.
- `For<Shared>().Denies<Domain>()` permits the uses between the types of `Shared`.
- `Under` and `InOther` use the nearest place of the concept. `InOther<Layer>()` accepts a parent concept.
- `placement.For<Domain>().Has<Installer>()` also applies to the folder of `Shared`. To keep it in the folder of `Domain`, write `placement.For<Domain>(Own)`. To make it optional in `Shared`, set `Override` and write `placement.For<Shared>().Has<Installer>(Optional)`.
- `ConceptRule` in `Rules/` splits a rule into its topics and finds the rule that replaces it. `TypeRule` and `FolderRule` derive from it.
- The options have no effect on real types. A `Has` rule of an outer concept does not go to a concept with `IConceptResolver`, because it has no folder.

### Concepts for real types

```csharp
public sealed class MessageConcept: Concept<IMessage>;

ruleBook.For<MessageConcept>().Are(Sealed);
```

- `Concept<T>` gives a real type a concept, with a name and options. Umpire finds the class in the project of the architecture, so it needs no `Add`. `Add<Shared>().Add<MessageConcept>()` limits it to the types in `Shared`.
- The rules of `MessageConcept` and the rules of the folder always apply together. To remove one, write `Except`, for example `For<Shared>().Except<MessageConcept>()`.
- `RequestConcept: Concept<IRequest>` is a child of `MessageConcept` if `IRequest: IMessage`. `ParentRules` of `RequestConcept` controls the rules of `MessageConcept` for the requests.
- For other concepts with `IConceptResolver`, the parent is the C# base class, and `ParentRules` works in the same way.
- `OuterRules` and `ApplyRulesToNested` have no effect on these concepts, because they have no folder.

`Reach` in `Placements/` gives the concepts whose rules reach a place, the nearest first. `TypeReach` adds the concepts that select the type itself. An evaluator has no logic for this.

## Contents of a place

- `placement.For<Feature>().Has<Installer>(AtMostOne)` counts the types directly in each folder of the place. With no count trait, `Has` is `Required`. `Has<Installer>(Own)` does not count a type that derives from `Installer`.
- `Has` only requires its types. All other types in the folder are permitted.
- `Add<Feature>(Closed)` permits only what the architecture defines: the nested concepts, and the types that a `Has` rule names. Each other type directly in the folder is an unplaced type. `Has<Installer>(Optional)` names a type and does not count it.
- `Add<Modules>(Closed).Add<Billing>()` makes `Modules` a place only for organization: it can have the folder of `Billing` and files with no code.
- `Closed` also denies each type in a subfolder that is not a place. `Open` is its match: it accepts all unplaced types, also if the default denies them.

## Rules of another package

An architecture package can write its own traits and evaluators:

1. Derive a record from `Evaluator<TypeContext>` or `Evaluator<PlaceContext>`. Give it a code that is not a `UMP` code.
2. To search the full app, read `ConceptMap` of the type context: `Types`, `Of` and `Source`.
3. Write a step as an extension method of `TypeSubject` or `PlaceSubject`. It calls `Then` with the evaluator.

The test app `tests/fixtures/kinds` has an example: `AreHandledOnce`.

## Generated types

A generated type is in a place if its file names a source file with `#pragma checksum`, as the code of a `.razor` file does. The type has the place of that file, and its findings show that file.

## Chains

`And`, `Or` and `Nor` repeat the last step with another concept, and join the answers. `Chain` in `Rules/` has the three steps, and `RulePart` joins the parts. A new selector or evaluator needs no code for them.

| Step | Answer of a selector | Answer of an evaluator |
|---|---|---|
| `And` | All select the type | The type meets all |
| `Or` | One or more select it | The type meets one or more |
| `Nor` | None selects it | The type meets none |

- `For<Job>().Or<Report>()` selects the types of the two concepts. `For<Job>().And<Report>()` selects only a type that is in both.
- `Denies<Model>().And<Store>()` denies the two. `Denies<Model>().Or<Store>()` finds only a type that uses the two.
- `InOther` and `Under` after an evaluator apply to each concept of the evaluator.
- After `Are`, the chain repeats `Are` with another trait. If no side of `Are(Record).Or(Sealed)` is met, it gives one finding for each side. `Are(Record | Sealed)` gives one finding for the two.
- `And` of a placement only adds the next place. `Has` has all three steps.

## Generated code

The generator reads each public selector, evaluator and trait of the library:

| New class | Generated code |
|---|---|
| A selector or an evaluator for types | Its step, for example `UnderStep`. The step of a class that derives directly from `Selector` accepts real types |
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
| A tool command | A public method of a class in a slice of its feature, for example `Validator.Validate` in `src/Features/Validation/Slices/Validate/`. `src/apphost.json` gives it its name. The `ExitCode` property of its result is the exit code of the tool | AppHost runs it |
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
