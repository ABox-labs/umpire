# Code rules

`.editorconfig` holds the format and style rules. This file holds only the rules that no analyzer enforces.

## C#

- No comments in C#. Put the information in a name.
- No tuples. Use a record with names.
- No `global::`.
- A property has the name of its type, if one property of that type exists.
- A type is `internal` until another project needs it.
- One public type in each file. The file has the name of the type.
- The namespace follows the folder.

## Reuse

1. Before you write a helper, search for its job: the verb and the noun, for example `ReadConfig`.
2. If the code exists, use it. If it is in the wrong place, move it first, in its own PR.
3. On the second copy, extract the code to one home. Do not extract on the first use.
4. Do not add an interface, a base class, a factory or a wrapper with one implementation.

## Platform

1. Use the standard .NET, SDK, MSBuild, NuGet or Roslyn mechanism, with its defaults.
2. If it does not fit, examine the design first. The design often needs the change, not the platform.
3. If the design needs a custom mechanism, add a decision to the plan. Name the standard option that failed.
4. If a fix fails two times, stop. Write down what the platform does, then change the approach.

## Tests

- Test the public API, with one behavior in each test.
- Name a test `Behavior_condition`, for example `Rule_fails_on_denied_use`.
