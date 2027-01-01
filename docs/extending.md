# Extension points

This document lists what a pack and an app can add to Umpire, and the limits. Read it before you start a pack, before an app changes the rules of its pack, or before you make a type of the engine `public`. `docs/rules.md` says how to write each part.

```text
ABox.Umpire  →  pack (an architecture, for example VSA)  →  app
 steps, traits     concepts, rules, its own rule parts       settings, or its own architecture class
```

| | Pack | App |
|---|---|---|
| Starts from | `Architecture` | The architecture class of the pack, or its name in `.umpireconfig` |
| References | `ABox.Umpire` | The pack. Also `ABox.Umpire`, if the app writes rule parts |
| Defines | Places, rules, defaults and rule parts | More places and rules, and its own rule parts |

Each extension point of a pack is also open to an app, because both use the same generator.

## Elements that a pack can create

Each element is one class. The steps and the trait members are generated.

| Element | Derive from | How a statement uses it |
|---|---|---|
| Concept with a folder | `Concept` | `Add<Domain>()`, `For<Domain>()` |
| Concept for a real type | `Concept<T>` | `For<MessageConcept>()` |
| Concept that selects its types | `Concept` and `IConceptResolver` | `For<Job>()` |
| Rule for types | `Evaluator<TypeContext>` | `For<Domain>().HasMembers(3, 4)` |
| Rule for places | `Evaluator<PlaceContext>` | `For<Feature>().HasReadme()` |
| Selector | `Selector`, or `TypeSelector` for a type | `For<Domain>().NameStartsWith("Order")` |
| Selector for a place | `PlaceSelector`, or `TargetSelector` after a relation only | `For<Job>().Inside<Infra>()` |
| Type trait | `TypeTrait` | `Are(Public)`, `For<Domain>(Public)` |
| Filter trait | `FilterTrait` | `For<Domain>(Short)`. `Are` does not accept it |
| Result trait | `ResultTrait` | `Has<Handler>(AtLeastTwo)` |
| Placement trait | `PlacementTrait` | `Add<Domain>(NamedAsFolder)` |

These elements have no step. Other code reads them:

| Element | Derive from | Read by |
|---|---|---|
| Model | `IRuleModel` | `context.Get<UsingLines>()` in an evaluator, a selector or a trait |
| Query | `IQuery<TModel>` | Umpire, at the first use of the model |
| Relation trait | `RelationTrait` | An evaluator, in `Traits` of each `TypeUse` |
| Placement strategy | `IPlacementStrategy` | Umpire, if `Configure` sets `PlacementStrategy` |

### Requirements

- A rule part is a `public` record with no type parameters.
- A trait has no parameters.
- The architecture class is `partial`, so that its traits become members.
- An architecture and a concept have a constructor with no parameters.
- A query asks in its constructor only for `Solution`, `Model<TModel>`, or another service that Umpire registers.
- Queries, relation traits and concepts that select types are in the assembly of the architecture, or of one of its base classes.

## What a pack gives to an app

An app gets the `public` concepts and the steps through the reference. The architecture class decides the rest:

| The pack writes | The app can |
|---|---|
| A class that is not `sealed` or `abstract` | Use its name in `.umpireconfig`, or derive from it |
| An `abstract` class | Only derive from it |
| A `sealed` class | Only use its name |
| A `partial` class that is not `sealed` | Use its traits in a derived class: `Are(Public)` |
| A `protected virtual` method, which `DefineRules` calls | Replace that group of rules |
| A concept that is not `sealed` | Derive from it, to change its folder or its options |
| An option in `Configure` | Change it only in a derived class: the code wins over `.umpireconfig` |
| `architectureOptions.Root ??= "src"` in `Configure` | Change it in `.umpireconfig` |

`Root` is the only setting that can have a default of the pack, because the others always have a value. So set another option in `Configure` only if each app must have it. To let apps remove a group of rules, put the group in its own `protected virtual` method.

## What an app can do

### With settings only

