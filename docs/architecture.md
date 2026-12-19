# Architecture

This document says how projects reference each other, when to make a project, and where new code goes. Read it before you add a project or code that is not in an existing project.

This repository holds the engine: the rule model, the check, the generators and the tool. Architecture implementations, for example VSA, and the code that apps run, are in the architectures repository (name and link come when it exists).

## References

- References go down only. A project never references a project above it.
- Each project references other projects of this repository as project references.

## When a project exists

Make a project only for one of these reasons:

| Reason | Meaning |
|---|---|
| First of its folder | The first project of a top folder of `src/` |
| Keeps a dependency out | Its dependency must not reach another DLL |
| Different load place | It loads into another process or target |
| Installed separately | A consumer adds it on its own |
| Executable | It is a program |

## Folders

```
src/
  rules/              the rule projects: the rule model, the engine, generators
  tool/               the umpire tool
tests/
  <Folder>.Tests/     one test project for each top folder of src/
  fixtures/<name>/    the test apps, each with its test architecture
scripts/              file-based C# scripts
docs/                 the guides
```

## Where new code goes

A project is one DLL and one package. Use the first row that fits the new code:

| New code | Place | Reason |
|---|---|---|
| Code that one project uses | A folder in that project | No new project |
| A tool command or template | A folder in `Umpire.Tool` | No new project |
| Rule model and engine | `src/rules/Umpire.Rules/` | First of its folder |
| A source generator | `src/rules/<Name>/` | Different load place |
| The tool | `src/tool/Umpire.Tool/` | Executable |

- If projects in two top folders of `src/` use the same code, ask the owner. The first case sets the rule.
- When you add a project, add its row to `docs/map.md`: folder, reason, references and package. The first project makes the file.

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
