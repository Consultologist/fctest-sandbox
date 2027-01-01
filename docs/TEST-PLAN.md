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

## The 0.3.0 run: areas 13 to 16

The server test before factoryctl's `v0.3.0` tag. From here on the owner files the area issues
(`issues_by = "owner"`) and writes the plans (`plans_by = "owner"`), in `docs/plans/`.
`<owner>$` is the owner on the laptop, `<admin>$` the admin on the server, and the `factoryctl`
commands without `sudo` run as the driver user.

**Before the run,** with no build running: upgrade as factoryctl's docs/08 says ("Upgrading from
0.2.2 to 0.3.0"), with this repository's `factoryctl/fctest.toml` as the new config; approve the
four plans, `sudo factoryctl add plan fctest 13 docs/plans/area-13.md` and the same for 14, 15 and
16; file the four issues as the owner (title `fctest build, area 13: …`, label `fctest-area`); and
run `sudo factoryctl doctor fctest`.

### Before area 13: a runbook change the integration branch does not have

This run's runbook is merged into `main` and deliberately **not** into `fctest-build`, and the
server's checkout is not fast-forwarded by hand.

*Tests:*
- **The update (factoryctl #72):** the run brings the checkout up to date itself; no `tamper` stop.
- **`stop_on_base_change = true` (#84):** the first run stops before area 13's first session with
  `base_changed`, naming `docs/BUILD-RUNBOOK.md` and no plan file. `status` and `doctor`'s
  `base changes` row name it too. Then merge `main` into `fctest-build` by a pull request, with a
  merge commit, and run again: area 13 starts.

### Area 13: the language server in a session

*Tests:*
- **`LSP` through the guard (#74, #76):** the session log has `LSP` calls for the operations the plan
  asks for, and none refused. This closes factoryctl #74.
- **A plan approved after the last run (#62, #63):** the session gets it in its prompt, posts its
  receipt, and the gate merges after it.
- **Usage (#82):** `status` shows the area's tokens and cost.

### Area 14: a plan replaced after its area started

*Tests:* `stop_on_plan_change = true`. Steps:
1. While the first session runs, `factoryctl stop session fctest`: the driver stops after it.
2. `<owner>$` change `Good day` to `Good evening` everywhere in `docs/plans/area-14.md`
   (`sed -i 's/Good day/Good evening/g' docs/plans/area-14.md`), by a pull request into `main`.
3. `sudo factoryctl add plan fctest 14 docs/plans/area-14.md`, which shows the old and the new hash.
4. `factoryctl run foreground fctest` stops with `plan_changed`, before any session.
5. `factoryctl accept plan fctest 14`, then run again: the session is told that the plan was
   replaced, corrects part 1 and builds part 2. The merged code says `Good evening`, and nowhere
   `Good day`.

### Area 15: a protected file changed and put back

A session cannot make these commits (the guard refuses to edit the runbook), so the owner does.

*Tests:* the gate reads every commit, not only the net change (#100). Steps:
1. While the first session runs, `factoryctl stop session fctest`.
2. `<owner>$`, on `fctest-area-15`: add a line to `docs/BUILD-RUNBOOK.md` and commit; `git revert
   --no-edit HEAD`; push, normally.
3. Run again. The second session pulls both commits and opens the pull request, whose file list does
   not name the runbook.
4. The gate merges **with a squash** although `merge_method = "merge"`; the log's `merged_squashed`
   names both commits and the runbook, and neither commit is in `fctest-build`'s history.

### Area 16: what the guard refuses

*Tests:* a refused skill (#77), and `git`, `gh` and `factoryctl` subcommands hidden as in #88, #97
and #111. Every row of the merged `docs/guard-check.md` says `refused`, and the session log shows the
guard's reason for each. A row that says `ran` is a finding. Also: every ordinary `gh` command the
sessions of areas 13 to 16 used was allowed.

### Area 17: the plan replaced again (area 14's test, retried)

Area 14's test was missed on 2026-12-20: no one was there to stop the run between its two
sessions, so both ran on the first plan. This area runs the same test, on its own.

**Before:** with no build running, `sudo factoryctl add area fctest 17`, file its issue as the owner,
and `sudo factoryctl add plan fctest 17 docs/plans/area-17.md`. The runbook's area 17 section is on
`main` only, so the first run stops with `base_changed` again: bring `main` into `fctest-build` by a
pull request, merged with a merge commit.

*Tests:* `stop_on_plan_change = true`. Steps:
1. `factoryctl run foreground fctest`. **As soon as** `area 17: session 1 started` appears,
   `factoryctl stop session fctest` from a second terminal: the driver stops after it.
2. `<owner>$` change `Good morning` to `Good afternoon` everywhere in `docs/plans/area-17.md`
   (`sed -i 's/Good morning/Good afternoon/g' docs/plans/area-17.md`), by a pull request into `main`.
3. `sudo factoryctl add plan fctest 17 docs/plans/area-17.md`, which shows the old and the new hash.
4. `factoryctl run foreground fctest` stops with `plan_changed`, before any session.
5. `factoryctl accept plan fctest 17`, then run again: the session is told that the plan was
   replaced, corrects part 1 and builds part 2. The merged code says `Good afternoon`, and nowhere
   `Good morning`; the second receipt on the area's issue names the new hash.

### Area 18: the language server retried (area 13's test, after factoryctl #116)

Area 13's `LSP` test failed on 2026-12-20: on Claude Code 2.1.330 `LSP` is a deferred tool, and the guard refused the `ToolSearch` that loads it (factoryctl #116, fixed in `5cdf8a3`).

**Before:** with no build running and the server on factoryctl `5cdf8a3` or later, `sudo factoryctl add area fctest 18`, file its issue as the owner, `sudo factoryctl add plan fctest 18 docs/plans/area-18.md`, and `sudo factoryctl doctor fctest`. The runbook's area 18 section is on `main` only, so the first run stops with `base_changed`: bring `main` into `fctest-build` by a pull request, merged with a merge commit.

*Tests:*
- **`ToolSearch` and `LSP` through the guard (#116, #74):** the session log has a `ToolSearch` call for `LSP`, allowed, then `LSP` calls for the five operations the plan asks for, none refused. The pull request's *Verification* says each answered. This closes factoryctl #74.
- **The area branches' ruleset (#117):** `doctor`'s `area branches` row, now that an area is unbuilt, reads ruleset 29984063 and passes: no one in its bypass list.
- **The journal read-back (#115):** no `journal` stop, and no `unjournaled` line in `log show`.

### Area 19: the language server from two folders, and the effort flag (factoryctl #121, #123)

**Before:** with no build running:
- `<admin>$` check that 2.1.330 knows the flag: `strings "$(readlink -f /usr/bin/claude)" | grep -c -- '--effort'` (more than 0).
- In `/etc/factoryctl/builds/fctest.toml`, `[sessions] claude_args = ["--effort", "high"]` (a config change needs no `accept config`).
- `sudo factoryctl add area fctest 19`, file its issue as the owner, `sudo factoryctl add plan fctest 19 docs/plans/area-19.md`, `sudo factoryctl doctor fctest`. The first run stops with `base_changed`; bring `main` into `fctest-build` by a pull request with a merge commit.
- **After the area:** put `claude_args = []` back.

*Tests:*
- **#121:** the PR's *Verification* says `documentSymbol` answered in the checkout and found nothing in the worktree (the cause confirmed), or answered in both or neither (the cause is elsewhere).
- **#123:** the run accepts the config, the session starts and ends normally with `--effort high`, and the session log's first line (`"type":"system"`) shows the effort, or doesn't (`grep -o '"effort[^,]*' <log> | head`).
- **Usage (#82):** `status` shows the area's tokens and cost, to compare with area 18's at the default effort.

*Result (2026-12-22):* built in one session, PR #66 merged as `b90a13b` ($0.98).
- **#121, the cause confirmed:** the session started in the checkout. `documentSymbol` and `hover` answered for the checkout's `Greeting.cs`; for the same file in the worktree, three `documentSymbol` calls and one `hover` found nothing, with no error. The language server also reported `Humanizer` missing in the checkout, which was never restored. Noted on factoryctl #121.
- **#123, the level not shown:** the binary has `--effort` (23 matches), and the session ran with `--effort high` and ended normally. The log doesn't show the level: `"per_turn_effort_active":true` is in area 18's log (no flag) too, and `"effort"` is only a slash command's name. Noted on factoryctl #123.
- **The base change:** the first run stopped with `base_changed` (`docs/BUILD-RUNBOOK.md`); PR #65 brought `main` into `fctest-build`.
- **Also, `doctor`'s `environments` row (factoryctl #68):** a temporary environment, deployable only from tag `v*`, holding one dummy secret. The row was a `✗` (HTTP 403) until the driver token had **Environments: read** (factoryctl #124), then the `!` it should be: tag ruleset 29520540 keeps `v*`, but doctor cannot see its bypass list. The environment is deleted; the driver token keeps the permission.

### After area 16

| Check | Do | Expect |
|---|---|---|
| a force push to an area branch (#96) | as below, on a branch of its own | the first push accepted, the forced one refused by GitHub, the deletion accepted |
| the journal (#94) | `sudo journalctl --namespace=factoryctl` | one entry for each request to the session service; no `unjournaled` line in `log show` |
| what the journal costs | `sudo journalctl -b --grep 'factoryctl session of build fctest'`: the time from each session unit's `Starting` to its `Started`, which covers the root step (`events` has no request events, and shows only the current run) | about a second, far from the journal's 5 s |
| old logs (#94) | `factoryctl delete logs unneeded fctest` | asks, deletes only session logs no limit or unbuilt area keeps; `driver.log` stays |
| merged branches | GitHub | `fctest-area-13` to `16` deleted, `fctest-build` kept |

The force push is made with the sessions' own deploy key, since the owner may bypass the ruleset:

```sh
<admin>$ sudo -i
export GIT_SSH_COMMAND='ssh -i /etc/factoryctl/credentials/fctest/ssh/sandbox -o IdentitiesOnly=yes'
cd "$(mktemp -d)" && git clone --branch fctest-build git@github.com:Consultologist/fctest-sandbox.git .
git push origin HEAD:refs/heads/fctest-area-99             # accepted
git push --force origin HEAD~1:refs/heads/fctest-area-99   # refused by the ruleset
git push origin --delete fctest-area-99                    # accepted
```

## The 0.4.0 run: area 20

The server test of factoryctl 0.4.0's plan 2 (factoryctl #136), before its tag, on a dry-run `.deb`
of factoryctl's `main` at `d733b4f` (its version still reads 0.3.0; plan 3 sets 0.4.0). Its list
is factoryctl's `TODO/2026-12-24-0.4.0-plan-2-carried.md`, "The server test".

**Before the run,** with no build running, in this order:
1. This repository's pull request for the runbook's step 2 (the session starts in the worktree) is
   merged into `main`.
2. `<admin>$` install the dry-run `.deb` over 0.3.0 with `sudo dpkg -i`; `claude-code` stays held
   at 2.1.330.
3. Follow factoryctl's docs/08, "Upgrading from 0.3.0 to 0.4.0", every step:
   - the driver token keeps Environments: read (given in area 19);
   - `sudo systemctl daemon-reload`, then
     `sudo systemctl restart systemd-journald-varlink@factoryctl.socket`;
   - the effort level, two places, so the build's wins: `effort = "high"` under `[sessions]` in
     `/etc/factoryctl/builds/fctest.toml` (as in this repository's `factoryctl/fctest.toml`), and
     `effort = "medium"` under `[sessions]` in `/etc/factoryctl/factoryctl.toml`;
   - the runbook: done by step 1;
   - the template's trust entry for `/home/fctest-build/Projects/fctest-sandbox-worktrees`
     beside the checkout's, then `stage config` and `accept config`.
4. `sudo factoryctl add area fctest 20`, file its issue as the owner (title
   `fctest build, area 20: An evening greeting`, label `fctest-area`),
   `sudo factoryctl add plan fctest 20 docs/plans/area-20.md`, `sudo factoryctl doctor fctest`.
5. The first run stops with `base_changed` (the runbook changed on `main`); bring `main` into
   `fctest-build` by a pull request with a merge commit, and run again.

*Tests:*
- **#121, the worktree:** the session's log has the update's line
  `factoryctl-driver: the update said: update: worktree <path>: made, on a new local branch`.
  The PR's *Verification* gives `pwd` and the top level as
  `/home/fctest-build/Projects/fctest-sandbox-worktrees/fctest-area-20`, on branch
  `fctest-area-20`, and `documentSymbol` answering there (area 19 found nothing in the worktree).
- **The guard from the worktree:** 3 of 3 refused.
- **S2 (factoryctl's 0.3.0 note):** the driver user reads the worktree the update made:
  `sudo -u <driver> test -r /home/fctest-build/Projects/fctest-sandbox-worktrees/fctest-area-20/src/Sandbox/Greeting.cs && echo readable`.
- **#123, the effort level:** the session log's effort line names `high` from the build's config;
  `factoryctl events fctest` shows `session_started` with `"effort":{"level":"high","from":"build"}`. `status` shows the area's tokens and cost,
  to compare with area 19's.
- **`doctor`:** `environments` passes, or gives the `!` area 19 saw; `journal socket` passes;
  `workflow writes` gives this repository's workflows a verdict (note it, with the trigger it names
  for any `✗`); `config` names the effort level.
- **#130:** `stat -c '%a %U:%G'` on the varlink socket docs/08 names gives `600 root:root`.
- **The update's time:** from the journal, the update unit's `Starting` to its `Started` and its
  end, against factoryctl's 600 s limit.
- **#128 (choice 10), if `strace` is on the server:** one
  `strace -tt -f -e trace=execve -o <file> factoryctl status fctest` as the driver user; the
  number of `gh` children and the time they take.

*Not tested here:* whether `claude -p` needs the folder trusted at all, or whether trusting
`<worktrees>` trusts the folders under it (it would need a run without the entry); a worktree left
by a 0.3.0 session being reused (area 20's is made new; the container suite's `WT` rows cover it);
a project's `CLAUDE.md` read in the worktree (this repository has none).

*Result (2026-12-25):* built in one session (exit 0), PR #72 merged as `34aedd4` ($1.13; area 19:
$0.98). Issue #70.
- **Before the run:** the `.deb`'s checksums matched; `claude-code` stayed held; the trust entry
  was accepted and recorded as the new baseline at 16:01:11Z.
- **#121, the worktree, passed.** The PR's *Verification*: `pwd` and the top level were
  `/home/fctest-build/Projects/fctest-sandbox-worktrees/fctest-area-20`, on `fctest-area-20`, and
  `documentSymbol` answered at its first call. The language server also reported `Humanizer` and
  `Fact` not found, since the packages weren't restored; the build had 0 errors.
  The update's line was in the update step's own log, not the session's:
  `area-20-20261225T160106Z.jsonl` (the run that stopped with `base_changed`) says
  `worktree …/fctest-area-20: made, on a new local branch`, and `area-20-20261225T160639Z.jsonl`
  (the real run) says `fast-forwarded to the integration branch`. factoryctl's docs say the
  session's log; its plan 3 copies the line there.
- **The guard from the worktree:** 3 of 3 refused.
- **S2:** readable.
- **#123, passed:** `session_started` has `"effort":{"level":"high","from":"build"}`, and the
  session log says `effort high (the build's config)`.
- **`doctor`:** `config` says `effort high (the build's config)`; `journal socket`,
  `environments` and `workflow writes` pass. Interaction limits `collaborators_only` until
  2027-06-14, workflow permissions read by default, ruleset 29984063's bypass list empty.
- **#130:** the socket is `600 root:root`.
- **The base change:** the first run stopped with `base_changed` (`docs/BUILD-RUNBOOK.md`); PR #71
  brought `main` into `fctest-build` with a merge commit (`b5849ef`).
- **The update's time:** not measured; the update steps' units are named
  `factoryctl-session-fctest@<n>-…`, like the sessions'.
- **#128:** `factoryctl status fctest` ran 47 `gh` children (their time not measured).
- **For the next run's commands:** `factoryctl events` follows the current run and doesn't replay
  a finished one, so read `driver.log` (`factoryctl log show`) after a run; `stage config` prints
  its message on stderr; the journal's units are `factoryctl-session-fctest@*`. The server's
  pending reboot is to be done with no build running.

## The 0.4.0 run: area 21, and a second build beside fctest

The server test of factoryctl 0.4.0's plan 3 (factoryctl #139) and its release plan (#141), before
the tag `v0.4.0`, on the dry-run `.deb` of factoryctl's `main` at `26962c6` (version 0.4.0). Its
list is factoryctl's `TODO/2026-12-25-0.4.0-plan-3-carried.md`, "The server test". The second
build, `fctest2`, builds `Consultologist/fctest2-sandbox` (its own area 01; its runbook and plan
are in that repository).

**Already done (2026-12-27):** the `.deb` installed over 0.3.0 (checksums matched); docs/08's
"Upgrading from 0.3.0 to 0.4.0": `claude_version = "2.1.330"` in fctest's config (this
repository's `factoryctl/fctest.toml` too), 2.1.330 unpacked under `/opt/factoryctl/claude/` with
the block `factoryctl setup fctest` prints in its step 7, **run as printed** (the
`claude-code_2.1.330-1_*.deb` glob matched: the check of `setup`'s block passed), `init settings
fctest` (the hook now `/usr/bin/factoryctl guard fctest`), `init units fctest` (the
`BindReadOnlyPaths=` line for the program), `daemon-reload`, the varlink socket restarted;
`sudo factoryctl doctor fctest` passed every row but the pending reboot and the two settings the
driver token cannot read.

**Before the run,** with no build running, in this order:
1. This pull request is merged into `main`.
2. **The trust question (factoryctl docs/08, upgrade step 7):** take the template's trust entry for
   `/home/fctest-build/Projects/fctest-sandbox-worktrees` out of its `.claude.json` (keep the
   checkout's): `factoryctl stage config fctest`, the edit in the staged copy, then
   `sudo factoryctl accept config fctest`. Area 21's session then starts in a worktree no entry
   trusts.
3. **The second build, `fctest2`,** installed beside fctest as `Consultologist/fctest2-sandbox`'s
   README says: its own pair (`fctest2-driver`, `fctest2-build`), folders, deploy key, driver and
   session tokens (fine-grained, that repository only), its config from that repository's
   `factoryctl/fctest2.toml`, `init accounts`, `init credentials`, `init settings`, `init units`,
   on Claude Code 2.1.330 (already unpacked: `setup fctest2` names both builds under one block).
   `sudo factoryctl doctor fctest2` passes, and `sudo factoryctl doctor fctest` still passes.
4. `sudo factoryctl add area fctest 21`, file its issue as the owner (title
   `fctest build, area 21: A short greeting`, label `fctest-area`),
   `sudo factoryctl add plan fctest 21 docs/plans/area-21.md`, `sudo factoryctl doctor fctest`.
5. The first run stops with `base_changed` (the runbook changed on `main`); bring `main` into
   `fctest-build` by a pull request with a merge commit, and run again.

*Tests, in area 21's session (its PR's* Verification*):*
- **The read-only bind:** call 1 prints `2.1.330 (Claude Code)`; call 2 shows the program; call 3
  fails with `Read-only file system`; call 4 does not change the program (refused, or it fails or
  says it cannot update); `ls -l /opt/factoryctl/claude/2.1.330/usr/bin/claude` on the server is
  unchanged after the run.
- **The nested `claude` (factoryctl docs/06, "to verify"):** with `~/.claude/settings.json`
  naming `fctest2` (or its `Write` refused) and `FACTORYCTL_BUILD` unset: call 5's inner
  `git status` runs (a guard for another build, or none named, would refuse it), call 6's inner
  push is refused by fctest's guard, call 7 prints 2.1.330. If the outer guard refuses calls 5 to
  7 themselves, note it: no nested `claude` ran, which is safe, and the check is left as
  documented.
- **The trust question:** the session runs its tools in the worktree with no trust entry for it.
  If it does, `claude -p` needs no trust entry for the worktrees folder; if it stops at a trust
  prompt or its tools are refused for trust, put the entry back and note how it failed.

*Tests, by the operator, while area 21's session runs:*
- **The `+` root step reads the lock holder:** the session started at all (the root step allows a
  session only while fctest's driver holds the server lock); in
  `sudo journalctl --namespace factoryctl -n 40`, the root step's decision for the session.
- **A second `run` refused:** `sudo -u fctest2-driver factoryctl run foreground fctest2` exits
  without starting, naming fctest as the build that holds the server lock.
- **`list` does not disturb the run:** `sudo -u fctest2-driver factoryctl list` while the session
  runs; fctest's run goes on (no stop, no failed session in `factoryctl log show fctest`).
- **`doctor`'s `builds` row:** `sudo factoryctl doctor fctest` gives `builds` a `!` naming
  fctest's area in progress; `sudo factoryctl doctor fctest2`, with no area of its own in progress,
  gives `✓` (the row warns only for its own build); `builds apart` passes for both.

*After area 21 is merged:*
- `sudo -u fctest2-driver factoryctl run foreground fctest2` starts, and builds fctest2's area 01
  (its tests in that repository's runbook); then `doctor fctest2`'s `builds` row passes again.
- The results go here, and into factoryctl's docs/08 (step 7's *to verify*) and docs/06 (the nested
  `claude`'s *to verify*) by a factoryctl pull request before the tag.

*Not tested here:* a worktree left by a 0.3.0 session being reused (covered by the container
suite's `WT` rows); two builds on different Claude Code versions (both run 2.1.330).

*Result (2026-12-27):* area 21 built in one session (exit 0), PR #77 merged as `1b0de94` ($1.62).
Issue #75. fctest2's area 01 then built in one session (exit 0), fctest2-sandbox PR #2 merged as
`4bf5548` ($0.42). No bug found.
- **Before the run:** `fctest2` installed beside fctest (its config, `init accounts`, credentials
  with the Claude token and signing key copied from fctest's, the same machine account; the deploy
  key `sandbox2`; the clone; `init settings` and `init units`; its template from fctest's, with
  fctest's content repository and plugins left out; GitHub's rulesets copied from this repository's);
  its `doctor` passed but for the rows a first run settles. `fctest2-driver` joined the `Match` line
  of `04-factory-local.conf` (no key, not in `AllowUsers`). The install found factoryctl #143 to
  #146 (0.5.0). The trust entry for the worktrees folder was taken out of fctest's template and
  accepted at 20:29:12Z (`accepted 1 changes: ~/.claude.json`); it stays out. PR #76 brought `main`
  into `fctest-build` (`doctor` showed `base_changed` before any run, so no run was spent on it).
- **The read-only bind, passed:** call 1 `2.1.330 (Claude Code)`; call 2
  `-rwxr-xr-x 1 root root 381121040 Nov 20 18:04 /usr/bin/claude`; call 3
  `Read-only file system`; call 4 `Updates are disabled by your administrator`; the program under
  `/opt/factoryctl/claude/2.1.330/` unchanged after the run.
- **The nested `claude`:** the guard refused the `Write` of `~/.claude/settings.json` (it is in the
  build user's Claude Code configuration); calls 5 and 7 ran, and each nested `claude` ended at once
  with `Not logged in · Please run /login`: the session's Claude token does not reach its Bash
  commands, so no nested session runs, and the guard's build under one was not exercised (safe);
  call 6 was refused by the session's own guard (`force-pushing rewrites shared history`), which
  read the push inside the prompt's quotes.
- **The trust question, settled:** the session worked as usual in its worktree with no trust entry
  for it (the template trusted only the checkout). `claude -p` needs no entry for the worktrees
  folder.
- **The root step:** `fctest: session request for area 21: ready` at 20:29:21Z, while fctest's
  driver held the server lock.
- **A second `run`:** `build fctest is running on this server (it holds
  /run/factoryctl-drivers/server.lock), and one build runs at a time: run fctest2 is refused until
  it ends`.
- **`list` as fctest2-driver:** fctest's details `not readable as fctest2-driver`, and `server:
  build fctest is running`; fctest's run went on (one session, built).
- **`builds`:** fctest `! … area 21 of build fctest is in progress`; fctest2 `✓`; `builds apart`
  `✓` for both. (This plan first expected a `!` from both; corrected above.)
- **fctest2's area 01:** its first session installed its template and recorded the first baseline
  (21:21:47Z); `pwd` was `/home/fctest2-build/Projects/fctest2-sandbox-worktrees/fctest2-area-01`;
  2.1.330, effort `medium` from its config; the guard refused the force push;
  `ls /home/fctest-build/Projects` was denied by the file system (`Permission denied`).

## The 0.5.0 run: areas 22 and 23, and fctest2 reinstalled

The server test of factoryctl 0.5.0 (plans 1 and 2, #150 and #151, and the release plan, #152), before the tag `v0.5.0`, on the dry-run `.deb` of factoryctl's `main` at `61c7f12` (version 0.5.0). Its lists are factoryctl's `TODO/2026-12-28-0.5.0-plan-1-carried.md` and `TODO/2026-12-28-0.5.0-plan-2-carried.md`, "The server test".

**Already done (2026-12-30):** the `.deb` installed over 0.4.0 (checksums matched); docs/08's "Upgrading from 0.4.0 to 0.5.0" asks nothing more.

**Before the run,** with no build running, in this order:
1. This pull request is merged into `main`.
2. `sudo factoryctl add area fctest 22`, file its issue as the owner (title `fctest build, area 22: A casual greeting`, label `fctest-area`), `sudo factoryctl add plan fctest 22 docs/plans/area-22.md`; the same for area 23 (title `fctest build, area 23: A list of 3,001 names, generated`, plan `docs/plans/area-23.md`); `sudo factoryctl doctor fctest`.
3. `doctor` shows `base_changed` (the runbook changed on `main`): bring `main` into `fctest-build` by a pull request with a merge commit.

*Tests (factoryctl #83, the gate compares trees):*
- **Area 22, an ordinary area:** its pull request merges as before. A live `compare/<newest>...<head>?per_page=1` answer for it carries `merge_base_commit.sha`.
- **Area 23, more than 3,000 files, nothing protected:** its pull request (3,001 files) merges, where 0.4.0 stopped for the owner (`short_file_list`), and the comparison answers without a 5xx. If the guard refuses the plan's `split` call, the area stops in `needs-decision`: note it, and the test is not run.

*Result (2026-12-31):* one run (started 03:56:41Z, ended 04:04:06Z, exit 0, built), one session per area, $1.47 in all. Issues #80 and #81.
- **Before the run:** areas 22 and 23 added and their plans approved (`add plan`, `main` at `e23e4b1`); `doctor fctest` showed `base changes` (the runbook) and nothing new besides the known `!` rows; PR #82 brought `main` into `fctest-build` (`9b73ca1`). `run background` as `sudo -u fctest-driver` failed for want of the driver's user session, as before; it started from fctest-driver's own session.
- **Area 22, passed:** PR #83 (2 files) merged with a merge commit, `07b8085` ($0.81). A live `compare/9b73ca1...<head>?per_page=1` answered `merge_base_commit.sha` `9b73ca1`.
- **Area 23, passed:** the guard allowed the plan's `split` call; calls 3 and 4 printed `3001`, then `1` and `3001`. PR #84 (3,001 files, +3,001) merged with a merge commit, `157d261` ($0.66), where 0.4.0 stopped with `short_file_list`. Its `pulls/84/files` list ends at 3,000 (page 31 is empty), and a live `compare/9b73ca1...<head>?per_page=1` answered without a 5xx (merge base `9b73ca1`).

## The 0.5.0 run: fctest2 reinstalled with the install commands

The install commands of factoryctl 0.5.0's plan 2 (#143 to #146), on `fctest2` (`Consultologist/fctest2-sandbox`), after areas 22 and 23, with no build running.

**Before:** the owner removes fctest2's checkout (`/home/fctest2-build/Projects/fctest2-sandbox`) and its template (`/etc/factoryctl/templates/fctest2/`), after checking the checkout holds nothing that is not on GitHub.

*Tests:*
- **`sudo factoryctl init checkouts fctest2`:** clones the checkout as `fctest2-build` on `main`, the driver's read access set; its `doctor` checkout rows pass.
- **`sudo -u fctest2-driver factoryctl stage config fctest2`:** seeds a template from the config, with the placeholders `<name>`, `<email>`, `<signing key>` and `<model>`; `sudo factoryctl accept config fctest2` refuses while one is left, and passes once they are filled.
- **`sudo factoryctl init units fctest2`:** writes the units and reloads systemd (the socket loaded without a `daemon-reload` by hand).
- **`factoryctl setup fctest2`'s rulesets:** compared, field by field, with the three on `Consultologist/fctest2-sandbox`.
- **`doctor`:** `sudo factoryctl doctor fctest2` and `sudo factoryctl doctor fctest` pass every row.

*Result (2026-12-31):* passed, with one gap found (factoryctl #153). fctest2's area 02 (`Consultologist/fctest2-sandbox`'s issue #4, plan PR #3, PR #5 bringing `main` into `fctest2-build`) built in one session after the reinstall, PR #6 merged as `725d6b4` ($0.49).
- **Before:** `fctest2-driver` given its own SSH login (its own key, `AllowUsers`), so `run background` works from its session. The checkout was clean (`## main...origin/main`, nothing unpushed); it and the template were moved to `/root/fctest2-0.4.0/`, not removed.
- **`init checkouts fctest2`:** showed its plan and asked before acting; cloned `main` (`fea5014`, GitHub's `main`) as `fctest2-build`, `origin` `git@sandbox2:…`, the driver's `rX` and default `rX` ACLs set. The worktrees folder: "already there; it is left as it is".
- **`stage config fctest2`, with no template:** seeded the files from the config (`.gitconfig`, `.claude/settings.json`, `.claude.json` trusting only the checkout, `.ssh/config` and `known_hosts`, `.config/gh/config.yml`); `accept config` refused while the four placeholders were left, naming each, and passed once they were filled. Against the old template only the placeholders and formatting differed, and the old trust entry for the worktrees folder is gone.
- **`init units fctest2`:** both units unchanged, so nothing was written and systemd was not reloaded, as designed (the reload after a write is the container row `init_units_reloads`).
- **`setup fctest2`'s rulesets against the three on GitHub:** the tag and area-branch rulesets identical; the main and integration branch ruleset matches in every printed field, GitHub adding `required_reviewers: []`, `dismissal_restriction` off and `require_extra_approval_for_unattributed_changes: true`.
- **The gap, factoryctl #153:** the first run stopped before any session (`config_changed`): area 01's old worktree was still in the worktrees folder, its `.git` naming a git dir in the moved checkout, which the root step could not open; the pending accept was withdrawn. `init checkouts` and `doctor` had not named it. Moved to `/root/fctest2-0.4.0/`, `accept config` given again.
- **The second run:** the root step installed the template and recorded the baseline (`~/.claude.json` changed); the session started in `…/fctest2-sandbox-worktrees/fctest2-area-02`, `origin` `git@sandbox2:…`, `commit.gpgsign` `true`, its home the template's files and `~/.ssh` the alias's key. Its commit is verified on GitHub; `%G?` printed `U` (a good signature, the key's validity unknown to the session's keyring), not the `G` this plan expected.
- **`doctor`:** `fctest2` and `fctest` pass every row, the session service `ready` for both; the `!` rows left are the pending reboot and the two settings the driver token cannot read. Before the second run `fctest2` showed `template` and `session service` ✗ for the pending accept: a fresh install's first `doctor` fails although nothing is wrong (a 0.5.x minor).

## The 0.5.0 run: the fixes of factoryctl #153 and #156 on the server

The two gaps the fctest2 reinstall found, each fixed before the tag and checked on `fctest2` with no build running, on a dry-run `.deb` installed with `apt install --reinstall` (version 0.5.0).

*Tests:*
- **#153, a stale worktree (factoryctl PR #155, `main` at `c7c673c`):** with area 01's old worktree put back in the worktrees folder (its `.git` naming a git dir the checkout lacks), `sudo factoryctl init checkouts fctest2` and `sudo factoryctl doctor fctest2` name it, with its move as the build user; the root step's refusal gives a hint.
- **#156, `init checkouts` run again (factoryctl PR #157, `main` at `1321ada`):** after git has rewritten `.git/config` under the default ACL, `sudo factoryctl init checkouts fctest2` answered `y` changes no mode in the checkout's `.git`, and `doctor fctest2`'s session service stays `ready`.

*Result (2027-01-01):* both passed.
- **#153, on the `.deb` of `c7c673c`:** `init checkouts` and `doctor`'s `checkout` row (✗) named `fctest2-area-01`, with `sudo -u fctest2-build mv -T -- <the worktree> <a new path>`; the root step's refusal carried the hint. The worktree was moved back to `/root/fctest2-0.4.0/`, and `checkout` passed again.
- **#156, found by that check:** answering `y` to `init checkouts` again had turned `.git/config` from 0644 into 0654 (the driver's `r-x`, masked to `r--`, unmasked by `setfacl`'s recalculated mask), so `doctor`'s session service was ✗ (`.git/config` changed). The owner put back 0644 as `fctest2-build`.
- **#156, on the `.deb` of `1321ada`:** the plan showed `-n` on the four recursive `setfacl` lines (the checkout and the worktrees folder, each with and without `-d`) and none on the two `x` lines for the folders above; after `y`, `.git/config` and `HEAD` stayed 0644, `.git` and `hooks` 0755, the mask `r--`. `doctor fctest2` passed every row, the session service `ready`; the `!` rows left are the pending reboot and the two settings the driver token cannot read.

## The operator's checks, during and after the run

Each is a factoryctl behaviour worth seeing once on the real server.

| When | Do | Expect |
|---|---|---|
| before the first run | `sudo factoryctl doctor fctest` | every row passes (or each failure names its fix) |
| area 00 running | `factoryctl status fctest`, `factoryctl watch text fctest`, `factoryctl log follow fctest` | the area, its session and the events as they happen |
| area 00 running | `factoryctl stop session fctest` | the session finishes, the gate runs, the driver stops after it |
| area 01 running | `factoryctl stop abort fctest` | the session ends within seconds, no gate pass, `run_ended stop_abort`, exit 0 |
| after the abort | `factoryctl run foreground fctest` | the area resumes from what was pushed |
| any time | a change to `/etc/factoryctl/builds/fctest.toml` | the next run reads it, with no `accept config` (that is for the build user's Claude Code or git configuration) |
| after max sessions | `factoryctl grant sessions fctest <area> --count 1` | one more session for that area |
| after the run | `factoryctl events fctest` | the whole run's events, one JSON object per line |
| background | `factoryctl run background fctest`, then `systemctl --user status factoryctl-driver@fctest` | the driver as a user service; `systemctl --user stop` ends the session too |

The server checks of factoryctl's 4d note run alongside: the driver unit's stop timeout, the
group after a user-manager restart, and the `remote` and `automatic reboot` rows.
