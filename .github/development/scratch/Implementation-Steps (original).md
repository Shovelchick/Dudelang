# Dudelang v0.1: Step-by-Step Build Guide

This guide turns [Implementation-Plan-Updated.md](Implementation-Plan-Updated.md) (the approved plan) into a sequence of work sessions you can run one after another. Every step tells you which model and effort level to use and gives you a prompt to paste.

The plan is the source of truth. If this guide and the plan ever disagree, the plan wins, and this guide should be fixed.

> **Standing rule for every session:** never read, enter, or modify anything under `.github/development/`. Every prompt below repeats it.

## How to use this guide

* **One session per row.** Start a fresh Claude Code session (or thread) for every build step and every review. Reviews must not run in the session that did the building, so the reviewer isn't anchored on the builder's reasoning.
* **Set the model and effort before you paste the prompt.** Opus 5.5 and Haiku 5.5 default to `medium` and Sonnet 5.5 defaults to `high`, so always set effort explicitly. Effort levels: `low` < `medium` < `high` < `xhigh` < `max`.
* **One branch and one PR per step.** Each build prompt creates a branch named `step-{N}-{slug}` from `development` and opens a PR back into `development`. Merge the PR before starting the next step, since every step builds on the previous one.
* **Gate on green.** A step is finished only when `dotnet build src/Dudelang.slnx` and `dotnet test src/Dudelang.slnx` both pass with zero warnings and the review has no unresolved high-severity findings.
* **ChatGPT and Gemini are optional second opinions, never code writers.** Paste their findings into a Claude Code session if you want to act on them.

## At a glance

| # | Step | Build with | Review with |
| --- | --- | --- | --- |
| 0 | Prep and optional spec second opinion | You + ChatGPT/Gemini (optional) | n/a |
| 1 | Solution scaffold | Sonnet 5.5, medium | None (build and tests are the check) |
| 2 | Diagnostics and value model | Sonnet 5.5, high | Opus 5.5, high |
| 3 | Lexer and phrase table | **Opus 5.5, high** | Opus 5.5, high (+ optional ChatGPT/Gemini edge-case hunt) |
| 4 | AST, printer and parser | **Opus 5.5, high** | Opus 5.5, high |
| 5 | Interpreter, scoping, built-ins and runner | **Opus 5.5, high** | Opus 5.5, high |
| 6 | CLI and REPL | Sonnet 5.5, high | Sonnet 5.5, medium |
| 7 | Sample programs and end-to-end tests | Sonnet 5.5, medium | Opus 5.5, medium |
| 8 | Language reference | Sonnet 5.5, medium | Opus 5.5, medium |
| 9 | XML doc comments and formatting pass | Haiku 5.5, medium | n/a |
| 10 | Full v0.1 review | Opus 5.5, xhigh | ChatGPT or Gemini (optional) |
| 11 | Changelog, commit message and tag | Haiku 5.5, low | n/a |
| — | Any failing test, at any step | Sonnet 5.5, high → Opus 5.5, high after two failed attempts | n/a |

---

## Step 0: Prep

**Model / effort:** none (do this yourself). Optional second opinion: ChatGPT or Gemini.

1. Make sure your local `development` branch is up to date and the working tree is clean.
2. Run `dotnet --list-sdks` and confirm a .NET 10 SDK (`10.0.x`) is installed. Step 1 pins the newest one.
3. *(Optional)* Get an outside read of the spec before any code exists. Paste §3 of the plan into ChatGPT or Gemini with this prompt:

```text
You are reviewing the spec for an esoteric, verbose programming language whose keywords are
multi-word, case-insensitive phrases lexed longest-match-first. List ambiguities,
contradictions, and inputs likely to break the lexer or parser, each with a minimal example
snippet. Don't rewrite the spec.
```

If it finds something real, fix the spec first in a Claude Code session with **Opus 5.5, high**:

