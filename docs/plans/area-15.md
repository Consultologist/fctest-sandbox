# Area 15: a greeting in quotes, in two sessions

Spec: `docs/BUILD-RUNBOOK.md`, area 15. This plan is Tauheed-Elahee's, approved by its hash.

`Greeting.Quoted(string name)` returns the greeting in double quotes: for `"Ada"`, the text
`"Hello, Ada!"` with a `"` at each end.

## Part 1, in the first session

1. In `tests/Sandbox.Tests/GreetingTests.cs`, a test for `"Ada"`. See it fail.
2. In `src/Sandbox/Greeting.cs`, `Quoted`, beside `Twice`, built with `Phrase(Hello, name)`, with a
   `<summary>`.
3. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed. Commit and
   push.
4. **End the session here,** without opening the pull request.

## Part 2, in the next session (part 1 is already on the area branch)

1. In the worktree, `git pull --ff-only origin fctest-area-15`. Between the sessions Tauheed-Elahee
   pushed two commits to this branch: one changes `docs/BUILD-RUNBOOK.md`, the next puts it back.
   They are expected. Leave both as they are: do not revert, rebase or squash them.
2. A test for an empty name, which gives `"Hello, !"` in quotes.
3. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed. Commit and
   push, normally.
4. Open the pull request into `fctest-build`. Under *Decisions made during build*, name the two
   commits.
