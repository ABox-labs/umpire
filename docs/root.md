# Root folder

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

### `.editorconfig`

- **Why:** The IDE and the build read the format and style rules only from this file. `root = true` stops a search above the repository.
- **Tradeoff:** It is long, and one file holds all rules. A subfolder file can change rules for its folder, but each one makes the rules harder to find.
- **Maintain:** Change a rule in its own PR. Give the reason of each `none` or severity change in the PR text.

### `.gitignore`

- **Why:** Git reads it from the root. It keeps build output, editor files and secrets out of git.
- **Tradeoff:** A pattern that is too wide can hide a real input file.
- **Maintain:** Add a pattern only for a file that a tool makes. Never ignore a file that the build needs.

### `.gitattributes`

- **Why:** Git reads it from the root. It keeps LF line endings in the repository on each machine, and marks binary files.
- **Tradeoff:** None for one contributor on Windows and Linux. Without it, Windows can commit CRLF and each line shows as changed.
- **Maintain:** Add a line for a new binary file type or a Windows-only script type.

## Files to add when needed

| File | Add it with | Why |
|---|---|---|
| `Umpire.slnx` | The second project | One entry for build, test and the IDE |
| `Directory.Build.props` | The second project | One home for shared build settings |
| `Directory.Packages.props` | The first package | One version for each package |
| `global.json` | The first tests | The test runner and a fixed SDK |

When you add one of these files, move its row to "Files" as a full entry.
