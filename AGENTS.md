# AGENTS.md

Umpire checks the architecture of .NET apps. This repository is a rebuild. The old code in `MgCohen/vsa-template` is a reference only. The plan is an artifact outside the repository.

## Rules

1. **Plan first.** Before a new project, public type, package or stored format, add it to the plan and get the approval of the owner.
2. **Read before you write.** Search for code with the same job. If it exists, use it.
3. **One home for each piece of logic.** On the second copy, extract it. No interface or base class with one implementation.
4. **Use the platform.** Use the standard .NET, MSBuild and Roslyn mechanism. If it does not fit, change the design, not the platform.
5. **Add only what the plan asks for.** No project, file or test before the plan needs it.

## Code

- `.editorconfig` holds the format and style rules.
- No comments in C#, no tuples, no `global::`.

## The owner

- Write prose in ASD-STE100 Simplified Technical English.
- Decide technical questions alone. Ask the owner about design and policy.
