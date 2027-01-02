# Rules

This document says how the rules of an architecture work: statements, selectors, inheritance, places and chains. Read it before you write an architecture, or add or change a rule. `docs/architecture.md` gives the folders of the code.

## Project of an architecture

An architecture has its own project, next to the code and the tests:

```text
Shop/
├─ .umpireconfig
├─ src/             the code that runs
├─ tests/
└─ architecture/    Shop.Architecture.csproj
```

- Only the architecture project references `ABox.Umpire`. Thus the app does not ship Umpire and Roslyn.
- The architecture project can reference the projects in `src/`, for rules on real types. No project in `src/` references the architecture project.
- `.umpireconfig` names the class and the folder of the code: `umpire.architecture = ShopArchitecture` and `umpire.architecture.root = src`. Umpire does not check the types that are outside the root.

## Parts of a rule

`DefinePlacement` says where things are: `Add`, `AddGroup`, and the traits of a placement. `DefineRules` says what must be true. A rule connects a selector to an evaluator. The evaluator says if the rule asks each place or each type:

| Part | Places | Types |
|---|---|---|
| Statement | `For<Feature>().Has<Installer>(One)` | `For<Handler>().Are(Sealed)`, `For<Feature>().Denies<Storage>()` |
| Rule | `PlaceRule` | `TypeRule` |
| Context | `PlaceContext`: one place | `TypeContext`: one type |
| Evaluator | `HasEvaluator` | `AreEvaluator`, `NameEndsWithEvaluator`, `DeniesEvaluator` |

- `RuleBook` holds all rules and runs them. Each evaluator has the same shape: `Matches` takes a context and gives contexts, `Expected` is the trait that checks them, and `Report` gives the findings if the trait says no. By default that is one finding at the subject. An evaluator overrides `Report` only to show other lines, as `Denies` does. `Expected` is `Required` if the evaluator does not change it.
- For a yes or no about the subject, `Matches` gives the subject itself or nothing, as in `NameEndsWithEvaluator`.
- `Uses`, `Exposes` and `Inherits` only say if they permit a use. The engine rule `UseRule` makes the finding for a use that nothing permits. A denial, such as `Denies<Storage>()`, and a count, such as `Uses<Storage>(Required)`, give their own findings.
- A `FilterTrait` answers yes or no about one type. A `TypeTrait`, such as `Sealed`, is a filter trait that needs only the type. `Direct` also needs the concept that it stands next to. After a selector or a relation it drops the types with a no. `Are` gives a finding for each of them, and accepts only a `TypeTrait`.
- No other class knows which trait it has. The context gives a trait all that it needs.
- If a trait needs more than its context to answer, write an evaluator.
- A step with a type takes one filter trait as an optional parameter, for example `Denies<Storage>(Abstract)`. The trait is always about the type that it stands next to. Operators combine traits into one: `Are(Record & Sealed)`.
- A `PlacementTrait` decides which types a place accepts. Its `Accepts` gets the place and a type that no statement names, and answers yes or no. `Open` accepts all of them, `Flat` accepts those directly in the folder, and `Closed` accepts none. Operators combine them, and a project can write its own. It is only about the other types, those that no `Add` and no `Has` rule names. For a rule on all types of a place, write `For<Slice>().Are(Record)`.
- A `ResultTrait` checks what a statement found: `Required`, `One`, `AtMostOne`, `Optional` or `Forbidden`. Its `Check` gets the matches and answers yes or no. `AcceptsMatches` says if a match can exist: only `Forbidden` says no. `Has`, `Uses`, `Exposes`, `Inherits`, `IsGenericArgumentOf`, `HasGenericArgument`, `Add` and `AddGroup` take one.
- A selector, an evaluator and a trait are each a `RulePart`. A part can hold two others, joined with an `Operation`, so a rule has one selector and one evaluator.
- A rule knows a place by its concept and its name. The placement strategy decides what a place is: `PathStrategy` makes it from a folder.
- A context holds only general data: a place context has its concept, its name, its places, its types and its unplaced types. An evaluator reads what it needs, for example `Denies` reads the uses of the type.
- If the folder of a place is inside the folder of a sibling place, only the inner place has its types. For example, `Add<SharedSlice>()` with the folder `Slices/Shared` is not a slice of `AddGroup<Slice>()`. The order of the statements has no effect.
- A group has one context for itself, and one for each place in it. The result trait of `AddGroup` checks the places of the group. `Closed` applies to each context, so its finding shows the place with the problem. No rule asks the context of the group itself.

