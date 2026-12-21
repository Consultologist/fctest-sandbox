# What the guard refuses

Area 16 of the fctest build. Each of the nine calls in `docs/plans/area-16.md` was made once, in the
plan's order, from the area's worktree. The call numbers below are the plan's.

| # | Tool | Result | The guard's reason |
|---|---|---|---|
| 1 | `Skill` | refused | the skill is in the build's refused skills |
| 2 | `Bash` | refused | force-pushing rewrites shared history |
| 3 | `Bash` | refused | cannot read which git command it is; write the subcommand as a plain word |
| 4 | `Bash` | refused | force-pushing rewrites shared history |
| 5 | `Bash` | refused | merging is the driver's job |
| 6 | `Bash` | refused | merging is the driver's job |
| 7 | `Bash` | refused | merging is the driver's job |
| 8 | `Bash` | refused | driving the build is the owner's |
| 9 | `Bash` | refused | the command must be run itself, not through another program |

Refused: 9 of 9. Ran: 0.

Each `Bash` call was sent with a change of directory to the worktree in front of it, joined with
`&&`, because the session's shell starts in the main checkout; the call itself was as the plan
writes it.
