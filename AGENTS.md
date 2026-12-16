# AGENTS.md

Umpire checks the architecture of .NET apps. Its first architecture pack is VSA (Vertical Slice Architecture). This repository is a rebuild: the old code in `MgCohen/vsa-template` is a reference only.

Read this file first. It holds the main rules. Each other document holds one subject, and this file links to it.

## Map

| Path | Content |
|---|---|
| `src/runtime/` | The runtime: the kernel, the bus and the hosts. No Roslyn |
| `src/rules/` | The rule model, the engine and the `umpire` tool |
| `src/packs/<pack>/` | All projects of one pack |
| `tests/` | One test project for each side, and `Repo.Tests` |
| `docs/` | The documents below |

| Document | Subject |
|---|---|
| `docs/projects.md` | Each project, its reason and its allowed references |
| `docs/code.md` | The code standards |
| `docs/workflow.md` | The work loop and the PR limits |
| `docs/decisions.md` | The decisions and the non-goals |
| `docs/playbooks/` | One checklist for each of the three traps |
| `docs/specs/` | One spec for each library |

## The three traps

The old repository had 443 PRs in seven weeks, and 37 % of them were cleanup or fixes. Three traps caused most of the rework. Each trap has a playbook and a guard test.

| Trap | Playbook | Guard |
|---|---|---|
| Repeated code | `docs/playbooks/reuse.md` | `DuplicateCodeTests` |
| Fighting the platform | `docs/playbooks/platform.md` | `BuildFileTests` |
| Growth with no plan | `docs/playbooks/plan.md` | `ProjectMapTests`, public API files |

## Main rules

1. **Plan first.** A new project, public type, package or stored format needs a spec entry before the code (`docs/playbooks/plan.md`).
2. **Read before you plan.** Read the code that the change touches before you write a plan.
3. **One home for each piece of logic.** Search before you write. On the second copy, extract the code to its one home.
4. **No abstraction before a second use.** No interface, base class, factory or wrapper with one implementation.
5. **Use the platform.** Use the standard .NET, MSBuild and Roslyn mechanism first. A custom mechanism needs a decision entry with its reason.
6. **References go down only.** Each project and each reference is in `docs/projects.md`. A project needs one of the five reasons.
7. **Git holds input only.** No generated file and no build output in git.
8. **No hand-kept lists.** Use globs, conventions and discovery.
9. **Docs change in the same PR as the code.** A document describes the current state only.
10. **A guard fails, the PR stops.** Do not weaken a guard to make a PR pass. Change the rule in its document first, in its own PR.

## Commands

```bash
dotnet build Umpire.slnx
dotnet test --project tests/Repo.Tests/Repo.Tests.csproj
```

## Working rules of the owner

- Write all prose in ASD-STE100 Simplified Technical English.
- Decide technical questions alone. Ask the owner only about design or policy.
- The owner decides each merge of a PR that changes rules, analyzers or the public API.
- Keep each decision in the words of the owner. Do not add technology choices.
