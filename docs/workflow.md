# Workflow

One library at a time: the spec, then the code, then a review of the whole library. The next library starts only when the current one passes its spec, its API baseline and the guards.

```
spec PR (owner merges) -> code PRs (one plan step each) -> library review -> next library
```

## Limits

Change a limit here only.

| Limit | Value |
|---|---|
| Lines changed in one PR, docs not counted | 500 |
| Code files changed in one PR | 15 |
| Plan steps in one PR | 1 |

## One PR

1. Read the spec and the code that the step touches.
2. Do the step. Change the spec and the docs in the same PR.
3. Run the build, the tests of the projects that you changed, and `Repo.Tests`. CI is off, so this step is the only run of the guards.
4. Open the PR. Give the test results in the PR text.
5. Another agent that did not write the code reviews the diff against `AGENTS.md` and the playbooks.
6. Fix the findings. Then the PR is ready for the merge.

## Parallel work

- Split work into parallel lanes only when the plan shows the files of each lane.
- Two lanes never change the same file.
- Shared code has one owner lane.

## Tests

- A worker runs the tests of the projects that it changes.
- Before a merge to `main`, run the full test set one time.

## Changes to the rules

- Change a rule of `AGENTS.md`, a playbook or this file in its own PR.
- Do not change these rules during a run of work. Change them between runs.
- A guard test changes only in the PR that changes its rule.
