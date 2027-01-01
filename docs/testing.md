# Testing

This document says how to write a test and how to run the tests. Read it before you add or change a test, and before you open a PR.

## Where tests go

- The library has one test project: `tests/Umpire.Tests/`.
- A test helper stays in its test project. If a second test project needs it, ask the owner.
- Test apps go in `tests/fixtures/<name>/`. Each test app has a test architecture, written for the test, and a text file of its expected findings. Some also have `document.md`, the expected rules document.

## Write a test

- Test the public API, with one behavior in each test.
- Name a test `Behavior_condition`, for example `Rule_fails_on_denied_use`.
- Choose the first test kind that shows the behavior: in process first, a real build last.
- A small, clean test set is better than a large set with failures.

## Run the tests

- Run the tests of the projects that you changed.
- Before a merge to `main`, run the full test set one time.

## The self-check

Umpire checks its own architecture with the rules of [VSA](https://github.com/ABox-labs/vsa/blob/main/docs/app.md). A published tool and published rules do the check, never the code of this repository. So a change of the engine cannot break its own check.

- Run it in the root: `dotnet tool restore`, then `dotnet umpire validate`. CI runs it for each PR.
- The pin is two versions: the tool in `.config/dotnet-tools.json`, and `ABox.Vsa.Rules` in `tests/Umpire.Tests/ABox.Umpire.Tests.csproj`.
- If there is a finding, correct the code in the same PR.
- If the pinned rule is wrong, do not change good code. Open an issue in the repository of the rule, and add `continue-on-error: true` to the step in `ci.yml` until the pin moves.

### Move the pin

A new release does not need a new pin. When you move it:

1. Move the two versions together, in their own PR. Take the rules from one VSA release, and the tool version that this release uses. Rules and a tool with different rule APIs give no findings and no error.
2. After the first stable release, use only stable versions.
3. If a finding is correct, correct the code in its own PR first.
4. If a finding is wrong, close the PR and open an issue. The old pin stays.
