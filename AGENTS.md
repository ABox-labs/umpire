# AGENTS.md

Umpire checks the architecture of .NET apps. This repository is a rebuild, and the old code in `MgCohen/vsa-template` is a reference only. The plan, the specs and the decisions are artifacts outside the repository.

## This file

Each segment has two lines at most, or a pointer to a document. If a rule needs more than two lines, put it in `docs/` and point to it ([docs/agents.md](docs/agents.md)).

## Plan first

Before you add a project, a public type, a package or a stored format, add it to the plan and get the approval of the owner. Build only what the plan step names ([docs/workflow.md](docs/workflow.md)).

## One home for each piece of logic

Search for code with the same job before you write it. Extract on the second copy, and add no interface or base class with one implementation ([docs/code.md](docs/code.md#reuse)).

## Use the platform

Use the standard .NET, MSBuild, NuGet or Roslyn mechanism. If it does not fit, change the design, not the platform ([docs/code.md](docs/code.md#platform)).

## Architecture

References go down only, and a project exists only for a named reason ([docs/architecture.md](docs/architecture.md)). The project list and graph are in the [plan](https://claude.ai/artifact/9SqAQKRD4d51KFgc1yCVrV).

## Code

`.editorconfig` holds the format and style rules. The other code rules are in [docs/code.md](docs/code.md).

## Pull requests

Do one plan step in each PR. Another agent reviews the diff before the merge ([docs/workflow.md](docs/workflow.md)).

## The owner

Write prose in ASD-STE100 Simplified Technical English. Decide technical questions alone, and ask the owner about design and policy.
