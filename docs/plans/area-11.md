# Area 11: a greeting backwards

Spec (the area issue, #35, written by Tauheed-Elahee): add `Greeting.Backwards(string name)`,
returning the greeting with its characters in reverse order (`Greeting.Backwards("Ada")` returns
`"!adA ,olleH"`), with an xUnit test in `tests/Sandbox.Tests`.

## Tasks

1. In `src/Sandbox/Greeting.cs`, `Backwards(string name)`, building the greeting with
   `Phrase(Hello, name)` and returning its characters in reverse order, beside `Twice`; and in
   `tests/Sandbox.Tests/GreetingTests.cs`, `GreetsBackwardsByName`, asserting the spec's own
   example: `Greeting.Backwards("Ada")` is `"!adA ,olleH"`.
2. Open the pull request into `fctest-build`.

## Choices the spec leaves open

- The runbook has no "Area 11" section (it ends at area 10, and this branch's copy at area 08);
  the area issue's body, which Tauheed-Elahee wrote, states the area in full, so it is the spec.
- "Characters" are the string's `char`s (UTF-16 code units), reversed with `Array.Reverse`: the
  smallest reading, and the spec's example is plain ASCII. A name with surrogate pairs or
  combining marks is not kept together.
- One test, the spec's example; no test for an empty name, which the spec does not ask for.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
