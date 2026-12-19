# Testing

This document says how to write a test and how to run the tests. Read it before you add or change a test, and before you open a PR.

## Where tests go

- Each project of `src/` has one test project: `tests/<Project>.Tests/`, for example `Umpire.Engine.Tests`.
- A test helper stays in its test project. If a second test project needs it, ask the owner.
- Test apps go in `tests/fixtures/<name>/`. Each test app has a test architecture, written for the test, and a text file of its expected findings.

## Write a test

- Test the public API, with one behavior in each test.
- Name a test `Behavior_condition`, for example `Rule_fails_on_denied_use`.
- Choose the first test kind that shows the behavior: in process first, a real build last.
- A small, clean test set is better than a large set with failures.

## Run the tests

- Run the tests of the projects that you changed.
- Before a merge to `main`, run the full test set one time.
