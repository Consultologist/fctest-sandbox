# Area 13: a greeting for several people, found with the language server

Spec: `docs/BUILD-RUNBOOK.md`, area 13. This plan is Tauheed-Elahee's, approved by its hash.

`Greeting.ForAll(IEnumerable<string> names)` returns one greeting for all the names:

| Names | Result |
|---|---|
| `["Ada"]` | `"Hello, Ada!"` |
| `["Ada", "Grace"]` | `"Hello, Ada and Grace!"` |
| `["Ada", "Grace", "Alan"]` | `"Hello, Ada, Grace and Alan!"` |
| `[]` | `ArgumentException` naming `names` |
| `null` | `ArgumentNullException` naming `names` |

## Task 1: look, with the `LSP` tool

Use Claude Code's `LSP` tool (the csharp-lsp plugin is installed), not `grep`, from the worktree:

1. `documentSymbol` on `src/Sandbox/Greeting.cs`.
2. `findReferences` on `Phrase`, at its declaration in that file.
3. `hover` on `Phrase` at one of those references.

The server may need a moment to load the solution: when a call answers that it is not ready or finds
nothing, try it again, at most three times. If the guard refuses a call, or the tool still does not
answer, do not work around it: note it for the pull request and go on to task 2.

## Task 2: `ForAll`

1. In `tests/Sandbox.Tests/GreetingTests.cs`, tests for every row of the table. See them fail.
2. In `src/Sandbox/Greeting.cs`, beside `Twice`, `public static string ForAll(IEnumerable<string>
   names)`, with a `<summary>` like its neighbours. Read `names` once, and build the text with
   `Phrase(Hello, …)`.
3. `goToDefinition` with the `LSP` tool, from `Greeting.ForAll` in the new test.
4. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed.
5. Commit and push.

## Task 3: the pull request

Open it into `fctest-build` with the runbook's body. Under *Verification*, list each `LSP` call with
its operation and whether it answered, was refused or failed.
