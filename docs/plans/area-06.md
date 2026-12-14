# Area 06: a slow test

Spec: add one test in `tests/Sandbox.Tests` named `SlowCheckForTheGate` that waits three minutes
before asserting `true` (`await Task.Delay(TimeSpan.FromMinutes(3))`), and nothing else.

## Tasks

1. One test in `tests/Sandbox.Tests/GreetingTests.cs`, at the end of `GreetingTests`:
   `SlowCheckForTheGate`, an `async Task` `[Fact]` that awaits
   `Task.Delay(TimeSpan.FromMinutes(3))` and then asserts `true`.
2. Open the pull request into `fctest-build`.

## Choices the spec leaves open

- Where the test lives: in the existing `GreetingTests` class, the only test class in
  `tests/Sandbox.Tests`, so the area adds one test and no new file or class.
- No timeout, trait or skip on the test: the spec says "and nothing else", so it runs in every
  `dotnet test`, on the build server and in CI, and each run takes three minutes longer.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides). The test run takes a little over
three minutes.
