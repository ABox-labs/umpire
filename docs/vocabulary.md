# Vocabulary

This document gives the one term for each concept of Umpire. Read it before you name a type, a project or a folder, and before you write a document.

## Rules

- Use one term for each concept, in code and in documents.
- If a concept has no term here, add the term before you use it.
- If you change a term, change it in the code and the documents in the same PR.

## Terms

| Term | Meaning |
|---|---|
| App | A .NET application that Umpire checks |
| Model | Data that rules share, with no logic, for example `TypeUses` |
| App model | All models of an app. `AppModel` has the queries, and runs each one at the first use of its model |
| Query | It fills one model, for example `TypeUsesQuery`. It gets its data in the constructor |
| Architecture | The rules for the structure of an app, written in C# |
| Statement | One line of the definition of an architecture |
| Placement statement, or placement | One line in `DefinePlacement`, for example `placement.Add<Storage>(Open)`. It says where the types of a concept are |
| Rule statement, or rule | One line in `DefineRules`, for example `ruleBook.For<Handler>().Are(Sealed)`. It says what must be true |
| Root | The folder that holds the places of an app. `ArchitectureOptions.Root` gives the default, and `umpire.architecture.root` replaces it |
| Pack | The projects of one architecture implementation, for example VSA, in its own repository |
| Rule book | The list of rules of one architecture |
| Rule | What a rule statement makes: a subject and an evaluator. A place rule has one place as its subject, a type rule has a selector |
| Selector | It selects the subject or the target of a rule, by concept or real type |
| Concept | A name for the types of one folder, for the types that its `IConceptResolver` selects, or for a real type with `Concept<T>` |
| Parent, child | A concept or real type, and one that derives from it. Rules go down by inheritance |
| Outer, nested | A concept, and one that is in its place. Rules go down by nesting |
| Propagation | What a concept does with the rules of its parent or outer concept: `Apply`, `Override` or `Ignore` |
| Place | The position of a concept in an app. The placement strategy gives its name, for example from a folder |
| Group | A concept with many places, one for each member, for example each feature |
| Concept map | The place of each type of an app in the architecture. `ConceptMap` is the model |
| Reach | The concepts whose rules reach a place or a type |
| Topic | What a rule is about: its trait, its target or its evaluator. `Override` replaces a rule with the same topic |
| Real type | A type of the app or of a package, used in a rule in place of a concept |
| Generic argument | A type in the type arguments of a base type or interface of another type. `ICommand<Receipt>` gives `Receipt` |
| Connection | One type names another type in a fixed position, for example as a generic argument. `ConnectionKind` is its kind |
| Evaluator | The logic of a rule, for example `AreEvaluator` or `HasEvaluator` |
| Engine rule | A rule that the engine always has, for example `UnplacedTypeRule`. It selects its places or types itself, and it can read the options and all other rules |
| Rule part | A selector, an evaluator or a trait. It can hold two other parts of its kind, joined with an operation |
| Operation | The logic that joins two rule parts: `And`, `Or` or `Nor` |
| Trait | A named value that a statement takes, for example `Sealed` or `Closed`. The generator makes it a member of the architecture |
| Filter trait | A trait that answers yes or no about one type, for example `Direct`. A type trait, such as `Sealed`, is a filter trait that needs only the type. `&`, `\|` and `!` combine filter traits |
| Placement trait | A trait that decides which unplaced types a place accepts: `Open` all, `Flat` those directly in its folder, `Closed` none |
| Chain | The steps `And`, `Or` and `Nor`, which repeat the last step with other values of its parameters |
| Relation evaluator | An evaluator for the uses of a type. Its relation has the subject and the target |
| Context | What a rule looks at: one place, or one type |
| Step | A word of a rule statement, for example `For`, `Denies` or `Under` |
| Relation | A use of one concept by another concept |
| Type use | The uses of one type by another type: their lines and their relation traits |
| Relation trait | A yes or no about one use in the code: `Exposed` or `Inherited`. Umpire adds it when it reads the code, and no statement names it |
| Syntax context | One piece of code and its semantic model. A relation trait reads it |
| Type relation | A type use with the place of the two types |
| Verdict | The answer to a case: allowed or denied |
| Default | The verdict for a case that no rule decides. `umpire.architecture.default_use` is the default for a use |
| Exposed use | A use in the signature of a member that is not `private`: a base type, an interface, a constraint, or the type of a member or parameter. A constructor parameter is not exposed, except in a record. `Exposes` allows it, `Uses` does not |
| Inherited use | A use in the base list, or in the signature of a member that a base type or an interface requires. `Inherits` allows only this use |
| Pass on | If X can use Y, and Y exposes Z, X can use Z. `umpire.architecture.default_passed_on_use` is the default for this use |
| Unplaced type | A type in the root that is outside all places, in a subfolder of a place that is not a place, or directly in a place, if no `Has` rule or nested concept names it. `umpire.architecture.default_unplaced_type` is the default for it |
| Match | A context that an evaluator found, for example an installer of the place |
| Result trait | A trait that checks the matches of a statement, for example `One` or `Forbidden` |
| Sentence | A rule in plain English, made from the names and values of its statement, for example "A Handler type must be sealed." |
| Rules document | A Markdown document of one architecture: its concepts, and one sentence for each rule. `umpire describe` writes it |
| Finding | One broken rule: the type, the file, the line, the message and the finding lines |
| Finding line | One line after the first line of a finding, with a label and a text, for example `Fix: ...` |
| Global line | A class that adds one finding line to each finding, for example `BrokenRuleLine` |
| Validation | One run of all rules of an architecture on an app |
| Tool | The `umpire` command-line tool: the one entry for each command |
| Project | One `.csproj`, which makes one DLL and one package |
| Library | Code with one job that more than one project uses |
| Test app | A small app in `tests/fixtures/`, with a test architecture and expected findings |
