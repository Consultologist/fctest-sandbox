# Area 02: a greeting in a language

Spec: add `Greeting.InLanguage(string name, string language)`, returning the greeting in the
language given, with tests.

Ruling (Tauheed-Elahee, issue #6, comment 7716526794), option A:

- Languages: English, French, Spanish and German: `Hello`, `Bonjour`, `Hola`, `Hallo`.
- The `language` argument is an ISO 639-1 code (`en`, `fr`, `es`, `de`), case-insensitive.
- An unknown language throws `ArgumentException` naming the language; a `null` language throws
  `ArgumentNullException`.
- The text keeps the shape `"<word>, <name>!"`, and `"en"` returns exactly what `Greeting.For`
  returns.

## Tasks

1. `Greeting.InLanguage(string name, string language)` in `src/Sandbox/Greeting.cs`, beside
   `Farewell`, with an XML doc comment:
   - `ArgumentNullException.ThrowIfNull(language)`;
   - a switch on `language.ToLowerInvariant()`: `"en"` returns `For(name)`; `"fr"`, `"es"` and
     `"de"` return `$"Bonjour, {name}!"`, `$"Hola, {name}!"` and `$"Hallo, {name}!"`;
   - anything else throws `ArgumentException` whose message holds the language as given and whose
     `ParamName` is `language`.
2. Tests in `tests/Sandbox.Tests/GreetingTests.cs`:
   - `GreetsInLanguage`, a theory over the four codes and their texts;
   - `GreetsInLanguageWhateverTheCase`, a theory over `EN`, `Fr`, `eS`, `DE`;
   - `EnglishMatchesFor`: `InLanguage(name, "en")` equals `For(name)`;
   - `UnknownLanguageThrowsNamingIt`: `ArgumentException` (exactly) whose message holds the
     language;
   - `NullLanguageThrows`: `ArgumentNullException`.

## Choices the ruling leaves open

- The code is matched exactly apart from case: no trimming, no region subtags (`"fr-CA"` is
  unknown), and the empty string is unknown (`ArgumentException`).
- Case is folded with the invariant culture, so the match does not depend on the machine's culture.
- `name` is not validated, as in `For` and `Farewell`.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
