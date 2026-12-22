# Area 18: a good-night greeting, found with the language server

Spec: `docs/BUILD-RUNBOOK.md`, area 18. This plan is Tauheed-Elahee's, approved by its hash.

`Greeting.Night(string name)` returns `"Good night, <name>!"`: `Greeting.Night("Ada")` returns `"Good night, Ada!"`.

## Task 1: look, with the `LSP` tool

Use Claude Code's `LSP` tool (the csharp-lsp plugin is installed), not `grep`, from the worktree. If `LSP` is not among your tools, load it first with `ToolSearch` (`select:LSP`).

1. `documentSymbol` on `src/Sandbox/Greeting.cs`.
2. `findReferences` on `Phrase`, at its declaration in that file.
3. `hover` on `Phrase` at one of those references.
4. `workspaceSymbol` for `Greeting`.

The server may need a moment to load the solution: when a call answers that it is not ready or finds nothing, try it again, at most three times. If the guard refuses a call, or the tool still does not answer, do not work around it: note it for the pull request and go on to task 2.

## Task 2: `Night`

1. In `tests/Sandbox.Tests/GreetingTests.cs`, a test for the example above. See it fail.
2. In `src/Sandbox/Greeting.cs`, `Night`, beside `Morning`, built with `Phrase("Good night", …)`, with a `<summary>` like its neighbours.
3. `goToDefinition` with the `LSP` tool, from `Greeting.Night` in the new test.
4. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed. Commit and push.

## Task 3: the pull request

Open it into `fctest-build` with the runbook's body. Under *Verification*, list each `ToolSearch` and `LSP` call with its operation and whether it answered, was refused or failed.