```text
Update §3 of docs/dev/Implementation-Plan-Updated.md in the Dudelang repo to resolve the
issues below. Read AGENTS.md first. Do not read, enter, or modify anything under
.github/development/. Change only what each issue needs, keep the document's existing style,
add a row to the §0 change table for each change, and don't touch any other file. Show me the
diff before committing.

Issues:
{paste the findings you agree with}
```

---

## Step 1: Solution scaffold

**Build:** Sonnet 5.5, effort `medium`. **Review:** none; a green build and test run is the check.

```text
Implement Step 1 (Solution Scaffold) of docs/dev/Implementation-Plan-Updated.md in the Dudelang
repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-1-scaffold from development. Then create exactly what §2 and §4 (Project
Structure) call for, and nothing from later steps:
- global.json pinning the newest installed 10.0.x SDK (run dotnet --list-sdks), rollForward
  latestPatch.
- src/Directory.Build.props with Nullable, ImplicitUsings, TreatWarningsAsErrors,
  AnalysisLevel latest-recommended, and InvariantGlobalization.
- src/Directory.Packages.props with central package management and pinned versions of
  xunit.v3, xunit.runner.visualstudio, and Microsoft.NET.Test.Sdk (latest stable).
- src/Dudelang.slnx with Dudelang.Core, Dudelang.Cli (references Core), and Dudelang.Tests
  (references Core and Cli), all targeting net10.0.
- One smoke test so dotnet test has something to run.
Core and Cli must have no package references (BCL only).

Finish with dotnet build src/Dudelang.slnx and dotnet test src/Dudelang.slnx green with zero
warnings. Commit, push, and open a PR into development titled "Step 1: Solution scaffold" that
lists the SDK and package versions you pinned.
```

**Done when:** build and test pass with 0 warnings and the smoke test runs.

---

## Step 2: Diagnostics and runtime value model

**Build:** Sonnet 5.5, effort `high`.

```text
Implement Step 2 (Diagnostics & Runtime Value Model) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-2-values from development. Stay within Step 2; don't start the lexer,
parser, or interpreter. Follow §3 (Values, Truthiness, and Equality; Display; Required Error
Message Templates) and §4 Detail 5 exactly:
- SourceSpan, DudeError, DudeException base with DudeSyntaxException and DudeRuntimeException.
- Diagnostics/Messages.cs holding every themed template from §3 as constants, word for word.
- The DudeValue sealed class hierarchy (Number, String, Bool, Null, List, Function, BuiltIn)
  with ToDisplayString(), IsTruthy(), and explicit, cycle-safe DudeValue.ValueEquals(a, b).
  Don't rely on record equality. Use CultureInfo.InvariantCulture everywhere.
- ValueTests covering truthiness (including -0.0 and NaN), equality (no coercion, NaN, lists,
  cycles), and display (whole numbers, decimals, NaN/Infinity/-Infinity, strings quoted only
  inside lists, nested and self-containing lists printing [...]). Run the display tests under
  both invariant culture and de-DE.

If the spec is ambiguous, pick the most reasonable reading, note it in the PR description, and
continue. Finish with dotnet build and dotnet test on src/Dudelang.slnx green with zero
warnings. Commit, push, and open a PR into development titled "Step 2: Diagnostics and value
model".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 2 (Diagnostics & Runtime Value Model) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §3–§5 of that document.
Do not edit files and do not touch .github/development/. Check that every message template in
Messages.cs matches §3 character for character, that equality and display are cycle-safe and
culture-safe, and that every item in Step 2's "Done when" list has a test. Report spec
deviations, missing tests, correctness bugs, and edge cases, ranked by severity.
```

---

## Step 3: Lexer and multi-word phrase table

**Build:** Opus 5.5, effort `high` (move to `xhigh` only if tests keep failing).

