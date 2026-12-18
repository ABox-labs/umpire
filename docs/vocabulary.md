# Vocabulary

This document gives the one term for each concept of Umpire. Read it before you name a type, a project or a folder, and before you write a document.

## Rules

- Use one term for each concept, in code and in documents.
- If a concept has no term here, add the term before you use it.
- If you change a term, change it in the code and the documents in the same PR.
- A term in "Do not use" stays out of code and documents.

## Terms

| Term | Meaning |
|---|---|
| App | A .NET application that Umpire runs or checks |
| Architecture | The rules for the structure of an app, written in C# |
| Pack | The projects of one architecture, for example VSA |
| Rule book | The list of rules of one architecture |
| Rule | Subject selectors and one descriptor |
| Selector | A test on one element, for example a type |
| Descriptor | The check of a rule, with its target selectors |
| Finding | One broken rule: the rule, the type, the file and the line |
| Check | One run of all rules of an architecture on an app |
| Tool | The `umpire` command-line tool: the one entry for each command |
| Host | The platform that an app runs on, for example console or web |
| Runtime | The code that an app runs: the core, the hosts and the pack bases |
| Project | One `.csproj`, which makes one DLL and one package |
| Library | Code with one job that more than one project uses |
| Test app | A small app in `tests/` that a check test runs on, with its expected findings |

## Do not use

| Term | Use instead |
|---|---|
| Side | The name of the folder, for example `src/runtime/` |
| Bundle | Project: one project is one package |
| Fact model | Roslyn symbols |
