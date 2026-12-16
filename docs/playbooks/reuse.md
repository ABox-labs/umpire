# Playbook: one home for each piece of logic

Trap: repeated code. The old repository had two identical `SafeFile` classes, five ways to find `.umpireconfig` and seven direct JSON users.

## Checklist

1. Before you write a helper, search the repository for its job: the verb and the noun, for example `ReadConfig`, `WriteFile`.
2. If the code exists, use it. If it is in the wrong place, move it first, in its own PR.
3. If the same code is necessary in a second place, extract it to its one home (`docs/projects.md`, "Place of new code"). Do not copy it.
4. Do not extract on the first use. One use stays in its file.
5. Do not add an interface, a base class, a factory or a wrapper with one implementation.
6. If a library of the platform does the job, use it. Write no helper (`platform.md`).

## Guards

- `DuplicateCodeTests` fails when two files in `src/` have the same block of lines.
- Review: each new helper has its search result in the PR text.