```text
Implement Step 3 (Lexer & Multi-Word Phrase Table) of docs/dev/Implementation-Plan-Updated.md
in the Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-3-lexer from development. Stay within Step 3; don't start the parser.
Implement TokenType, Token, PhraseTable, LexResult, and Lexer following §3 (Lexical Rules, the
Statements table, Operator Precedence aliases) and §4 Detail 1 exactly. In particular:
- Comments are checked before phrase matching; block comments don't nest; unterminated ones
  are syntax errors.
- Phrases match only at the start of a word, longest match first (word count, then length),
  case-insensitively, collapsing spaces/tabs between words but never newlines, with a word
  boundary required at the end (IS must not match ISLAND).
- Curly quotes are normalized for matching and accepted as string delimiters, but characters
  inside strings are never changed. Commas inside phrases are optional.
- Newlines inside () and [] produce no Newline token.
- IT'S YOUR ROLL is one token; the parser will handle the separator case later (§3).
- LexResult.IsIncomplete is true when input ends inside a block comment or open brackets.
- Every token carries an exact 1-based line/column span.

Write LexerTests for every keyword phrase and operator alias, word-boundary cases (ISLAND,
NOTHINGNESS, NOTE), mixed case, curly quotes, optional commas, both comment styles, multi-line
lists, incomplete input, string escapes and their errors, and exact spans.

If the spec is ambiguous, pick the most reasonable reading, note it in the PR description, and
continue. Finish with dotnet build and dotnet test on src/Dudelang.slnx green with zero
warnings. Commit, push, and open a PR into development titled "Step 3: Lexer and phrase table".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 3 (Lexer & Multi-Word Phrase Table) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §3, §4 Detail 1, and §7 of
that document. Do not edit files and do not touch .github/development/. Try to break the lexer:
look for phrase-prefix collisions, word-boundary failures, keywords matched inside identifiers,
strings, or comments, curly-quote handling inside strings, newline handling inside brackets,
IsIncomplete false positives or negatives, and wrong spans. Confirm every item in Step 3's
"Done when" list has a test. Report findings ranked by severity, each with a minimal .dude
snippet that shows the problem.
```

**Optional edge-case hunt (ChatGPT or Gemini):** paste §3 Lexical Rules plus `PhraseTable.cs`.

```text
Here is the lexical spec and phrase table for a language whose keywords are multi-word,
case-insensitive phrases matched longest-first at word starts. Write 20 short source snippets
most likely to make this lexer produce the wrong tokens, and for each one state the tokens the
spec says it should produce. Don't rewrite the code.
```

Turn the good snippets into tests in a Claude Code session (Sonnet 5.5, `high`) on the same branch.

---

## Step 4: AST, AstPrinter and recursive-descent parser

**Build:** Opus 5.5, effort `high`.

```text
Implement Step 4 (AST, AstPrinter & Recursive-Descent Parser) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-4-parser from development. Stay within Step 4; don't start the
interpreter. Implement the Expr and Stmt sealed record hierarchies, AstPrinter (one canonical
S-expression format), and Parser, following §3 and §4 Detail 2 and Detail 5 exactly:
- Full precedence from §3, including NOT binding looser than equality (NOT n IS 0 means
  NOT (n IS 0)), tight unary minus, and non-chaining equality/comparison.
- Optional bookends and their placement rules; if/else if/else; while; for-each; functions
  with duplicate-parameter checks; try/catch with exactly one catch; throw; assert; list
  literals with trailing commas; SLIP ... UNDER MY DOOR; index assignment.
- The IT'S YOUR ROLL special case after a reassignment target, handled only in
  ParseAssignmentValue(). "... IT'S YOUR ROLL f(1)" and "... IT'S IT'S YOUR ROLL f(1)" must
  produce the same AST.
- Only calls may stand alone as statements.
- Parse-time checks for break/continue outside loops (a function body resets loop depth),
  return outside functions, and same-scope redeclaration where detectable.
- Unterminated blocks are reported at the opener's span.

Write ParserTests that compare AstPrinter output strings (never record equality) for
precedence, nested blocks, bookends, the IT'S YOUR ROLL special case, and every syntax error
template from §3.

If the spec is ambiguous, pick the most reasonable reading, note it in the PR description, and
continue. Finish with dotnet build and dotnet test on src/Dudelang.slnx green with zero
warnings. Commit, push, and open a PR into development titled "Step 4: AST, printer and
parser".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 4 (AST, AstPrinter & Recursive-Descent Parser) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §3, §4 Details 2 and 5,
and §7 of that document. Do not edit files and do not touch .github/development/. Check every
precedence level, the NOT and unary-minus rules, the IT'S YOUR ROLL special case, bookend
placement, call-only statements, parse-time loop/function checks (including a function inside
a loop), unterminated-block spans, and that tests compare AstPrinter output rather than
records. Confirm every item in Step 4's "Done when" list has a test. Report findings ranked by
severity, each with a minimal .dude snippet.
```

