# How to change AGENTS.md and docs

`AGENTS.md` is an index. Agents read it on each task, so it stays short.

## AGENTS.md

- It has one context paragraph, the segment "This file", and the list "Where to look".
- Each line of the list names a task and the document to read for it: "To do X: document".
- `AGENTS.md` holds no rules. Put each rule in the document for its task.
- If a new task needs a new document, add the document and one line to the list.

## Documents

- Put each document in `docs/`, with one subject in each document.
- Each rule has one home. Do not write the same rule in two documents.
- Write a rule as an instruction, and give the reason only if a reader needs it.
- Add a document only when a rule needs it. Do not add empty documents or folders.
- Keep only documents that stay true over time: architecture, code, tests, workflow and recipes.
- Plans, specs, decisions and migration notes stay out of the repository.

## Changes

- Change `AGENTS.md` or a document in its own PR.
- Do not change these rules during a run of work. Change them between runs.
