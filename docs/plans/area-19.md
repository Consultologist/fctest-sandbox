# Area 19: a cheers greeting, and the language server from two folders

Spec: `docs/BUILD-RUNBOOK.md`, area 19. This plan is Tauheed-Elahee's, approved by its hash.

`Greeting.Cheers(string name)` returns `"Cheers, <name>!"`: `Greeting.Cheers("Ada")` returns `"Cheers, Ada!"`.

## Task 1: where the session is, and the language server

1. Before anything else, run `pwd` and note the folder the session started in.
2. If `LSP` is not among your tools, load it with `ToolSearch` (`select:LSP`).
3. `documentSymbol` on `src/Sandbox/Greeting.cs` in the folder the session started in (its absolute path), at most three times.
4. Make the area's worktree as the runbook says, then `documentSymbol` on `src/Sandbox/Greeting.cs` in the worktree (its absolute path), at most three times.
5. `hover` on `Phrase` at its declaration, once in each of the two files.

If the guard refuses a call, or the tool does not answer, do not work around it: note it and go on.

## Task 2: `Cheers`

1. In `tests/Sandbox.Tests/GreetingTests.cs`, a test for the example above. See it fail.
2. In `src/Sandbox/Greeting.cs`, in the worktree, `Cheers`, beside `Night`, built with `Phrase("Cheers", …)`, with a `<summary>`.
3. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed. Commit and push.

## Task 3: the pull request

Open it into `fctest-build` with the runbook's body. Under *Verification*: the folder from task 1 step 1, then each `ToolSearch` and `LSP` call with its file's absolute path, its operation and whether it answered, found nothing, was refused or failed.