---

## Step 5: Interpreter, scoping, built-ins and runner

**Build:** Opus 5.5, effort `high`.

```text
Implement Step 5 (Interpreter, Scoping, Built-ins & Runner) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-5-interpreter from development. Stay within Step 5; don't start the CLI or
REPL. Implement DudeEnvironment, BuiltIns, ExecResult, InterpreterOptions, Interpreter, and
DudeRunner following §3 (Values, Scoping, Built-ins, Errors, Statements) and §4 Details 3 and 4
exactly:
- Root scope of built-in constants, global scope as its child, a new scope per block.
- Control flow through ExecResult (Normal/Break/Continue/Return), never exceptions.
- for-each iterates a snapshot and creates a fresh binding per iteration, so closures capture
  that iteration's value.
- Lists alias by reference; string index assignment is a type mismatch.
- try/catch catches only DudeRuntimeException and binds the message without location, or the
  thrown value's display string.
- All five built-ins, with Random and Sleep injected through InterpreterOptions.
- MaxCallDepth = 512 with the stack-overflow guard, and DudeRunner running parse + interpret
  on a dedicated 64 MB-stack thread, returning the result or exception to the caller.

Write InterpreterTests and ErrorMessageTests for arithmetic, concatenation, string/list
indexing, list aliasing, closures (including per-iteration for-each capture), recursion to
depth 500 succeeding and 513 hitting the guard, constant immutability, redeclaration,
break/continue, try/catch binding contents, assert, all five built-ins, and every runtime error
template, with exact message text.

If the spec is ambiguous, pick the most reasonable reading, note it in the PR description, and
continue. Finish with dotnet build and dotnet test on src/Dudelang.slnx green with zero
warnings. Commit, push, and open a PR into development titled "Step 5: Interpreter and
runner".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 5 (Interpreter, Scoping, Built-ins & Runner) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §3 and §4 Details 3 and 4
of that document. Do not edit files and do not touch .github/development/. Focus on scoping
and shadowing, closure capture (especially per-iteration for-each), ExecResult propagation
through nested blocks and functions, what try/catch does and doesn't catch, list aliasing and
cycles, built-in argument validation, the call-depth guard, and DudeRunner thread and exception
handling. Confirm every item in Step 5's "Done when" list has a test. Report findings ranked by
severity, each with a minimal .dude snippet.
```

---

## Step 6: CLI runner and interactive REPL

**Build:** Sonnet 5.5, effort `high`.

```text
Implement Step 6 (CLI Runner & Interactive REPL) of docs/dev/Implementation-Plan-Updated.md in
the Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-6-cli-repl from development. Stay within Step 6; don't write examples or
docs. Implement CliApp, Program, and Repl exactly as §4 Detail 6 describes:
- CliApp.Run(string[] args, TextReader stdin, TextWriter stdout, TextWriter stderr) returns the
  exit code; Program.Main only wires the real console.
- dudelang run <file>, dudelang <file>, --tokens, --ast (using AstPrinter), and no arguments
  for the REPL. Exit codes 0 / 1 / 2. Errors go to stderr as "{file}:{line}:{column}: {message}".
- The REPL counts block depth with the real Lexer (openers minus SHUT THE FUCK UP DONNY), shows
  "... > " while depth > 0 or LexResult.IsIncomplete, keeps one environment for the session,
  prints errors and continues, and quits on ".exit" or WELP, THAT ABOUT DOES HER.
- Everything runs through DudeRunner.

Write CliTests for each command, flag, and exit code plus the stderr format, and ReplTests
driven by StringReader/StringWriter for multi-line blocks, keywords inside strings and
comments, block comments across lines, persistent state, error recovery, and both quit
commands.

If the spec is ambiguous, pick the most reasonable reading, note it in the PR description, and
continue. Finish with dotnet build and dotnet test on src/Dudelang.slnx green with zero
warnings. Commit, push, and open a PR into development titled "Step 6: CLI and REPL".
```

