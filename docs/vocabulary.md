# Vocabulary

This document gives the one term for each concept of Umpire. Read it before you name a type, a project or a folder, and before you write a document.

## Rules

- Use one term for each concept, in code and in documents.
- If a concept has no term here, add the term before you use it.
- If you change a term, change it in the code and the documents in the same PR.

## Terms

| Term | Meaning |
|---|---|
| App | A .NET application that Umpire checks |
| Architecture | The rules for the structure of an app, written in C# |
| Root | The folder that holds the places of an app. `ArchitectureOptions.Root` gives the default, and `umpire.architecture.root` replaces it |
| Pack | The projects of one architecture implementation, for example VSA, in its own repository |
| Rule book | The list of rules of one architecture |
| Rule | Subject selectors and one descriptor |
| Selector | The conditions that select the subject or the target of a rule |
| Descriptor | The check of a rule, with its target selectors |
| Condition | A test with a text. `&`, `\|` and `!` combine conditions |
| Trait | A condition with its own finding code and message, for a type or a place |
| Requirement | The check of one condition on one type or one place |
| Finding | One broken rule: the rule, the type, the file and the line |
| Check | One run of all rules of an architecture on an app |
| Tool | The `umpire` command-line tool: the one entry for each command |
| Project | One `.csproj`, which makes one DLL and one package |
| Library | Code with one job that more than one project uses |
| Test app | A small app in `tests/fixtures/`, with a test architecture and expected findings |
