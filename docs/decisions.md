# Decisions

This file holds the decisions of the rebuild, the custom mechanisms and the non-goals. A decision changes only with the agreement of the owner. The source is the page "Umpire rebuild: rules, folders and project graph".

## Decisions

| ID | Decision |
|---|---|
| D1 | One MSBuild call gives the compiler arguments of all projects. Roslyn makes the compilations |
| D2 | The nearest `.umpireconfig` is the entry. It gives the root and the architecture |
| D3 | A generator writes the folder of each visible type into the DLL |
| D4 | Each rule runs alone. A shared config gives the defaults |
| D5 | Rules use native elements: Roslyn symbols and `typeof(T)`. A small facade adds folders and uses |
| D6 | A rule part is a class and one fluent step for each side |
| D7 | The rules library and the folder generator are two DLLs in one package |
| D8 | The `umpire` tool is the one entry. It takes the console host as a package at the last release |
| D9 | The check runs on request, from the tool or a test |

## Custom mechanisms

Each place where the code does not use the standard platform mechanism (`docs/playbooks/platform.md`) has an entry here: the mechanism, the reason and the standard option that failed. A custom build file also goes on the allow list of `BuildFileTests`, in the same PR.

None.

## Reflection

The places where the runtime uses reflection: none.

## Non-goals

Each choice below failed in the old repository. Do not propose it again, unless its reason changes.

| Choice | Reason |
|---|---|
| Bundle packages and source mode | A hand-kept map and many build files |
| Many small library projects | Reference cycles and duplicate helpers |
| The check in each build of each project | Two engine runs in each build |
| Generated files in git | Conflicts in each lane, 87 rebuild commits |
| A fact model or a data model of our own | It repeats the compiler, and no rule read the extra facts |
| Rule kinds before a check uses them | Only one rule ran |
| A marker attribute for registration | A manifest on each class |
| Plans with a file list for each step | Many plan lines, no real findings |
| Document edits during a run of work | Review rounds for documents only |
| PDB reads | Different results in test and build |

## Open questions

The open work items W1 to W8 are on the page "Umpire rebuild: rules, folders and project graph". The first one is the naming pass (W1), which gives the final names of the projects in `docs/projects.md`.
