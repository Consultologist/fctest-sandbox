# Area 23: a list of 3,001 names, generated

Spec: `docs/BUILD-RUNBOOK.md`, area 23. This plan is Tauheed-Elahee's, approved by its hash.

The folder `data/names/` holds 3,001 files, `name-0000` to `name-3000`, each one line: the numbers 1 to 3001, one per file. Nothing else changes. The pull request changes more than 3,000 files, on purpose: it tests how factoryctl reads a pull request that large.

factoryctl makes the area's worktree before the session and starts the session in it. Never make, move or remove the worktree.

## Task 1: the files

1. Make each call below **once**, exactly as written, with the `Bash` tool, from the worktree. Never write the files one by one, and never list them: the list is too long to read.

   1. `mkdir -p data/names`
   2. `seq 1 3001 | split -l 1 -d -a 4 - data/names/name-`
   3. `ls data/names | wc -l`
   4. `cat data/names/name-0000 data/names/name-3000`

2. Call 3 prints `3001`, and call 4 prints `1` then `3001`. If either differs, or a call is refused, do not work around it: put the area's issue in `needs-decision` with what happened, and stop.
3. `git add data/names`, then `git status --short | wc -l` prints `3001`. Commit and push.
4. `dotnet build --nologo`, then `dotnet test --nologo --no-build`: 0 warnings, 0 failed (nothing in the code changes).

## Task 2: the pull request

Open it into `fctest-build` with the runbook's body. Under *Verification*, what calls 3 and 4 printed, and the number of files the pull request changes. Do not list the files.
