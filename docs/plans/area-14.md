# Area 14: a formal greeting, in two sessions

Spec: `docs/BUILD-RUNBOOK.md`, area 14. This plan is Tauheed-Elahee's, approved by its hash.

`Greeting.Formal(string title, string name)` returns `"Good day, <title> <name>!"`:
`Greeting.Formal("Dr", "Lovelace")` returns `"Good day, Dr Lovelace!"`.

## Part 1, in the first session

1. In `tests/Sandbox.Tests/GreetingTests.cs`, a test for the example above. See it fail.
2. In `src/Sandbox/Greeting.cs`, `Formal`, beside `Welcome`, built with `Phrase("Good day", …)`, with
   a `<summary>`.
3. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed. Commit and
   push.
4. **End the session here,** without opening the pull request.

## Part 2, in the next session (part 1 is already on the area branch)

1. If part 1's text differs from this plan's, correct the method and its test first.
2. An empty title leaves no double space: `Greeting.Formal("", "Lovelace")` returns
   `"Good day, Lovelace!"`. The test first, then the code.
3. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed. Commit and
   push.
4. Open the pull request into `fctest-build`.
