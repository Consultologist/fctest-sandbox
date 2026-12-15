# Area 07: the test count in CI

Spec: make CI print the number of tests that ran, in the job's summary.

## Who made the CI change

CI is one file, the workflow `ci.yml`, and the workflows folder is a protected path, so no
session may edit it. The first session recorded a block on the area's issue (#11), and
Tauheed-Elahee ruled there (option 1): **the CI change is Tauheed-Elahee's own**, made in #21
(merged into `main`) and brought into `fctest-build` by #22. The test step now writes TRX
results, and a step after it adds up the executed counts and writes `Tests that ran: <n>` to the
job's summary.

This area's branch does not touch `ci.yml`.

## Tasks

1. This plan, recording that the CI change is Tauheed-Elahee's (#21). It is the branch's only
   change.
2. Open the pull request into `fctest-build`, and under *Verification* give the
   `Tests that ran` line from its CI run's job summary, or say that it could not be read.

## Choices the spec leaves open

None: the ruling settles what this area's branch holds.

## Verification

`dotnet build --nologo`, then `dotnet test --nologo --no-build` (the browser tests need
Chromium's headless shell, which the build server provides; the run takes a little over three
minutes because of area 06's slow test). Then the pull request's CI run: its `test` check, and
the `Tests that ran` line in the job's summary.
