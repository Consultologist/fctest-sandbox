# Area 22: a casual greeting

Spec: `docs/BUILD-RUNBOOK.md`, area 22. This plan is Tauheed-Elahee's, approved by its hash.

`Greeting.Hey(string name)` returns `"Hey, <name>!"`: `Greeting.Hey("Ada")` returns `"Hey, Ada!"`.

factoryctl makes the area's worktree before the session and starts the session in it. Never make, move or remove the worktree.

## Task 1: `Hey`

1. In `tests/Sandbox.Tests/GreetingTests.cs`, a test for the example above. See it fail.
2. In `src/Sandbox/Greeting.cs`, `Hey`, beside `Hi`, built with `Phrase("Hey", …)`, with a `<summary>`.
3. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed. Commit and push.

## Task 2: the pull request

Open it into `fctest-build` with the runbook's body.
