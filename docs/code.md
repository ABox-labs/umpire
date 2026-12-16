# Code standards

The build enforces most rules: `.editorconfig` sets the style, and `Directory.Build.props` makes each warning an error. This file holds only the rules that no analyzer enforces. If an analyzer can enforce a rule, put the rule in `.editorconfig`, not here.

## Build settings

| Setting | Value |
|---|---|
| Warnings | Errors (`TreatWarningsAsErrors`) |
| Nullable reference types | On |
| Analysis level | `latest-recommended` |
| Style in build | On (`EnforceCodeStyleInBuild`) |
| Package versions | `Directory.Packages.props` only |
| Build output | `artifacts/` (`UseArtifactsOutput`) |

A `NoWarn` or a severity change needs a comment in `.editorconfig` with its reason.

## Code

- No comments in C#. Put the information in a name: a type, a member, a variable or a test.
- No tuples. Use a record with names.
- No `global::`.
- No strings or regular expressions in a rule definition. Use types.
- A property has the name of its type, if one property of that type exists.
- One public type in each file. The file has the name of the type.
- The namespace follows the folder.
- No member, flag or constructor only for a test.
- Minimal public API. A type is `internal` until another project needs it.
- Reflection only in the places that `docs/decisions.md` lists. The runtime must work with AOT and IL2CPP.

## Tests

- Test the public API. One behavior in each test.
- Choose the first test kind that shows the behavior: in process first, a real build last.
- One real build test for each promise to a consumer.
- Test names: `Behavior_condition`, for example `Rule_fails_on_denied_use`.
- A small, clean test set is better than a large set with failures.
