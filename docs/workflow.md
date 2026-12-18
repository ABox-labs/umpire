# Workflow

This document says how a change goes from the plan to a merged PR. Read it before each task.

Build one library at a time: the plan step, then the code, then a review of the whole library.

## Plan first

1. Find the step of the plan for the change.
2. If the change adds a project, a public type, a package or a stored format, add it to the plan first.
3. Get the approval of the owner for that plan change.
4. Read the code that the step touches.
5. Build only what the step names.

## One PR

1. Do one plan step in the PR.
2. Run the tests, as `docs/testing.md` says.
3. If the PR changes a behavior or an API, change the plan in the same step.
4. Another agent, which did not write the code, reviews the diff against `AGENTS.md` and `docs/`.
5. Fix the findings. Then the PR is ready for the merge.

## Parallel work

- Split work into parallel lanes only when the plan shows the files of each lane.
- Two lanes never change the same file.

## The owner

- Write prose in ASD-STE100 Simplified Technical English.
- Decide technical questions alone. Ask the owner about design and policy.
