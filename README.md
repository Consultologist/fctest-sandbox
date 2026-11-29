# fctest-sandbox

A throwaway repository for testing [factoryctl](https://github.com/Consultologist/factoryctl):
its test build `fctest` runs Claude Code sessions here, one area at a time, and its gate merges
each finished area into the `fctest-build` branch. Nothing here is meant to last. It has one content repository,
[fctest-content](https://github.com/Consultologist/fctest-content), which area 03 also changes.

- `src/Sandbox/`: a tiny .NET 10 library.
- `tests/Sandbox.Tests/`: its xUnit tests.
- `tests/Sandbox.BrowserTests/`: a Playwright test in Chromium's headless shell.
- `factoryctl/fctest.toml`: the build's config, the source for `/etc/factoryctl/builds/fctest.toml`
  (no secrets; fill in `<owner-login>` before installing it).
- `docs/TEST-PLAN.md`: what each area of the test build tests, and the operator's checks.
- `.github/workflows/ci.yml`: CI, whose job `test` is the check the gate waits for.
- `docs/BUILD-RUNBOOK.md`: the sessions' instructions, generated with `factoryctl runbook fctest`
  and filled in by the owner (not here yet).

To run the tests locally: `dotnet build`, then
`pwsh tests/Sandbox.BrowserTests/bin/Debug/net10.0/playwright.ps1 install chromium --only-shell`
once, then `dotnet test`.
