# Playbook: plan first

Trap: the code grows with no plan. The old repository redesigned the app start about 10 times and the facts format 6 times in 4 days.

## When you need a spec entry

Write or change a spec in `docs/specs/<library>.md` before the code, if the change adds one of these:

- A project
- A public type or a public member
- A package reference
- A stored format: a file, a config key or a finding code

Other changes need no spec entry.

## Checklist

1. Read the code and the spec that the change touches.
2. Write the spec entry: purpose, public API as a code snippet, behaviors, non-goals.
3. If the change adds a project, add its row to `docs/projects.md`.
4. If the change is a design or policy choice, ask the owner.
5. Open the spec PR. Start the code only after the owner merges it.
6. Build only what the spec names. A need with no task today waits.

## Spec template

```markdown
# <Library>

Purpose: <one sentence>

## Public API
<code snippet: only the public types and members>

## Behaviors
- <one testable behavior for each line>

## Non-goals
- <rule> Reason: <reason>
```

## Guards

- `ProjectMapTests` fails on a project or a reference that is not in `docs/projects.md`.
- The public API files (`PublicAPI.Shipped.txt`, `PublicAPI.Unshipped.txt`) show each API change in the diff.
