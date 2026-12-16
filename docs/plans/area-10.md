# Area 10: a greeting said twice

Spec: add `Greeting.Twice(string name)`, returning the greeting twice separated by one space
(`Greeting.Twice("Ada")` returns `"Hello, Ada! Hello, Ada!"`), with an xUnit test in
`tests/Sandbox.Tests`.

## Tasks

1. In `src/Sandbox/Greeting.cs`, `Twice(string name)`, building the greeting once with
   `Phrase(Hello, name)` and returning it twice with one space between, beside `Whisper`; and in
   `tests/Sandbox.Tests/GreetingTests.cs`, `GreetsTwiceByName`, asserting the spec's own example:
   `Greeting.Twice("Ada")` is `"Hello, Ada! Hello, Ada!"`.
2. Open the pull request into `fctest-build`.

## Choices the spec leaves open

- One test, the spec's example; no test for an empty name, which the spec does not ask for.
- The area issue did not exist (the build's first session filed areas 00 to 08, before the runbook
  had area 10), so this session filed it (#31), with the runbook's title and label, as area 09's
  session did for its own.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