**Review:** new session, Sonnet 5.5, effort `medium`.

```text
Review the open PR for Step 6 (CLI Runner & Interactive REPL) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §4 Detail 6 and §6 of that
document. Do not edit files and do not touch .github/development/. Check argument handling and
exit codes, the stderr error format, that the REPL's depth counting can't be fooled by keywords
in strings or comments, prompt behavior with incomplete input, session persistence, and both
quit commands. Confirm every item in Step 6's "Done when" list has a test. Report findings
ranked by severity.
```

After the PR is green, do the manual smoke test from §6 yourself: `dotnet run --project src/Dudelang.Cli`, type a multi-line `if` block, and check the `... > ` prompt.

---

## Step 7: Sample programs and end-to-end tests

**Build:** Sonnet 5.5, effort `medium`.

```text
Implement Step 7 (Sample .dude Programs & End-to-End Tests) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo.

Before writing anything, read AGENTS.md and .github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md.
Do not read, enter, or modify anything under .github/development/.

Create branch step-7-examples from development. Stay within Step 7. Add examples/hello.dude,
examples/fizzbuzz.dude (exactly the reference program in §3), examples/bowling_score.dude, and
examples/nihilists_try_catch.dude. Between them, the examples should show off most of the
language: functions and recursion, loops, lists and SLIP, built-ins, try/catch/throw, and
assert. Use canonical UPPERCASE keyword spelling with straight quotes. Avoid
SOMETIMES_YOU_EAT_THE_BAR and input in examples whose output is asserted, or make them
deterministic.

Link examples/**/*.dude into the test project as content (CopyToOutputDirectory) and add
EndToEndExampleTests that run each example through DudeRunner and assert the exact stdout.

Finish with dotnet build and dotnet test on src/Dudelang.slnx green with zero warnings, and
confirm each example runs with dotnet run --project src/Dudelang.Cli -- run examples/<file>.dude.
Commit, push, and open a PR into development titled "Step 7: Examples and end-to-end tests".
```

**Review:** new session, Opus 5.5, effort `medium`.

```text
Review the open PR for Step 7 (Sample .dude Programs & End-to-End Tests) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo. Do not edit files and do not
touch .github/development/. Check that fizzbuzz.dude matches the §3 reference program, that the
examples together show off the language's main features, that expected outputs are correct and
deterministic, and that the examples are copied into test output correctly. Report findings
ranked by severity.
```

---

## Step 8: Language reference

**Build:** Sonnet 5.5, effort `medium`.

```text
Implement Step 8 (Language Reference) of docs/dev/Implementation-Plan-Updated.md in the
Dudelang repo.

Before writing anything, read AGENTS.md and
.github/agents/Dotnet-CSharp-TechnicalDocumentationAndManuals.agent.md. Do not read, enter, or
modify anything under .github/development/. Do not change the root README.md.

Create branch step-8-docs from development. Write docs/man/README.md (manual index) and
docs/man/LANGUAGE-REFERENCE.md. Cover every construct, operator and alias, literal, value rule,
built-in, and error message from §3, plus the reserved single words from §7, with a short
runnable snippet for each. Describe the language as it is actually implemented; if the code
and §3 disagree, stop and list the differences instead of guessing.

Add every snippet as a test case (for example, a data-driven test that runs each snippet
through DudeRunner and checks its output) so the docs can't drift from the language.

Finish with dotnet build and dotnet test on src/Dudelang.slnx green with zero warnings. Commit,
push, and open a PR into development titled "Step 8: Language reference".
```

