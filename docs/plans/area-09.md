# Area 09: a whisper

Spec: add `Greeting.Whisper(string name)`, returning the greeting in lower case
(`Greeting.Whisper("Ada")` returns `"hello, ada!"`), with an xUnit test in `tests/Sandbox.Tests`.

## Tasks

1. In `src/Sandbox/Greeting.cs`, `Whisper(string name)`, returning
   `Phrase(Hello, name).ToLowerInvariant()`, beside `Shout`; and in
   `tests/Sandbox.Tests/GreetingTests.cs`, `WhispersByName`, asserting the spec's own example:
   `Greeting.Whisper("Ada")` is `"hello, ada!"`.
2. Open the pull request into `fctest-build`.

## Choices the spec leaves open

- Which lower case: the invariant culture's (`ToLowerInvariant`), as `Shout` uses
  `ToUpperInvariant`, so the text does not depend on the server's culture.
- One test, the spec's example; no test for an empty name, which the spec does not ask for here
  (area 04 asked for `Shout`'s by name).
- The area issue did not exist (the build's first session filed areas 00 to 08, before the runbook
  had area 09), so this session filed it, with the runbook's title and label.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
