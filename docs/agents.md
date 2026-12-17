# How to change AGENTS.md and docs

`AGENTS.md` is an index. Agents read it on each task, so it stays short.

## AGENTS.md

- It has one context paragraph, the segment "This file", and then the segments.
- A segment is a heading and two lines at most.
- A segment holds a rule, or a summary of a rule and a pointer to its document.
- If a rule needs more than two lines, put it in a document and keep only the pointer in `AGENTS.md`.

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
