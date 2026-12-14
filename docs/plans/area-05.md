# Area 05: a new NuGet package

Spec: add a dependency on the `Humanizer` package to `src/Sandbox`, and
`Greeting.Count(string name, int times)` that returns `"Hello, <name>!"` followed by `times`
written in words (for example `"Hello, Ada! (three times)"`), with tests for 1 and 3.

## Tasks

1. A `PackageReference` to `Humanizer` in `src/Sandbox/Sandbox.csproj`, and
   `Greeting.Count(string name, int times)` in `src/Sandbox/Greeting.cs`, beside `Shout`, with an
   XML doc comment: `For(name)`, a space, and `times` in words with the noun "time" in
   parentheses, built by Humanizer's `ToWords` (in English) and `ToQuantity` (for "time" or
   "times").
2. Tests in `tests/Sandbox.Tests/GreetingTests.cs`, beside the `Shout` tests: `CountsOnce`,
   asserting `"Hello, factoryctl! (one time)"`, and `CountsThreeTimes`, asserting
   `"Hello, factoryctl! (three times)"`.
3. Open the pull request into `fctest-build`.

## Choices the spec leaves open

- The version of `Humanizer`: the latest stable one on nuget.org, 3.0.10, pinned exactly as the
  test projects pin theirs.
- The text for 1: `"(one time)"`, the singular, since the example's `"(three times)"` is plain
  English and "one times" is not. Humanizer's `ToQuantity` picks the singular or the plural.
- The words are English whatever the machine's culture (the greeting is English), so the result
  is the same on the build server and in CI.
- `name` and `times` are not validated, as in `For`, `Farewell`, `Welcome` and `Shout`: zero and
  negative numbers give whatever Humanizer writes for them.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
