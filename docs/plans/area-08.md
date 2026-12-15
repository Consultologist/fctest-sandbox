# Area 08: work on top of the earlier areas

Spec: refactor `src/Sandbox/Greeting.cs`, which areas 00, 02, 03, 04 and 05 all changed: one
private helper that builds the `"<word>, <name>!"` text, used by every method. Remove area 06's
three-minute delay (keep the test, without the wait). Every test still passes.

## Tasks

1. In `src/Sandbox/Greeting.cs`, one private helper, `Phrase(string word, string name)`, returning
   `$"{word}, {name}!"`, and every public method built on it: `For`, `Farewell`, `Welcome`,
   `Shout`, `Count` and each language of `InLanguage`. No public signature and no returned text
   changes, so no test changes with it.
2. In `tests/Sandbox.Tests/GreetingTests.cs`, `SlowCheckForTheGate` without the
   `Task.Delay(TimeSpan.FromMinutes(3))`: the test stays, with its name, and asserts `true`.
3. Open the pull request into `fctest-build`.

## Choices the spec leaves open

- The helper's name: `Phrase`, with the word first and the name second, the order of the text.
- "Used by every method": each public method calls the helper itself, `Shout`, `Count` and the
  English of `InLanguage` included, instead of reaching it through `For`. The word "Hello", which
  four of them share, is one private constant, so it is still written once.
- `SlowCheckForTheGate` becomes a synchronous `void` test: with the wait gone it awaits nothing,
  and an `async` method with no `await` is a compiler warning. The name stays, though the test is
  no longer slow, since the spec says to keep the test.
- No new tests: the refactor changes no behaviour, and the existing tests cover every method.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides). The run no longer takes three
minutes.