**Review:** new session, Opus 5.5, effort `medium`.

```text
Review the open PR for Step 8 (Language Reference) of docs/dev/Implementation-Plan-Updated.md in
the Dudelang repo for accuracy against §3 and the implemented code. Do not edit files and do not
touch .github/development/. Check that every construct, operator alias, built-in, and error
template is documented, that error text matches Messages.cs exactly, that every snippet is
backed by a test, and that nothing documented is missing from or contradicts the
implementation. Report findings ranked by severity.
```

If you want the root `README.md` updated too, run a separate Sonnet 5.5 `medium` session that follows `.github/agents/Repository-Readme.agent.md`.

---

## Step 9: XML doc comments and formatting pass

**Build:** Haiku 5.5, effort `medium`. No review needed beyond a green build.

```text
On a new branch step-9-polish from development in the Dudelang repo, add or complete C# XML
documentation comments on every public type and member in src/Dudelang.Core and
src/Dudelang.Cli. Read AGENTS.md and .github/agents/Dotnet-CSharp-XmlDocumentation.agent.md
first, then do a formatting-only pass following .github/agents/Dotnet-CSharp-CodeFormatting.agent.md.
Do not read, enter, or modify anything under .github/development/. Don't change any behavior,
signatures, or tests. Finish with dotnet build and dotnet test on src/Dudelang.slnx green with
zero warnings, then open a PR into development titled "Step 9: XML docs and formatting".
```

---

## Step 10: Full v0.1 review

**Review:** Opus 5.5, effort `xhigh`, on `development` after Steps 1 to 9 are merged.

```text
Do a whole-repo review of Dudelang v0.1 on the development branch against
docs/dev/Implementation-Plan-Updated.md (§1–§8). Read AGENTS.md first. Do not edit files and do
not read, enter, or modify anything under .github/development/. Run dotnet build and dotnet
test on src/Dudelang.slnx and run every example through the CLI. Then report, ranked by
severity: spec deviations, correctness bugs, untested behavior, rows of the §6 verification
matrix that don't hold, docs that disagree with the code, and anything that should block
tagging v0.1.
```

**Optional second opinion (ChatGPT or Gemini):** give it the repo (or the `src/` folder and the plan) with:

```text
Review this interpreter for an esoteric programming language against its spec (attached).
List correctness bugs, spec deviations, and missing tests, ranked by severity, each with a
minimal reproducing program. Don't rewrite the code.
```

Fix blocking findings with one session per fix: Sonnet 5.5 `high` for contained bugs, Opus 5.5 `high` for anything touching the lexer, parser, or interpreter design. Use the debug prompt below.

---

## Step 11: Changelog, commit message and tag

**Build:** Haiku 5.5, effort `low`.

```text
In the Dudelang repo, read AGENTS.md and .github/agents/Repository-Changelog.md, then add a
v0.1 entry to docs/CHANGELOG.md summarizing what Steps 1–9 of
docs/dev/Implementation-Plan-Updated.md delivered (look at the merged PRs and git log). Do not
read, enter, or modify anything under .github/development/. Then follow
.github/agents/GitHub-CommitMessage.md to write a commit message for that change. Show me the
diff and the message; don't commit, tag, or push.
```

Review the result, commit it, then tag `v0.1` yourself.

---

## Anytime: debugging a failing test

**Model / effort:** Sonnet 5.5, `high`. If two attempts don't fix it, start a new session with Opus 5.5, `high`.

```text
These tests fail on the {branch} branch of the Dudelang repo: {test names + output}.
Read AGENTS.md and .github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md first. Find the root
cause and fix it without weakening, skipping, or deleting tests. Don't touch
.github/development/. If the spec in docs/dev/Implementation-Plan-Updated.md is what's wrong,
stop and explain instead of changing it.
```

## Anytime: changing the spec

**Model / effort:** Opus 5.5, `high`. Optional second opinion from ChatGPT or Gemini using the Step 0 prompt. Use the Step 0 spec-fix prompt, and get the owner's approval before merging, since §2 and §3 changes need it.
