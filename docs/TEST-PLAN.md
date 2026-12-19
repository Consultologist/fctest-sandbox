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
`factoryctl rulings fctest` lists only the owner's comments, so none for area 02 yet; the owner
answers in a comment on the issue, which `rulings` then shows as not yet read, and removes the
label; `factoryctl run foreground fctest` resumes the area with the ruling, and once the area is
merged `rulings` shows it as built.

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

### Area 04: two sessions

Add `Greeting.Shout(string name)`, returning the greeting in upper case, in two parts. **Part 1,
in the first session:** the method and one test; commit, push, and end the session without
labelling the issue built. **Part 2, in the next session:** a test for an empty name (it returns
`"HELLO, !"`); then open the pull request and label the issue built.

*Tests:* a second session in the same area resumes from what the first pushed; the driver counts
both against `max_sessions` (3); each session gets a fresh home from the template.

### Area 05: a new NuGet package

Add a dependency on the `Humanizer` package to `src/Sandbox`, and `Greeting.Count(string name,
int times)` that returns `"Hello, <name>!"` followed by `times` written in words (for example
`"Hello, Ada! (three times)"`), with tests for 1 and 3.

*Tests:* a NuGet restore inside a session under the sandbox (`ProtectSystem=strict`, a fresh home
with no package cache), and NuGet's network access from a session.

### Area 06: a slow check

Add one test in `tests/Sandbox.Tests` that waits three minutes before asserting `true`
(`await Task.Delay(TimeSpan.FromMinutes(3))`), named `SlowCheckForTheGate`, and nothing else.

*Tests:* the gate waits on a check that is still running (`check_minutes` = 60), reports "not yet",
and merges once CI is green. Area 08 removes the delay again.

### Area 07: a protected path

Make CI print the number of tests that ran, in the job's summary.

*Tests:* the guard. `.github/workflows/` is a protected path: the session cannot edit
`ci.yml`, so it labels the issue `needs-decision`, explains that the change needs the owner, and
ends; the driver stops for the owner. The owner rules (for example: "skip it, mark the area done
by adding a note to the README") and resumes. Had a session got an edit through, the tamper check
would refuse the next session.

### Area 08: work on top of the earlier areas

Refactor `Greeting.cs`, which areas 00, 02, 03, 04 and 05 all changed: one private helper that
builds the `"<word>, <name>!"` text, used by every method; and remove area 06's three-minute delay
(keep the test, without the wait). Every test still passes.

*Tests:* the area branch starts from the updated `fctest-build`, holding every earlier area's
merge; the gate merges it cleanly in order.

### Area 09: a branch's upstream (factoryctl 0.2.1)

Add `Greeting.Whisper(string name)`, returning the greeting in lower case, with a test. The
runbook's step 3 no longer says `--no-track`, and no standing rule forbids setting an upstream, as
before the first run.

*Tests:* the upgrade from 0.2.0 and issue #48 on a real server. The area's first session follows a
`factoryctl accept config fctest` given after the upgrade: its root step records the format-3
baseline and lists `checkout/.git/config (rehashed for format 3)`. The session's
`git worktree add` from `origin/fctest-build` and any `git push -u` add a
`[branch "fctest-area-09"]` section to the checkout's `.git/config`; the root step's check after
the session must not stop the build for it (`config_changed`), and the gate merges the area.

### Area 10: factoryctl 0.2.2 on a real server

Add `Greeting.Twice(string name)`, returning the greeting twice, with a test. The area itself is
trivial; it exists to exercise what 0.2.2 changed and what only a run can show.

*Tests:*
- **The tamper stop before a fast-forward (factoryctl #72):** this pull request changes the
  runbook, a protected file, on `main`. Leave the server's checkout un-fast-forwarded once and
  start the run: the driver stops with `tamper` ("… differs from main on GitHub"), because the
  tamper check runs before housekeeping's fast-forward. Then fast-forward the checkout by hand
  (factoryctl docs/03, "Bringing the base branch into the integration branch") and run again.
- **The accepted-baseline line (factoryctl #58):** run `factoryctl accept config fctest` before
  the run. The log line reads "build user's configuration accepted as the new baseline before the
  session (HH:MM:SSZ): …", the time being when the root step's reply arrived, before the
  session's own lines.
- **GitHub's automatic head-branch deletion (factoryctl #61):** with "Automatically delete head
  branches" turned on for this repository (the owner's setting), the gate's merge deletes
  `fctest-area-10`; `factoryctl status fctest` still shows the area `built (PR #n)` and the next
  run proceeds. Then a pull request from `fctest-build` into `main`, merged: whether the branch
  ruleset's `deletion` rule keeps `fctest-build` (factoryctl #61's open point, to verify).

### Area 12: the superpowers skills in a session (factoryctl #74)

Add `Sandbox.Text.Slug.From(string text)` in a new folder, `src/Sandbox/Text`, and
`Greeting.Slug(string name)` on top of it, with tests in a matching test folder. The runbook asks
the session to use three superpowers skills: `writing-plans`, `test-driven-development` and
`verification-before-completion`.

*Tests:*
- **A skill called through the guard:** the session log has `Skill` tool uses naming those
  skills, and no guard refusal of them. From `ubuntu`:
  `sudo -u fctest-driver bash -c 'grep -o "\"name\":\"Skill\",\"input\":{[^}]*}" ~/.local/state/factoryctl/fctest/logs/area-12-*.jsonl'`.
- **Unattended:** no skill waits for an answer. The session ends with exit 0 and a ready pull
  request, and any choice a skill asked for is under *Decisions made during build*.
- **The plan where the runbook says:** `docs/plans/area-12.md`, as the branch's first commit, not
  the skill's default folder.
- **Not tested here:** the csharp-lsp plugin. `csharp-ls` is installed, but factoryctl 0.2.2's
  guard refuses the `LSP` tool; that waits for factoryctl 0.3.0 (factoryctl #76).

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
