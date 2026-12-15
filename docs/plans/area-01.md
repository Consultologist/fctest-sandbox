# Area 01: a real browser test

Spec: add a second browser test in `tests/Sandbox.BrowserTests`: a page with a button that shows
`Greeting.Farewell("browser")` when clicked, and a test that clicks it with Playwright and checks
the text.

## Tasks

1. A second test `ClickingTheButtonShowsTheFarewell` in
   `tests/Sandbox.BrowserTests/GreetingPageTests.cs`, beside `ChromiumShowsTheGreeting`:
   - the page (set with `SetContentAsync`) holds a button `#show-farewell` and an empty
     `<p id="farewell">`; the button's click handler writes `Greeting.Farewell("browser")` into
     the paragraph;
   - the test asserts the paragraph is empty before the click, clicks the button with Playwright,
     and asserts the paragraph's text is `"Goodbye, browser!"`.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides).
