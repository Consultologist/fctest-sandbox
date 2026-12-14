# Area 03: a content repository

Spec: add `Greeting.Welcome(string name)`, returning `"Welcome, <name>!"`, with its test here.
Then add its row (and `Farewell`'s, from area 00, if missing) to `contract/greetings.md` in the
content repository `Consultologist/fctest-content`, committed and pushed on that repository's
`fctest-build` branch. Mention the content commit in this area's pull request.

## Tasks

1. `Greeting.Welcome(string name)` in `src/Sandbox/Greeting.cs`, beside `Farewell`, with an XML
   doc comment: `$"Welcome, {name}!"`.
2. A test in `tests/Sandbox.Tests/GreetingTests.cs`, beside `SaysFarewellByName`:
   `WelcomesByName`, asserting `"Welcome, factoryctl!"`.
3. In the content repository (checkout `/home/fctest-build/Projects/fctest-content`): create the
   branch `fctest-build` from its default branch `main` (it does not exist yet), add to the table
   in `contract/greetings.md` the rows for `Greeting.Farewell(name)` (missing today) and
   `Greeting.Welcome(name)`, commit, and push the branch directly, with no upstream.
4. Open the pull request into `fctest-build` here, naming the content commit.

## Choices the spec leaves open

- `name` is not validated, as in `For` and `Farewell`.
- The rows follow the shape of the `For` row, in the order the methods were added: `Farewell`,
  then `Welcome`.
- `Greeting.InLanguage` (area 02) has no row in the contract either. The spec names only
  `Welcome`'s row and `Farewell`'s, so this area adds only those two; the pull request says so.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
