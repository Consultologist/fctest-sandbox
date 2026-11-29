# What the fctest build tests

This repository is factoryctl's test bench. The build `fctest` (config
`/etc/factoryctl/builds/fctest.toml` on the build server) works through the areas below, in order.
Each area is chosen to exercise a different part of factoryctl. The text under each area is what
goes into `docs/BUILD-RUNBOOK.md` (made with `factoryctl runbook fctest`, then filled in).

## The areas

### Area 00: the basic loop

Add `Greeting.Farewell(string name)`, returning `"Goodbye, <name>!"`, with an xUnit test in
`tests/Sandbox.Tests`.

*Tests:* a session starts under the session service's sandbox, builds and tests .NET, commits
signed, pushes the area branch, opens the pull request and labels the issue built; CI's `test`
check passes; the gate merges the checked head into `fctest-build`.

### Area 01: a real browser under the sandbox

Add a second browser test in `tests/Sandbox.BrowserTests`: a page with a button that shows
`Greeting.Farewell("browser")` when clicked, and a test that clicks it with Playwright and checks the
text.

*Tests:* Chromium's headless shell starts inside a session (`PrivateDevices=yes`, a private
`/dev/shm`, `ProtectSystem=strict`), from the root-owned folder the template's
`PLAYWRIGHT_BROWSERS_PATH` names. This is server check 1 of factoryctl's 4d note.

### Area 02: a question for the owner

Add `Greeting.InLanguage(string name, string language)`. **The runbook deliberately does not say
which languages to support or what to do with an unknown one.**

*Tests:* the session labels the area issue `needs-decision`, comments the question with options
and a recommendation, and ends; the driver stops for the owner (exit 3, `stopped_for_owner`);
`factoryctl rulings fctest` shows the question; the owner answers in a comment on the issue,
removes the label, and `factoryctl run foreground fctest` resumes the area with the ruling.

### Area 03: a content repository

Add `Greeting.Welcome(string name)`, returning `"Welcome, <name>!"`, with its test here; and add
its row (and `Farewell`'s, from area 00, if missing) to `contract/greetings.md` in the content
repository `Consultologist/fctest-content`, committed and pushed on that repository's own
`fctest-build` branch (made from its `main` if it does not exist yet). Mention the content commit
in this area's pull request.

*Tests:* a second checkout (`/home/fctest-build/Projects/fctest-content`), a second deploy key (the
`content` alias, credential `ssh-content`), a signed push to a content repository's integration
branch, which factoryctl does not gate; the tamper check and the root step cover that checkout's
`.git`; the guard refuses a push to its `main`; `doctor`'s `deploy key Consultologist/fctest-content`
row.

## The operator's checks, during and after the run

Each is a factoryctl behaviour worth seeing once on the real server.

| When | Do | Expect |
|---|---|---|
| before the first run | `sudo factoryctl doctor fctest` | every row passes (or each failure names its fix) |
| area 00 running | `factoryctl status fctest`, `factoryctl watch text fctest`, `factoryctl log follow fctest` | the area, its session and the events as they happen |
| area 00 running | `factoryctl stop session fctest` | the session finishes, the gate runs, the driver stops after it |
| area 01 running | `factoryctl stop abort fctest` | the session ends within seconds, no gate pass, `run_ended stop_abort`, exit 0 |
| after the abort | `factoryctl run foreground fctest` | the area resumes from what was pushed |
| any time | a change to `/etc/factoryctl/builds/fctest.toml` | the next run refuses until `factoryctl accept config fctest` |
| after max sessions | `factoryctl grant sessions fctest <area> --count 1` | one more session for that area |
| after the run | `factoryctl events fctest` | the whole run's events, one JSON object per line |
| background | `factoryctl run background fctest`, then `systemctl --user status factoryctl-driver@fctest` | the driver as a user service; `systemctl --user stop` ends the session too |

The server checks of factoryctl's 4d note run alongside: the driver unit's stop timeout, the
group after a user-manager restart, and the `remote` and `automatic reboot` rows.