The app writes no architecture code. `umpire.architecture` names the class of the pack:

```ini
[*]
umpire.architecture = AcmeArchitecture
umpire.architecture.root = src
```

| Key after `umpire.` | Value |
|---|---|
| `architecture` | The name of the class. If two have it, add the assembly: `AcmeArchitecture, Acme.Rules` |
| `architecture.root` | A folder |
| `architecture.default_use` | `allowed` or `denied` |
| `architecture.default_passed_on_use` | `allowed` or `denied` |
| `architecture.default_unplaced_type` | `allowed` or `denied` |
| `architecture.default_parent_rules` | `apply`, `override` or `ignore` |
| `architecture.default_outer_rules` | `apply`, `override` or `ignore` |
| `architecture.default_apply_rules_to_nested` | `true` or `false` |
| `report.warnings_as_errors` | `true` or `false` |
| `build.ignore_errors` | `true` or `false` |

### With its own architecture class

The app derives from the class of the pack, and `umpire.architecture` names the derived class:

```csharp
public sealed partial class ShopArchitecture: AcmeArchitecture
{
    protected override void DefinePlacement(Placement placement)
    {
        base.DefinePlacement(placement);
        placement.Add<Reports>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Reports>().Are(Sealed);
    }
}
```

| To | Write |
|---|---|
| Add a place or a rule | A statement after the call of `base`, as above |
| Add a place inside a place of the pack | `placement.Children.Single(child => child.Concept is Domain).Add<Reports>()` |
| Add a rule part | The element, as a pack does |
| Replace a rule for one concept | A child concept with `ParentRules = Propagation.Override`, its `Add`, and a rule with the same topic |
| Remove all rules or places of the pack | The method without the call of `base` |

- Do not add a concept of the pack a second time. Each `Add` makes a place, so a rule such as `Has` gives its finding two times.
- A `Uses<Infra>()` of the app does not remove a `Denies<Infra>()` of the pack for the same concept, because a denial wins. Use a child concept:

```csharp
public sealed class ShopDomain: Domain
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        base.Configure(conceptOptions);
        conceptOptions.ParentRules = Propagation.Override;
    }
}

placement.Add<ShopDomain>();
ruleBook.For<ShopDomain>().Uses<Infra>();
```

- If the pack also places `Domain` in the same folder, its rules for places, such as `Has`, still ask that place. To replace such a rule, write `DefinePlacement` without the call of `base`.

## Limits

### Closed in the engine

The compiler refuses each of these outside the engine:

| Element | Reason | Use |
|---|---|---|
| A relation such as `Uses` | Its method `Match` is not public | A relation trait, and an evaluator that reads `TypeUses` |
| A connection kind | Its members are `internal` | A model and a query |
| An engine rule | It reads all rules and options | An evaluator |
| A model for engine rules only, `IModel` | `Get` of a context does not accept it | `IRuleModel` |

### Not possible

- A validation runs one architecture, and a class has one base class. So an app cannot derive from two packs.
- A second pack can give its rules as an extension method of `RuleBook`. Its queries and relation traits are not found. Its concepts for real types need an `Add`.
- No setting stops one rule or changes its severity. `.editorconfig` and `#pragma warning disable` have no effect on findings.
- `.umpireconfig` accepts only the keys of the engine. A pack gives its own options as `virtual` members of its architecture class.

### Mistakes with no clear message

| Mistake | Result |
|---|---|
| A rule part is not `public`, or has a type parameter | The step does not exist (CS1061) |
| The architecture class is not `partial` | The trait is a type, not a value (CS0119) |
| A selector and an evaluator have the same step name | The generator stops (CS8785), and all steps of the project are missing |
| An app and its pack have the same step with the same parameters | The call is ambiguous (CS0121) |
| A rule names a `Concept<T>` from another assembly, without its `Add` | The rule finds nothing, with no message |
| The tool and the pack use `ABox.Umpire` versions with different rule APIs | The check can stop with `Method not found` |
