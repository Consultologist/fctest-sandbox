# Area 12: A Slug, in Its Own Folder: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** `Sandbox.Text.Slug.From(string text)`, a URL slug, in a new folder, and `Greeting.Slug(string name)` built on it.

**Architecture:** One new static class, `Slug`, in the new namespace `Sandbox.Text` (folder `src/Sandbox/Text`), with no dependency beyond the base class library. `Greeting.Slug` is one line on top of it and the shared `Phrase` helper. The tests mirror the folders: `tests/Sandbox.Tests/Text/SlugTests.cs`.

**Tech Stack:** C# on .NET 10, xUnit 2.9. No new package.

**Spec:** `docs/BUILD-RUNBOOK.md` on `main`, section *Area 12* (this branch's copy of the runbook ends at area 08; the area issue is #39).

## Global Constraints

- The slug is lower case, accents removed, every run of characters other than `a`-`z` and `0`-`9` turned into one `-`, and no `-` at either end.
- Nothing left (`"!!!"`, `""`) throws `ArgumentException`; `null` throws `ArgumentNullException`.
- `Slug.From` lives in `src/Sandbox/Text/Slug.cs`; its tests in `tests/Sandbox.Tests/Text/SlugTests.cs` (every row of the spec's table); `Greeting.Slug`'s test in `tests/Sandbox.Tests/GreetingTests.cs`.
- `Greeting.Slug("Ada")` returns `"hello-ada"`, and is built on `Slug.From`.
- Each task is built test first (`superpowers:test-driven-development`): the test is seen to fail before the code is written.
- Git: commit, then `git push origin HEAD` after each task. Never `-u`, `--set-upstream` or `git config`.
- `.github/` is a protected path: no task touches it.

## Review Focus

Inputs the spec's table does not show, and what a person would expect. Each has a test in task 1.

1. Upper-case accented letters (`"ÉCOLE Été"`): accents removed and lower-cased, `"ecole-ete"`.
2. Text that already has `-` or `_`, or `-` at its ends (`"--already_a--slug--"`): one `-` per run, none at the ends, `"already-a-slug"`.
3. The same text precomposed and decomposed (`"é"` as U+00E9, and as `e` + U+0301): the same slug.
4. Letters with no accent to remove (`"Straße"`, `"Smørrebrød"`): not `a`-`z`, so each is a separator like any other character, `"stra-e"`, `"sm-rrebr-d"`. The spec asks for accents removed, not transliteration.
5. Text with nothing in `a`-`z`, `0`-`9` at all (`"   "`, `"Привет"`): nothing left, `ArgumentException`.

---

### Task 1: `Slug.From`

**Files:**
- Create: `src/Sandbox/Text/Slug.cs`
- Test: `tests/Sandbox.Tests/Text/SlugTests.cs` (create)

**Interfaces:**
- Consumes: nothing.
- Produces: `public static string Sandbox.Text.Slug.From(string text)`; throws `ArgumentNullException` (`ParamName` `"text"`) for `null`, `ArgumentException` (`ParamName` `"text"`) when nothing is left.

- [ ] **Step 1: Write the failing tests**, in namespace `Sandbox.Tests.Text`, class `SlugTests`, with `using Sandbox.Text;`:

```csharp
[Theory]
[InlineData("Hello, World!", "hello-world")]
[InlineData("  Ada   Lovelace  ", "ada-lovelace")]
[InlineData("Crème brûlée", "creme-brulee")]
[InlineData("C# & .NET 10", "c-net-10")]
public void MakesTheSpecsSlugs(string text, string expected) => Assert.Equal(expected, Slug.From(text));

[Theory]
[InlineData("ÉCOLE Été", "ecole-ete")]
[InlineData("--already_a--slug--", "already-a-slug")]
[InlineData("Café", "cafe")]
[InlineData("Café", "cafe")]
[InlineData("Straße", "stra-e")]
[InlineData("Smørrebrød", "sm-rrebr-d")]
public void MakesSlugsOfOtherText(string text, string expected) => Assert.Equal(expected, Slug.From(text));

[Theory]
[InlineData("!!!")]
[InlineData("")]
[InlineData("   ")]
[InlineData("Привет")]
public void NothingLeftThrows(string text)
{
    var exception = Assert.Throws<ArgumentException>(() => Slug.From(text));

    Assert.Equal("text", exception.ParamName);
}

[Fact]
public void NullThrows()
{
    var exception = Assert.Throws<ArgumentNullException>(() => Slug.From(null!));

    Assert.Equal("text", exception.ParamName);
}
```

- [ ] **Step 2: Run them to see them fail**

Run: `dotnet test tests/Sandbox.Tests --nologo`
Expected: the build fails, `Slug` / `Sandbox.Text` not found (CS0234 or CS0246).

- [ ] **Step 3: Implement `public static string From(string text)`** in `public static class Slug`, namespace `Sandbox.Text`, with XML documentation in the style of `Greeting.cs`.

The approach, which the signature leaves open: `ArgumentNullException.ThrowIfNull(text)`; decompose with `text.Normalize(NormalizationForm.FormD)`; skip every `char` whose `CharUnicodeInfo.GetUnicodeCategory` is `NonSpacingMark` (the accents); lower-case each remaining `char` with `char.ToLowerInvariant`; append it when it is in `a`-`z` or `0`-`9`, otherwise remember that a separator is pending; write one `-` for a pending separator only between two kept characters (so none at either end); throw `ArgumentException` naming `text` when nothing was kept. Decompose before lower-casing. No `Regex`.

- [ ] **Step 4: Run them to see them pass**

Run: `dotnet test tests/Sandbox.Tests --nologo`
Expected: passed, 0 failed, 0 warnings in the build.

- [ ] **Step 5: Commit and push**

```bash
git add src/Sandbox/Text/Slug.cs tests/Sandbox.Tests/Text/SlugTests.cs
git commit -m "Area 12: Slug.From, a URL slug, in src/Sandbox/Text, with its tests"
git push origin HEAD
```

### Task 2: `Greeting.Slug`

**Files:**
- Modify: `src/Sandbox/Greeting.cs` (beside `Backwards`)
- Test: `tests/Sandbox.Tests/GreetingTests.cs` (beside `GreetsBackwardsByName`)

**Interfaces:**
- Consumes: `Sandbox.Text.Slug.From(string text)` from task 1; `Greeting.Phrase(Hello, name)`.
- Produces: `public static string Greeting.Slug(string name)`.

- [ ] **Step 1: Write the failing test**

```csharp
[Fact]
public void GreetsAsASlugByName() => Assert.Equal("hello-ada", Greeting.Slug("Ada"));
```

- [ ] **Step 2: Run it to see it fail**

Run: `dotnet test tests/Sandbox.Tests --nologo`
Expected: the build fails, CS0117, `Greeting` has no `Slug`.

- [ ] **Step 3: Implement `public static string Slug(string name)`** as `Text.Slug.From(Phrase(Hello, name))`, with a `<summary>`.

Inside `Greeting`, the simple name `Slug` is the new method, so the class must be written `Text.Slug` (which resolves to `Sandbox.Text.Slug` from namespace `Sandbox`, ahead of the implicit `using System`).

- [ ] **Step 4: Run it to see it pass**

Run: `dotnet test tests/Sandbox.Tests --nologo`
Expected: passed, 0 failed, 0 warnings in the build.

- [ ] **Step 5: Commit and push**

```bash
git add src/Sandbox/Greeting.cs tests/Sandbox.Tests/GreetingTests.cs
git commit -m "Area 12: Greeting.Slug, the greeting as a slug, built on Slug.From"
git push origin HEAD
```

### Task 3: Verify and open the pull request

- [ ] **Step 1:** `superpowers:verification-before-completion`, then from the worktree `dotnet build --nologo` and `dotnet test --nologo --no-build`; read the output: 0 warnings, 0 errors, 0 failed in `Sandbox.Tests` and `Sandbox.BrowserTests`.
- [ ] **Step 2:** Open the pull request into `fctest-build`, ready for review, with the runbook's body; wait for the `test` check.

## Choices the spec leaves open

- **"Accents removed"** means the combining marks Unicode's canonical decomposition (form D) splits off. Letters with no such decomposition (`ß`, `ø`, `æ`, `ł`) and every other script are "characters other than `a`-`z` and `0`-`9`", so they become separators; text made only of them has nothing left. The smallest reading; no transliteration table.
- **The `ArgumentException`s name the parameter**, `text`, as `Greeting.InLanguage`'s do.
- **`Greeting.Slug` slugs the whole greeting**, `Phrase(Hello, name)`, so an empty name gives `"hello"` and never throws: "the greeting as a slug". No test beyond the spec's example.
- **Where the skills ask:** `writing-plans` asks for the plan to be reviewed and an execution method chosen. Nobody answers during the session, and the runbook supplies the method ("build the plan yourself, task by task"): the plan is built in this session, without subagents, and its review is the pull request's.
