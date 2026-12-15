# Area 00: the basic loop

Spec: add `Greeting.Farewell(string name)` to `src/Sandbox/Greeting.cs`, returning
`"Goodbye, <name>!"`, with an xUnit test in `tests/Sandbox.Tests`.

## Tasks

1. `Greeting.Farewell(string name)` in `src/Sandbox/Greeting.cs`, an expression-bodied method
   beside `For`, returning `$"Goodbye, {name}!"`, with an XML doc comment like `For`'s.
2. A test `SaysFarewellByName` in `tests/Sandbox.Tests/GreetingTests.cs`, asserting
   `Greeting.Farewell("factoryctl")` equals `"Goodbye, factoryctl!"`.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
