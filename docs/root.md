# Root folder

This document says why each root file exists and how to maintain it. Read it before you add, change or remove a root file.

Each file in the root folder has an entry in this document. A file with no entry does not belong in the root.

## Rules

- Add a root file only when a tool reads it from the root, or when a real need comes. Do not add a file for a future need.
- Before you add a root file, add its entry here, in the same PR.
- If you remove a root file, remove its entry in the same PR.
- If a file can be in a subfolder, put it there.
- Each entry gives: why the file exists, the tradeoff, and how to maintain it.

## Files

### `README.md`

- **Why:** GitHub shows it on the repository page. It tells a person what Umpire is and where to start.
- **Tradeoff:** It can repeat `AGENTS.md`. Keep it to the product and a pointer to `AGENTS.md`.
- **Maintain:** Change it only when the product description changes.

### `AGENTS.md`

- **Why:** Agents read it from the root at the start of each task.
- **Tradeoff:** Agents read all of it on each task, so each line costs time. It holds no rules, only pointers.
- **Maintain:** Follow `docs/agents.md`.

### `CLAUDE.md`

- **Why:** Claude Code reads it from the root. Its one line imports `AGENTS.md`.
- **Tradeoff:** It is a second file for one tool.
- **Maintain:** Do not add text to it. Put the text in `AGENTS.md` or in `docs/`.

### `LICENSE`

- **Why:** GitHub and the users of the packages read the license from it.
- **Tradeoff:** None.
- **Maintain:** Keep it the same as `PackageLicenseExpression` in `src/ABox.Umpire.csproj` and `tests/Packages/check.sh`.

### `.editorconfig`

- **Why:** The IDE and the build read the format and style rules only from this file. `root = true` stops a search above the repository.
- **Tradeoff:** It is long, and one file holds all rules. A subfolder file can change rules for its folder, but each one makes the rules harder to find.
- **Maintain:** It is a base file, the same in all ABox repositories. Follow `docs/workflow.md`.

### `.copier-answers.yml`

- **Why:** `copier update` reads it from the root. It holds the template version and the answers of this repository.
- **Tradeoff:** None.
- **Maintain:** Copier writes it. Do not edit it by hand.

### `.gitignore`

- **Why:** Git reads it from the root. It keeps build output, editor files and secrets out of git.
- **Tradeoff:** A pattern that is too wide can hide a real input file.
- **Maintain:** Add a pattern only for a file that a tool makes. Never ignore a file that the build needs.

### `.gitattributes`

- **Why:** Git reads it from the root. It keeps LF line endings in the repository on each machine, and marks binary files.
- **Tradeoff:** None for one contributor on Windows and Linux. Without it, Windows can commit CRLF and each line shows as changed.
- **Maintain:** Add a line for a new binary file type or a Windows-only script type.

### `.config/dotnet-tools.json`

- **Why:** `dotnet tool restore` reads it. It pins the published `umpire` tool that checks this repository.
- **Tradeoff:** The pin is in two places, because the test project has the version of the rules.
- **Maintain:** Follow "Move the pin" in `docs/testing.md`.

### `.umpireconfig`

- **Why:** `umpire validate` reads it from the folder that it checks. It selects the VSA rules and the folder `src/`.
- **Tradeoff:** None.
- **Maintain:** Add only a key that the pinned tool knows. Keep the section `[/*]`, so that the test apps do not get these settings.

### `global.json`

- **Why:** The `dotnet` command reads it from the root. It selects the SDK band and the test runner `Microsoft.Testing.Platform` for `dotnet test`.
- **Tradeoff:** A machine without an SDK of the band cannot build. `rollForward` `latestFeature` accepts each newer feature band of the same major version.
- **Maintain:** Change the SDK version only for a new major version of .NET, in its own PR.

### `Directory.Build.props`

- **Why:** MSBuild imports it into each project below the root. It holds the target framework, nullable, the output folder `artifacts/` and the build checks.
- **Tradeoff:** A setting here applies to each project, also the test apps. A project that needs another value sets it in its own `.csproj`.
- **Maintain:** Add only a setting that each project needs. Warnings are errors, and the build enforces the style rules of `.editorconfig`.

### `ABox.Umpire.slnx`

- **Why:** `dotnet build` and `dotnet test` in the root use it. It lists the projects of `generators/`, `src/` and `tests/`.
- **Tradeoff:** The test apps of `tests/fixtures/` are not in it, because the tests build them.
- **Maintain:** Add each new project of `generators/`, `src/` and `tests/` in the PR that adds the project.
