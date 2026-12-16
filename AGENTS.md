# AGENTS.md

Umpire checks the architecture of .NET apps. This repository is a rebuild. The old code in `MgCohen/vsa-template` is a reference only.

## Rules

1. **Plan first.** Before a new project, public type, package or stored format, write a short spec in `docs/specs/<library>.md` and get the approval of the owner.
2. **Read before you write.** Search for code with the same job. If it exists, use it.
3. **One home for each piece of logic.** On the second copy, extract it. No interface or base class with one implementation.
4. **Use the platform.** Use the standard .NET, MSBuild and Roslyn mechanism. If it does not fit, change the design, not the platform.
5. **Projects are in the map.** Each project and each reference is in `docs/projects.md`.
6. **Git holds input only.** No generated files, no hand-kept lists.
7. **A guard fails, the PR stops.** Do not weaken a guard to pass.

## Code

- The build enforces the style: `.editorconfig`, and warnings are errors.
- No comments in C#, no tuples, no `global::`.
- Test the public API, one behavior in each test.

## Each PR

- One step, 500 changed lines maximum.
- Run the build and `Repo.Tests` before you open the PR. CI is off.
- Change the docs in the same PR as the code.

```bash
dotnet build Umpire.slnx
dotnet test --project tests/Repo.Tests/Repo.Tests.csproj
```

## The owner

- Write prose in ASD-STE100 Simplified Technical English.
- Decide technical questions alone. Ask the owner about design and policy.
