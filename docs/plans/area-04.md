# Area 04: two sessions

Spec: add `Greeting.Shout(string name)`, returning the greeting in upper case, in two parts.

- Part 1, in the first session: the method and one test. Commit, push, and end the session
  without opening the pull request.
- Part 2, in the next session: a test for an empty name (it returns `"HELLO, !"`). Then open the
  pull request.

## Tasks

Part 1 (the first session):

1. `Greeting.Shout(string name)` in `src/Sandbox/Greeting.cs`, beside `Welcome`, with an XML doc
   comment: `For(name).ToUpperInvariant()`.
2. A test in `tests/Sandbox.Tests/GreetingTests.cs`, beside `WelcomesByName`: `ShoutsByName`,
   asserting `"HELLO, FACTORYCTL!"`.

The first session ends here, with both tasks pushed and no pull request.

Part 2 (the next session):

3. A test in `tests/Sandbox.Tests/GreetingTests.cs`, beside `ShoutsByName`:
   `ShoutsAnEmptyName`, asserting that `Greeting.Shout("")` returns `"HELLO, !"`.
4. Open the pull request into `fctest-build`.

## Choices the spec leaves open

- "The greeting" is `Greeting.For(name)`, so `Shout` upper-cases the whole of it, the name
  included: the empty-name result `"HELLO, !"` fits that.
- Upper case is culture-invariant (`ToUpperInvariant`), so the result does not depend on the
  machine's culture.
- `name` is not validated, as in `For`, `Farewell` and `Welcome`.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