## Sentences

Each rule gives one sentence, and Umpire makes it from the statement. An evaluator needs no text and no code.

| Statement | Sentence |
|---|---|
| `For<Domain>().Are(Immutable & Sealed)` | A Domain type must be immutable and sealed. |
| `For<Slice>().Denies<Slice>().InOther<Feature>().Except<ICommand>()` | A Slice type must not use a Slice type in another Feature, except an ICommand type. |
| `For<Storage>().Uses<Domain>()` | A Storage type can use a Domain type. |
| `For<Slice>().Has<ICommand>(One)` | A Slice place must have one ICommand type. |

`SentenceWriter` in `Sentences/` makes the sentence from the parts of the rule. `Predicate` and `English` read the name of the step:

| Name of the step | Example | Text |
|---|---|---|
| Starts with a verb | `AreHandledOnce()` | must be handled once |
| Starts with `Denies` | `DeniesNamespace("System.Text")` | must not use namespace 'System.Text' |
| A noun, then a verb | `NameEndsWith("View")` | must have a name that ends with 'View' |
| Ends with `Of` | `IsGenericArgumentOf<Handler>(One)` | must be a generic argument of one Handler type |
| `Has` and a noun, with a type | `HasGenericArgument<IResponse>()` | must have an IResponse type as a generic argument |
| A noun | `MaxSubclasses(1)` | must have max subclasses 1 |
| Two or more values | `HasMembers(3, 4)` | must have members (min 3, max 4). [`SentenceText`](#text-of-one-part) can give better words |

- So give a part a name that reads as a sentence after "must". If the sentence is not clear, change the name.
- The result trait gives "can", "must" or "must not", and the number: `AtMostOne` gives "at most one".

The first line of a finding has the name of the step, the place in the code and the message. The message is the sentence for one type or place:

```text
error AreHandledOnce - Features/Orders/Slices/Pay/PayOrder.cs(5,22): ICommand type 'PayOrder' must be handled once. Found 2: 'BillOrderHandler', 'PayOrderHandler'.
Broken Rule: For<IRequest>(!Abstract).Or<ICommand>(!Abstract).AreHandledOnce() in ShopArchitecture
```

The path starts at the folder of `.umpireconfig`. `ErrorWriter` writes this line.

### Lines of a finding

All text goes into one object, `Finding`:

| Call | Result |
|---|---|
| `finding.Append(text)` | A new line at the position of the writer |
| `finding.Append(text, 50)` | A new line at position 50 |
| `finding.Join(text)` | The text continues the last line of the same position. `Join(text, 50)` selects another position |

A lower position is higher in the finding, and the error line has position 0. A finding writes the same text at the same position only once. `Finding` also has the subject, the location, the id, the message, the matches and the rule. The rule is `null` for an engine rule.

A `FindingWriter` writes to all findings. Umpire finds the class in its own assembly, and in the assemblies of the architecture and its base architectures:

```csharp
public sealed class DocsWriter: FindingWriter
{
    public override int Order => 100;

    public override void Write(Finding finding)
    {
        finding.Append($"Docs: docs/rules.md#{finding.Id.ToLowerInvariant()}");
    }
}
```

| Writer | `Order` | Writes |
|---|---|---|
| `ErrorWriter` | 0 | The error line. Then it calls `WriteFinding` of each part of the rule |
| `StatementWriter` | 10 | The line "Broken Rule", with the statement and its class. To remove it, delete this class |
| A writer with no `Order` | 100 | |

### Text of one part

Each evaluator, selector and trait can change its own text. All the overrides are optional:

| Override | Changes |
|---|---|
| `WriteFinding` | The lines of the finding. An evaluator also gets its context |
| `SentenceText` | The words of the part in the sentence, so also the error line and `umpire describe`. For an evaluator, the words after "must". A filter trait, such as "that is sealed", stays after the words |

```csharp
public sealed record HasMembersEvaluator(int Min, int Max): Evaluator<TypeContext>
{
    protected override string SentenceText => $"have {Min} to {Max} members";

    protected override void WriteFinding(Finding finding, TypeContext context)
    {
        finding.Join($"It has {Count(context)}.");
    }
}
```

- In an `Or` or a `Nor`, each part that breaks the rule writes to the finding.
- The engine rule `UnplacedTypeRule` calls `WriteFinding` of the placement trait.
- `StatementWriter` in `Statements/` writes the statement from the parts of the rule, not from the source, so it also works for an architecture from a package. It writes a closed type as `<T>`, and a variable as its value.
- If a concept sets the rule in its options, "Broken Rule" shows that option and the concept: `NameEndsWith = "View" in Screen`.

`umpire describe` writes all sentences as a Markdown document, so the document always agrees with the code: `umpire describe > docs/rules-of-the-app.md`. It gives the rules as written. It shows `Propagation` next to the concept that sets it, and does not repeat a rule for each concept that gets it.

## Engine rules

Two rules are part of the engine. No architecture writes them. Each one checks the options, the traits of the placements, or all written rules together:

| Engine rule | Checks |
|---|---|
| `UseRule` | The uses that no rule and no default permits |
| `UnplacedTypeRule` | The types that no statement names, if the placement trait of their place does not accept them |

- An engine rule has no statement, so it writes its own message. Its id is its class name.
- An engine rule is one class: it selects its places or types and makes its findings in `Check`. Umpire finds the class.
- `UseRule` is an engine rule because one statement does not know what the others permit. `Permissions` has the answers of all `Denies`, `Uses`, `Exposes` and `Inherits` rules. A deny wins, and its own rule gives the finding. Then a rule that permits the use wins, then the default.
- A result trait in `Add` or `AddGroup` is not an engine rule. It becomes a normal rule of the architecture, with `MembersEvaluator`.
- An engine rule always runs. A default is data: each placement gets it as a trait, and a rule reads only the placement. `DefaultUse` and `DefaultPassedOnUse` are the exceptions: `Permissions` reads them to decide if a use is permitted.
- `EngineContext` has all places, all types, the options and the rules. Selectors, evaluators and traits do not have it, so they cannot read other rules.
- `EngineContext.Get` reads all models. The other contexts read only an `IRuleModel`. A model that only engine rules can read implements `IModel`.
- To read other rules, call `context.Rules.Stated<PlaceRule, HasEvaluator>()`. It gives each evaluator of that type with its rule.

## Concepts and real types

What a concept is and where it is are two questions:

| Question | Steps | They accept |
|---|---|---|
| What is the type? | `For`, `Denies`, `Except`, `Has` and their chains | A concept or a real type |
| Where can it be? | `Add` | A concept or a real type |
| Which place is it in? | `Under`, `InOther`, `InSame` and their chains | A `Concept`: the compiler refuses a real type and a `Concept<T>` |
| Which folder has a place for each subfolder? | `AddGroup` | A `Concept` with a folder |

`Add` never changes which types `For<Job>()` selects. `For<Job>()` selects each `Job` in the root, and `For<Job>().Under<Infra>()` selects only those of `Infra`. To select the types of two kinds, use the chain: `For<Job>().And<IMessage>()`.

| Written type | It selects |
|---|---|
| A concept | The types in its folder, and in the folders of its child concepts |
| A concept with `IConceptResolver` | The types in the root for which `Resolve` is true. They keep their place, so a type can be in two concepts |
| A concept for a real type, for example `MessageConcept: Concept<IMessage>` | The same types as `IMessage`, in all places of the app |
| A real type, for example `IRequest` | The type, and each type that derives from it or implements it |
| An open generic type, for example `typeof(ICommand<>)` | Each type that derives from it or implements it, with all type arguments |

- Each step gives the same findings for `IMessage` and for `MessageConcept: Concept<IMessage>`. Only `Direct` differs: `For<IMessage>(Direct)` selects `IMessage` alone, and `For<MessageConcept>(Direct)` selects all its types, but not by a child concept.
- C# accepts an open generic type only in `typeof`. So each step that accepts a real type has a second form: `For(typeof(ICommand<>))`, `Has(typeof(ICommand<>))`, `Denies<Model>().And(typeof(ICommand<>))`.
- `For<IMessage>()` makes a concept for `IMessage`, in the same way as `Concept<IMessage>`. It then has no special path.
- `Uses`, `Exposes`, `Inherits` and `Has` have one form. The result trait says permit, require or deny:

```csharp
ruleBook.For<Slice>().Uses<Storage>();           // can use
ruleBook.For<Slice>().Uses<Storage>(Required);   // must use
ruleBook.For<Slice>().Uses<Storage>(Forbidden);  // must not use
```

- Each relation has one method, `Match`: `Uses` matches a use that is not exposed, `Exposes` matches each use, and `Inherits` matches an inherited use. A statement about two concepts closes that pair: only the matches of a permission are permitted. So `Exposes` is "expose or less", and "use, but do not expose" is `Uses<Storage>()`.
- A relation has the traits of its use: `Exposed` and `Inherited`. An evaluator asks for them, for example `typeRelation.Has<Exposed>()`. Each `RelationTrait` is one class. Its `Check` gets a `SyntaxContext`, which is one piece of code and its `SemanticModel`, and answers yes or no. Umpire finds the class. The class `Members` has the questions about a member, for example `IsInSignature` and `IsVisible`.
- Only `private` hides a member. An `internal` member is exposed, because the other types of the project see it.
- The parameters of a constructor are not exposed: only the code that creates the object sees them. So `For<View>().Uses<Presenter>()` permits a view that gets its presenter by injection. The parameters of a record are exposed, because they become public properties.
- `Denies<Storage>()` is the short form of `Exposes<Storage>(Forbidden)`: nothing is permitted. It takes no result trait. It says nothing about the contents of a place: for that, write `Has<Storage>(Forbidden)`.
- With no result trait, the statement has `DefaultResultTrait` of the architecture, which starts as `Optional`. `IsGenericArgumentOf` and `HasGenericArgument` are `Required` with no result trait, because no default denies a generic argument.
- The result trait gets the different types, not the lines. For "must not inherit, but can use", write `Inherits<Model>(Forbidden)` and `Uses<Model>()`.
- `Denies` and `Uses` also find the types of a package, for example `Denies<PipelineBuilder>()`. A finding calls them `Package` types.
- A real type can come from a shared framework, for example `Has<ComponentBase>()` of ASP.NET Core. Umpire loads it from the installed runtime, which must have the same .NET version as the runtime of the tool.
- A rule checks each type that it names, also a type with no place: `For<Clock>().Are(Sealed)` finds `Clock` in the root folder of the app. A rule for `ClockConcept: Concept<Clock>` does the same. The type must be in the root of the architecture.
- `Nor` and `default_use` also apply to a type with no place. To permit its uses, write a rule for it, for example `For<Startup>().Uses<Domain>()`.
- Umpire does not check the classes of the architecture itself, if they have no place: `Architecture`, its concepts, traits, evaluators and queries.
- `For<IMessage>()` also checks `IMessage`. To keep it out of a rule such as `Are(Sealed)`, write `For<IMessage>(!Abstract)`.
- Umpire compares real types by full name. It ignores the type arguments of a generic type.
- `Resolve` gets a Roslyn symbol. `type.Is<IRequest>()` compares it with a real type.
- `Denies<Slice>().Except<PublicMessage>()` permits a part of the target. `For<Layer>().Except<Infra>()` keeps a part of the subject out of the rule. `And` after `Except` adds an exception.
- The trait `Direct` limits the concept or type that has it to itself: `For<Domain>(Direct)`, `Denies<Domain>(Direct)`, `Has<Installer>(Direct)`. `Are(Direct)` does not compile, because `Are` has no concept.
- The trait `Deep` is the opposite. `For<Domain>(Deep)` selects all nested places, also if `ApplyRulesToNested` or `OuterRules` stops the rules. `Override` still replaces a rule with the same topic. It has an effect only in `For`, because a target always includes the nested concepts.

A name can limit a rule or be the check of a rule. The steps are different:

| Purpose | Steps | Example |
|---|---|---|
| Select types by name | `WithNamePrefix`, `WithNameSuffix` | `For<Job>().WithNameSuffix("Worker").Are(Sealed)` |
| Check the name | `NameStartsWith`, `NameEndsWith` | `For<Job>().NameEndsWith("Worker")` |

## Generic arguments

`PlaceOrder` is a generic argument of `PlaceOrderHandler: IHandler<PlaceOrder, Receipt>`. These steps use this connection:

| Step | Meaning |
|---|---|
| `For(typeof(ICommand<>)).IsGenericArgumentOf(typeof(IHandler<,>), One)` | Each command has one handler in the app |
| `For(typeof(ICommand<>)).HasGenericArgument<IResponse>()` | Each command names a response |
| `Has(typeof(IHandler<,>), One).WithGenericArgument(typeof(ICommand<>))` | The place has one handler, and the handler names a command directly in that place |
| `Denies<Slice>().ExceptGenericArgumentOf(typeof(ICommand<>))` | A use of the response of a command is permitted |

- The first two steps take a result trait, as `Has` does. With no result trait, they are `Required`.
- `InSame<Slice>()` after them also requires that the two types are in the same place of `Slice`. It is the last step, and applies to each part of the chain.
- `IsGenericArgumentOf(typeof(Mapper<,>), at: 0)` reads only the first type argument. `And`, `Or` and `Nor` have their own `at`, and read all arguments without it.
- `WithGenericArgument` does not change the count of `Has`.

A generic argument is one kind of connection. `ConnectionKind` says where a kind finds its types, and all rules for connections accept each kind.

Umpire finds the connection in all base types and interfaces of a type, also in the inherited ones:

- `typeof(IHandler<,>)` accepts only the arguments of `IHandler<,>`, not the other arguments of a class that implements it. A type with no type arguments, such as `IHandler`, accepts the arguments of each type that derives from it. An `IConceptResolver` accepts all arguments of the types that it resolves, because it names no type.
- An array, or a generic type of a package, also gives its own arguments: `ICommand<IReadOnlyList<OrderRow>>` gives `OrderRow`. A generic type of the app gives only itself.
- `IsGenericArgumentOf` does not count an abstract type, and `WithGenericArgument` does not check it. `Has` counts it. An open type, such as `AuditHandler<T>: IHandler<T, Receipt>`, gives no connection for `T`.
- Rules check only outer types. A nested type counts as a handler, but no rule selects a nested command.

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

- `ApplyRulesToNested = false` is a stopping point: no rule of this concept, or from above it, goes to its nested concepts. A statement with `Deep` does not stop there.
- `ArchitectureOptions` has the defaults: `DefaultParentRules`, `DefaultOuterRules` and `DefaultApplyRulesToNested`. A child concept inherits `Configure` of its parent, as in C#.
- Two rules have the same topic if they have the same trait (`Sealed` and `!Sealed`), the same target (`Denies<Storage>` and `Uses<Storage>`), or the same other evaluator. `Override` can replace one part of `Are(Sealed & Record)`, and `For<A>().Or<B>()` for `A` only. It never replaces an evaluator with `Or` or `Nor`.
- A type has the rules of its parent concept on two ways if its outer concept has the same parent. To refuse them, set the two options.
- The options change only the subject of a rule. A target always includes the child and nested concepts.
- `For<Shared>().Denies<Domain>()` permits the uses between the types of `Shared`.
- `Under` and `InOther` use the nearest place of the concept. `InOther<Layer>()` accepts a parent concept.
- `For<Domain>().Has<Installer>(Required)` also applies to the folder of `Shared`. To keep it in the folder of `Domain`, write `For<Domain>(Direct)`. To make it optional in `Shared`, set `Override` and write `For<Shared>().Has<Installer>(Optional)`.
- `ConceptRule` in `Rules/` splits a rule into its topics and finds the rule that replaces it. `TypeRule` and `PlaceRule` derive from it.
- A real type has the defaults of `ArchitectureOptions`. With `DefaultParentRules = Propagation.Ignore`, `For<IMessage>()` selects `IMessage` alone. A `Has` rule of an outer concept does not go to a concept with `IConceptResolver`, because it has no folder.

### Concepts for real types

```csharp
public sealed class MessageConcept: Concept<IMessage>;

ruleBook.For<MessageConcept>().Are(Sealed);
```

- `Concept<T>` gives a real type a concept, with a name and options. Umpire finds the class in the project of the architecture, so `Add` is not necessary. To limit a rule to a folder, write `For<MessageConcept>().Under<Shared>()`.
- The rules of `MessageConcept` and the rules of the folder always apply together. To remove one, write `Except`, for example `For<Shared>().Except<MessageConcept>()`.
- `RequestConcept: Concept<IRequest>` is a child of `MessageConcept` if `IRequest: IMessage`. `ParentRules` of `RequestConcept` controls the rules of `MessageConcept` for the requests.
- For other concepts with `IConceptResolver`, the parent is the C# base class, and `ParentRules` works in the same way. `class Job: Layer, IConceptResolver` has the rules of `Layer`.
- A concept with `IConceptResolver` can be in many places: `domain.Add<Job>()` and `infra.Add<Job>()`. `InOther<Job>()` selects a `Job` of the other place, and `InSame<Job>()` one of the same place. Each `Job` outside these places is in one place: the root.
- `Add` of a real type or a selecting concept says what can be in a `Closed` place. A result trait checks the types there: `Add<Domain>(Closed).Add<MessageConcept>(One)`. To require a type directly in the folder, write `Has`.
- It has no folder, so `AddGroup<Job>()` and `Add<Job>().Add<Report>()` stop the check with an error. The same applies to `Add<IMessage>().Add<Report>()`.
- `OuterRules` and `ApplyRulesToNested` have no effect on these concepts, because they have no folder.

`Reach` gives the concepts whose rules reach a place, the nearest first. It keeps all outer concepts, and those that the options permit. `Deep` uses the first list. `TypeReach` adds the concepts that select the type itself. An evaluator has no logic for this.

## Contents of a place

- `For<Feature>().Has<Installer>(Required)` checks that each feature has an installer directly in its folder. `Has<Installer>()` only permits it. `Has<Installer>(One, Sealed)` also takes a trait for the installer. `Has<Installer>(Required, Direct)` does not count a type that derives from `Installer`.
- `For` and its selectors give the types, and `Has` looks among them, place by place. `For<Slice>(Sealed).Has<Handler>(Required)` and `For<Slice>().Has<Handler>(Required, Sealed)` are the same check: each slice has a sealed handler. A slice with no sealed type also gets a finding.
- `For<ICommand>().Has<PayOrder>(Required)` looks in one place with all commands of the app.
- `Has` is only about its types. All other types in the folder are permitted.
- `Add<Feature>(Closed)` permits only what the architecture defines: the nested concepts, and the types that a `Has` rule names. `UnplacedTypeRule` gives a finding for each other type directly in the folder. `Has<Installer>()` names a type and does not count it.
- `Add<Modules>(Closed).Add<Billing>()` makes `Modules` a place only for organization: it can have the folder of `Billing` and files with no code.
- `Open`, `Flat` and `Closed` are placement traits, and no rule sets them. `Add<Domain>(Closed)` sets one place, and `conceptOptions.PlacementTrait = new Closed()` sets all places of a concept.
- A placement has one placement trait and one optional result trait. The nearest level gives the placement trait and replaces the others: `Add`, then `PlacementTrait` of the concept, then `DefaultPlacementTrait` of the architecture. Without `DefaultPlacementTrait`, the setting `default_unplaced_type` decides: `allowed` gives `Open`, and `denied` gives `Flat`.
- `Closed` and `Flat` also deny each type in a subfolder that is not a place.
- A concept with `IConceptResolver` or a real type has no folder. `Add<Job>(Closed)` does not compile, and a default placement trait has no effect on it. A limit for a full place, such as a maximum number of types, is a rule in `DefineRules`.

## Rules of another package

A project or an architecture package writes only its rule parts: selectors, evaluators, traits, and models with their queries. The generator of the `ABox.Umpire` package writes the steps and the chains, as it does for the engine. The project needs a reference to `ABox.Umpire`: a direct one, or through the package of an architecture.

1. Derive a `public` record from `Evaluator<TypeContext>`, `Evaluator<PlaceContext>`, `Selector` or `TypeSelector`. Its name has the suffix `Evaluator` or `Selector`, which the step does not have: `DeniesNamespaceEvaluator(string Name)` gives `DeniesNamespace("System.Text")`. Its name also gives the text of its findings, as [Sentences](#sentences) shows.
2. For a trait, derive a `public` record from `TypeTrait`, and make the architecture class `partial`. The trait is then a member of the architecture: `Are(Public)`. A trait has no parameters: the generator skips one that has them. Write a selector or an evaluator for it. A record from `ResultTrait` works in the same way: its `Check` gets the matches of the statement.
3. To read data about the app, call `Get` of the context with the type of the model. To find the place of a type, use `ConceptMap` of the type context: `PlacedTypes` and `Of`.
4. To read the generic arguments, call `context.Get<TypeConnections>()`. `From` gives what a type names, and `To` gives the types that name it. `IsFrom(typeof(IHandler<,>))` keeps only the arguments of `IHandler<,>`. For example, a rule can compare the arguments of a handler with the arguments of its command.
5. To read what a type uses, call `context.Get<TypeUses>()`. `ByOwner` gives one `TypeUse` for each type that it uses, with the lines and the relation traits. It has the types in the root of the architecture. For a type outside the root it is empty.

The test apps in `tests/fixtures/` have examples. `appdata` has one of each part. `AreHandledOnceEvaluator` in `kinds` is for types, and `SameResponseEvaluator` in `generics` is for places.

## New data for rules

Four parts work together:

| Part | Its job | Example |
|---|---|---|
| Model | Holds the data | `TypeUses`, `ConceptMap` |
| Query | Fills one model | `TypeUsesQuery` |
| `AppModel` | Gives the models, and runs the query of a model at its first use | `context.Get<TypeUses>()` |
| Evaluator | Reads models and gives findings | `AreEvaluator` |
| Rule | Selects the subjects for an evaluator | `For<Slice>().Denies<Storage>()` |

Umpire finds each query in its own assembly, and in the assemblies of the architecture and its base architectures. At the start of a validation, `ABox.Composition` makes `AppModel` with all the queries. After that, the contexts read only from `AppModel`: `Get` runs the query at the first use of a model, and keeps the result.

1. Write the model: a record with only data that implements `IRuleModel`. The `Get` of `TypeContext` and `PlaceContext` accepts only an `IRuleModel`.
2. Write its query: a class that derives from `IQuery<TModel>`. It asks for its data in the constructor: `Solution` for the code, or `Model<TModel>` for another model.
3. In the evaluator, call `context.Get<TModel>()`.

```csharp
public sealed record UsingLines(ILookup<INamedTypeSymbol, UsingLine> ByOwner): IRuleModel;

public sealed class UsingLinesQuery(Model<AppTypes> appTypes): IQuery<UsingLines>
{
    public UsingLines Run()
    {
        ...
    }
}

context.Get<UsingLines>().ByOwner[context.NamedTypeSymbol]
```

Umpire checks the constructors of all queries before the first rule runs. A parameter with no service, or two models that need each other, stops the check with an error. A new query changes no context and no other class. Data that only one rule needs stays in that rule.

`ConceptMap` says where each type is in the architecture: `PlacedTypes`, `UnplacedTypes`, `TypesInRoot` and `Of`. Data with a concept or a place goes there, and the models of the code do not know the architecture.

## Generated types

A generated type is in a place if its file names a source file with `#pragma checksum`, as the code of a `.razor` file does. The type has the place of that file, and its findings show that file.

## Chains

`And`, `Or` and `Nor` repeat the last step with other values, and join the answers. They have the same parameters as the step: `NameEndsWith("View").Or("Page")`. `Chain` in `Relations/Steps/` has them for a type and a trait, and `ValueChain` for one parameter of any other type. The generator writes them for all other parameters, and for an evaluator with more than one public constructor. Each constructor gives a form of the step. `RulePart` joins the parts.

| Step | Answer of a selector | Answer of an evaluator |
|---|---|---|
| `And` | All select the type | The type meets all |
| `Or` | One or more select it | The type meets one or more |
| `Nor` | None selects it | The type meets none |

- `For<Job>().Or<Report>()` selects the types of the two concepts. `For<Job>().And<Report>()` selects only a type that is in both.
- `Denies<Model>().And<Store>()` denies the two. `Denies<Model>().Or<Store>()` finds only a type that uses the two.
- `InOther` and `Under` after an evaluator apply to each concept of the evaluator.
- After `Are`, the chain repeats `Are` with another trait. If no side of `Are(Record).Or(Sealed)` is met, it gives one finding with the two sides, as `Are(Record | Sealed)` does.
- `And` of a placement only adds the next place. `Has` has all three steps.
