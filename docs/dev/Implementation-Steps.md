# Dudelang v0.1: Step-by-Step Build Guide

This guide turns [Implementation-Plan-Updated.md](Implementation-Plan-Updated.md) (the approved plan) into a sequence of work sessions you can run one after another. Every step tells you which model and effort level to use and gives you a prompt to paste.

The plan is the source of truth. If this guide and the plan ever disagree, the plan wins, and this guide should be fixed.

> **Standing rule for every session:** never read, enter, or modify anything under `.github/development/`. Every prompt below repeats it.

## How to use this guide

* **One session per row.** Start a fresh Claude Code session (or thread) for every build step and every review. Reviews must not run in the session that did the building, so the reviewer isn't anchored on the builder's reasoning.
* **Set the model and effort before you paste the prompt.** Opus 5.5 and Haiku 5.5 default to `medium` and Sonnet 5.5 defaults to `high`, so always set effort explicitly. Effort levels: `low` < `medium` < `high` < `xhigh` < `max`.
* **One branch and one PR per step.** Each build prompt creates a branch named `step-{N}-{slug}` from `development` and opens a PR back into `development`. Merge the PR before starting the next step, since every step builds on the previous one.
* **Gate on green.** A step is finished only when `dotnet build src/Dudelang.slnx` and `dotnet test src/Dudelang.slnx` both pass with zero warnings, CI is green on Linux, Windows, and macOS (from Step 1 on), and the review has no unresolved high-severity findings.
* **Ambiguities that users would notice come to you.** Build sessions decide internal details themselves, but when the spec doesn't settle something visible (syntax, behavior, output, error text), they stop and ask instead of guessing (plan §8). Put the answer in §3 of the plan with the "changing the spec" prompt at the end of this guide.
* **ChatGPT and Gemini are optional second opinions, never code writers.** Paste their findings into a Claude Code session if you want to act on them.

## At a glance

| # | Step | Build with | Review with |
| --- | --- | --- | --- |
| 0 | Prep (spec pass already done) | You | n/a |
| 1 | Solution scaffold and CI | Sonnet 5.5, medium | None (CI is the check) |
| 2 | Diagnostics and value model | Sonnet 5.5, high | Opus 5.5, high |
| 3 | Lexer and phrase table | **Opus 5.5, high** | Opus 5.5, high (+ optional ChatGPT/Gemini edge-case hunt) |
| 4 | AST, printer and parser | **Opus 5.5, high** | Opus 5.5, high |
| 5A | Environments, expressions and statements | **Opus 5.5, high** | Opus 5.5, high |
| 5B | Functions, closures and built-ins | **Opus 5.5, high** | Opus 5.5, high |
| 5C | Errors, limits and runner | **Opus 5.5, high** | Opus 5.5, high |
| 6 | CLI and REPL | Sonnet 5.5, high | Sonnet 5.5, medium |
| 7 | Sample programs and end-to-end tests | Sonnet 5.5, medium | Opus 5.5, medium |
| 8 | Language reference | Sonnet 5.5, medium | Opus 5.5, medium |
| 9 | XML doc comments and formatting pass | Haiku 5.5, medium | n/a |
| 10A | Hardening: stress, randomized and cross-platform tests | Opus 5.5, high | Opus 5.5, medium |
| 10B | Full v0.1 review | Opus 5.5, xhigh | ChatGPT or Gemini (optional) |
| 11 | Changelog, commit message and tag | Haiku 5.5, low | n/a |
| — | Any failing test, at any step | Sonnet 5.5, high → Opus 5.5, high after two failed attempts | n/a |

---

## Step 0: Prep

**Model / effort:** none (do this yourself). Optional second opinion: ChatGPT or Gemini.

1. Make sure your local `development` branch is up to date and the working tree is clean.
2. Run `dotnet --list-sdks` and confirm a .NET 11 SDK (`11.0.x`, released, not a preview) is installed. If only .NET 10 is there, install the latest .NET 11 SDK from Microsoft first. Step 1 pins the newest `11.0.x` and builds with C# 15. If you use an IDE, update it to a version that supports .NET 11.
3. **Spec pass: done (2026-12-19).** ChatGPT's second opinion (`docs/dev/Implementation-Review.md`) was weighed, and the approved changes are in the plan (§0 rows 17–27): the grammar, limits, conformance samples, and the semantics decisions. You can skip item 4 unless you change §3 again.
4. *(Optional, for later spec changes)* Get an outside read of the spec. Paste §3 of the plan into ChatGPT or Gemini with this prompt:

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

**Build:** Sonnet 5.5, effort `medium`. **Review:** none; green CI on all three platforms is the check.

```text
Implement Step 1 (Solution Scaffold) of docs/dev/Implementation-Plan-Updated.md in the Dudelang
repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-1-scaffold from development. Then create exactly what §2 and §4 (Project
Structure) call for, and nothing from later steps:
- global.json pinning the newest installed 11.0.x SDK (run dotnet --list-sdks), rollForward
  latestPatch, no allowPrerelease. Stop and tell me if no 11.0.x SDK is installed.
- src/Directory.Build.props with LangVersion 15, Nullable, ImplicitUsings, TreatWarningsAsErrors,
  and AnalysisLevel latest-recommended. Do NOT set InvariantGlobalization (§2 explains why).
- src/Directory.Packages.props with central package management and pinned versions of
  xunit.v3, xunit.runner.visualstudio, and Microsoft.NET.Test.Sdk (latest stable).
- src/Dudelang.slnx with Dudelang.Core, Dudelang.Cli (references Core), and Dudelang.Tests
  (references Core and Cli), all targeting net11.0.
- One smoke test so dotnet test has something to run.
- .github/workflows/ci.yml as §2 describes: on pull requests and on pushes to development and
  main, restore, build, and test src/Dudelang.slnx on ubuntu-latest, windows-latest, and
  macos-latest, using the SDK from global.json (actions/setup-dotnet with global-json-file).
  Don't add a format check yet; Step 9 does that.
Core and Cli must have no package references (BCL only).

Finish with dotnet build src/Dudelang.slnx and dotnet test src/Dudelang.slnx green with zero
warnings. Commit, push, and open a PR into development titled "Step 1: Solution scaffold and CI"
that lists the SDK and package versions you pinned. Confirm CI runs and passes on the PR.
```

**Done when:** build and test pass with 0 warnings, the smoke test runs, and CI is green on all three platforms.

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
- Runtime/DudeLimits.cs with the §3 Limits defaults (MaxCallDepth 512, MaxParseDepth 256,
  MaxValueDepth 128), including the nesting-depth guard template in Messages.cs.
- The DudeValue sealed class hierarchy (Number, String, Bool, Null, List, Function, BuiltIn)
  with ToDisplayString(), IsTruthy(), and explicit, cycle-safe DudeValue.ValueEquals(a, b).
  Display and equality stop at MaxValueDepth with the nesting-depth guard and call
  RuntimeHelpers.EnsureSufficientExecutionStack() as they recurse. Negative zero displays as 0.
  Don't rely on record equality. Use CultureInfo.InvariantCulture everywhere.
- ValueTests covering truthiness (including -0.0 and NaN), equality (no coercion, NaN, lists,
  cycles, the MaxValueDepth boundary), and display (whole numbers, decimals, -0 as 0,
  NaN/Infinity/-Infinity, strings quoted only inside lists, nested and self-containing lists
  printing [...], 128 levels displaying and 129 failing). Run the display tests under
  invariant, de-DE, fr-FR, and tr-TR, and in the de-DE and fr-FR cases first assert that the
  host itself formats 3.14 as "3,14", so the test proves the culture is really active.

Resolve internal implementation ambiguities using the project's conventions and mention them
in the PR. If an ambiguity affects observable language behavior, syntax, runtime semantics,
diagnostics, or compatibility, don't pick a reading: list the alternatives, ask for a decision
(plan §8), and continue with work that doesn't depend on it. Finish with dotnet build and
dotnet test on src/Dudelang.slnx green with zero warnings.
Commit, push, and open a PR into development titled "Step 2: Diagnostics and value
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
- Keywords compare with StringComparison.OrdinalIgnoreCase, never the current culture.
- Curly quotes are normalized for matching. Any of " “ ” opens a string and any of them
  closes it; \" \“ \” are escapes. Characters inside strings are never changed.
- Commas inside phrases are optional: at most one, with any spaces or tabs around it.
  ALL RIGHT,, PLAN B does not match.
- A comment between words ends the phrase; never join words across a comment.
- A stack of open ( and [ suppresses Newline tokens; a mismatched or unopened closer is a
  syntax error at the closer.
- A number literal too big for a finite double is a syntax error.
- IT'S YOUR ROLL is one token; the parser will handle the separator case later (§3).
- LexResult.IsIncomplete is true when input ends inside a block comment or open brackets.
- Every token carries an exact 1-based line/column span.

Write LexerTests for every keyword phrase and operator alias, word-boundary cases (ISLAND,
NOTHINGNESS, NOTE), mixed case (also under tr-TR), curly quotes in phrases, every mix of string
delimiters and the curly-quote escapes, every comma variant in §3, a comment inside a phrase,
both comment styles, multi-line lists, [1, 2) and other mismatched brackets, overflowing
literals, incomplete input, string escapes and their errors, and exact spans. Add the
PhraseTable self-checks from §4 Detail 1: no duplicates, word-prefix overlaps only from the
allowlist (report the shortest conflicting input), and every single-word keyword (including
SLIP) present in the §7 reserved list.

Resolve internal implementation ambiguities using the project's conventions and mention them
in the PR. If an ambiguity affects observable language behavior, syntax, runtime semantics,
diagnostics, or compatibility, don't pick a reading: list the alternatives, ask for a decision
(plan §8), and continue with work that doesn't depend on it. Finish with dotnet build and
dotnet test on src/Dudelang.slnx green with zero warnings.
Commit, push, and open a PR into development titled "Step 3: Lexer and phrase table".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 3 (Lexer & Multi-Word Phrase Table) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §3, §4 Detail 1, and §7 of
that document. Do not edit files and do not touch .github/development/. Try to break the lexer:
look for phrase-prefix collisions, word-boundary failures, keywords matched inside identifiers,
strings, or comments, phrases joined across comments, curly-quote and mixed-delimiter handling,
comma variants, culture-sensitive comparisons, newline handling and mismatches inside brackets,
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
S-expression format), ParseResult, and Parser, following §3 (especially the Grammar section)
and §4 Detail 2 and Detail 5 exactly:
- The §3 EBNF grammar, production for production. Binary operators are left-associative loops.
- Full precedence from §3, including NOT binding looser than equality (NOT n IS 0 means
  NOT (n IS 0)), tight unary minus, and non-chaining equality/comparison.
- Optional bookends and their placement rules; if/else if/else; while; for-each; functions
  with duplicate-parameter checks, empty bodies, and trailing parameter commas; try/catch with
  exactly one catch; throw; assert; list literals and argument lists with trailing commas;
  SLIP ... UNDER MY DOOR; one-level index assignment.
- The IT'S YOUR ROLL special case after a reassignment target, handled only in
  ParseAssignmentValue(), which then parses a full expression: every row of the §3 table
  (f(1), f(1) PLUS 2, f(1)[0], and the indexed target) must give the same AST as its
  "IT'S IT'S YOUR ROLL ..." spelling.
- Only calls may stand alone as statements (the outermost node must be a call).
- Parse-time checks for break/continue outside loops (a function body resets loop depth) and
  return outside functions. Do NOT check redeclaration here; it is a runtime error.
- MaxParseDepth (§3 Limits) and RuntimeHelpers.EnsureSufficientExecutionStack() in every
  recursive method of the parser and AstPrinter.
- ParseResult.IsIncomplete is true only when input ended inside an open block or the lexer
  reported IsIncomplete, with no other error.
- Unterminated blocks are reported at the opener's span.

Write ParserTests that compare AstPrinter output strings (never record equality) for every
accepted and rejected example in §3, precedence, nested blocks, bookends, the IT'S YOUR ROLL
table, every syntax error template from §3, the parse-depth boundary (256 passes, 257 fails, for
nested parentheses and nested blocks), and IsIncomplete for an open block (true) versus
"AM I WRONG THAT" with no condition (false).

Resolve internal implementation ambiguities using the project's conventions and mention them
in the PR. If an ambiguity affects observable language behavior, syntax, runtime semantics,
diagnostics, or compatibility, don't pick a reading: list the alternatives, ask for a decision
(plan §8), and continue with work that doesn't depend on it. Finish with dotnet build and
dotnet test on src/Dudelang.slnx green with zero warnings.
Commit, push, and open a PR into development titled "Step 4: AST, printer and
parser".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 4 (AST, AstPrinter & Recursive-Descent Parser) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §3, §4 Details 2 and 5,
and §7 of that document. Do not edit files and do not touch .github/development/. Check the
parser against the §3 grammar production by production, every precedence level, the NOT and
unary-minus rules, the IT'S YOUR ROLL table, bookend placement, call-only statements,
parse-time loop/function checks (including a function inside a loop), that redeclaration is
not checked at parse time, the parse-depth limit and stack backstop, IsIncomplete,
unterminated-block spans, and that tests compare AstPrinter output rather than records.
Confirm every item in Step 4's "Done when" list has a test. Report findings ranked by
severity, each with a minimal .dude snippet.
```

---

## Step 5: Interpreter, in three parts (5A, 5B, 5C)

Step 5 is split so each part can be reviewed on its own. Each part is its own branch, PR, and review, and each starts after the previous one is merged.

### Step 5A: Environments, expressions and statements

**Build:** Opus 5.5, effort `high`.

```text
Implement Step 5A (Environments, expressions, and statements) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-5a-statements from development. Stay within 5A; don't implement functions,
built-ins, try/catch, or DudeRunner yet. Implement DudeEnvironment, ExecResult,
InterpreterOptions (Output and Input only for now), and the Interpreter for everything else in
§3, following §3 (Values, Scoping, Statements, Errors) and §4 Detail 3 exactly:
- Root scope for built-ins (empty for now), global scope as its child, a new scope per block.
- Declarations, reassignment, one-level index assignment, print, input, if/else if/else, while,
  for-each, break/continue, assert, SLIP.
- Same-scope redeclaration is a runtime error when the declaration runs; constants block
  rebinding but lists held in constants stay mutable.
- Left-to-right evaluation everywhere (§3 Evaluation order). AND/OR short-circuit and return
  FAR OUT or BUMMER.
- for-each iterates a shallow snapshot (UTF-16 code units for strings) with a fresh binding per
  iteration.
- Control flow through ExecResult, never exceptions. Runtime errors throw the Step 2 types with
  the exact §3 templates. Call RuntimeHelpers.EnsureSufficientExecutionStack() in Evaluate and
  Execute.

Write InterpreterTests for shadowing, nearest-binding lookup, constants (rebinding fails, list
contents change), redeclaration (same scope, unreachable duplicate never fails, shadowing in a
child block is fine), evaluation order (observable through output or list side effects),
short-circuiting and Boolean results, arithmetic and concatenation, list aliasing, indexing and
its errors, the shallow for-each snapshot, string iteration, and nested break/continue.

If the spec is ambiguous: resolve internal details using the project's conventions and mention
them in the PR; for anything a user could observe, list the alternatives and ask for a decision
(plan §8), continuing with work that doesn't depend on it. Finish with dotnet build and dotnet
test on src/Dudelang.slnx green with zero warnings. Commit, push, and open a PR into development
titled "Step 5A: Environments, expressions and statements".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 5A of docs/dev/Implementation-Plan-Updated.md in the Dudelang repo
against §3 and §4 Detail 3 of that document. Do not edit files and do not touch
.github/development/. Focus on scoping and shadowing, redeclaration timing, constant versus
list mutability, evaluation order, short-circuit results, ExecResult propagation through nested
blocks and loops, list aliasing, indexing, and the for-each snapshot. Confirm every item in
5A's "Done when" list has a test. Report findings ranked by severity, each with a minimal .dude
snippet.
```

### Step 5B: Functions, closures and built-ins

**Build:** Opus 5.5, effort `high`.

```text
Implement Step 5B (Functions, closures, and built-ins) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-5b-functions from development. Stay within 5B; don't implement try/catch,
throw, or DudeRunner yet. Following §3 (Statements, Scoping, Built-in Standard Library, Limits)
and §4 Details 3 and 4:
- Function declarations as constant bindings, calls (callee first, then arguments left to
  right), return values, empty bodies and fall-through returning NOSSING, closures capturing
  their defining scope.
- MaxCallDepth counting (incremented on entry, decremented in a finally) with the stack
  overflow guard. Its boundary tests come in 5C, where DudeRunner provides the big stack.
- BuiltIns in the root scope, with Random and Sleep added to InterpreterOptions. Enforce every
  bound in §3: BONES_OR_CLAMS accepts only literal-shaped numeric strings (no exponents),
  SOMETIMES_YOU_EAT_THE_BAR is inclusive and limited to ±2^53, SHOMER_SHABBAS is limited to
  0..int.MaxValue.

Write tests for return propagation through nested blocks and loops, empty bodies, closures
(including the per-iteration for-each capture), mutual recursion, wrong argument counts,
calling a non-function, shadowing a built-in, and all five built-ins at and past their bounds
(using a seeded Random and a recording Sleep).

If the spec is ambiguous: resolve internal details using the project's conventions and mention
them in the PR; for anything a user could observe, list the alternatives and ask for a decision
(plan §8), continuing with work that doesn't depend on it. Finish with dotnet build and dotnet
test on src/Dudelang.slnx green with zero warnings. Commit, push, and open a PR into development
titled "Step 5B: Functions, closures and built-ins".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 5B of docs/dev/Implementation-Plan-Updated.md in the Dudelang repo
against §3 and §4 Details 3 and 4 of that document. Do not edit files and do not touch
.github/development/. Focus on closure capture (especially per-iteration for-each), return
propagation, fall-through results, argument evaluation order, call-depth counting and its
recovery after exceptions, and built-in argument validation at the exact bounds. Confirm every
item in 5B's "Done when" list has a test. Report findings ranked by severity, each with a
minimal .dude snippet.
```

### Step 5C: Errors, limits and runner

**Build:** Opus 5.5, effort `high`.

```text
Implement Step 5C (Errors, limits, and runner) of docs/dev/Implementation-Plan-Updated.md in the
Dudelang repo.

Before writing anything, read AGENTS.md, .github/agents/Dotnet-CSharp-Coding.agent.md, and
.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md. Do not read, enter, or modify anything
under .github/development/.

Create branch step-5c-runner from development. Stay within 5C; don't start the CLI or REPL.
Following §3 (Statements, Errors, Limits) and §4 Details 3 and 4:
- try/catch catches only DudeRuntimeException and binds the message without location, or the
  thrown value's display string; throw raises a catchable error. Host exceptions are never
  caught by Dudelang code.
- The stack backstop: InsufficientExecutionStackException from any recursive walker becomes
  the nesting-depth guard (or the general syntax error while parsing).
- DudeRunner runs parse + interpret on a dedicated 64 MB-stack thread and returns the result or
  rethrows the exception to the caller unchanged. Add MaxParseDepth to InterpreterOptions and
  pass it to the parser.

Write InterpreterTests and ErrorMessageTests, all through DudeRunner, for catch boundaries,
catch binding contents, the C2 conformance sample from §3, every runtime error template with
exact text, recursion to depth 500 and exactly 512 succeeding, 513 hitting the guard, a normal
recursion succeeding right after the guard error, the value-depth guard from running code, and
a host exception passing through DudeRunner unchanged.

If the spec is ambiguous: resolve internal details using the project's conventions and mention
them in the PR; for anything a user could observe, list the alternatives and ask for a decision
(plan §8), continuing with work that doesn't depend on it. Finish with dotnet build and dotnet
test on src/Dudelang.slnx green with zero warnings. Commit, push, and open a PR into development
titled "Step 5C: Errors, limits and runner".
```

**Review:** new session, Opus 5.5, effort `high`.

```text
Review the open PR for Step 5C of docs/dev/Implementation-Plan-Updated.md in the Dudelang repo
against §3 (Errors, Limits) and §4 Details 3 and 4 of that document. Do not edit files and do
not touch .github/development/. Focus on what try/catch does and doesn't catch, catch binding
contents, exact message text, the call-depth boundary and recovery, the stack backstop in every
recursive walker (parser, AstPrinter, evaluator, display, equality), and DudeRunner thread and
exception handling. Confirm every item in 5C's "Done when" list has a test. Report findings
ranked by severity, each with a minimal .dude snippet.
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
- After each line, the REPL lexes and parses the whole buffer and classifies it: Complete (run
  it, clear the buffer), Incomplete (ParseResult.IsIncomplete: show "... > " and keep the
  buffer), or Invalid (print the diagnostic, clear the buffer, keep the session). Don't count
  block openers.
- One environment for the whole session; runtime errors are printed and the session continues;
  side effects that finished before an error stay.
- Whole-line commands: ".exit" or WELP, THAT ABOUT DOES HER ends the session, even mid-
  submission; ".cancel" discards the pending submission without touching session state. End of
  input with a pending submission reports it like the end of a file, then exits with code 0.
- Everything runs through DudeRunner.

Write CliTests for each command, flag, and exit code plus the stderr format, and ReplTests
driven by StringReader/StringWriter for multi-line blocks, keywords inside strings and
comments, block comments across lines, "AM I WRONG THAT" with no condition (Invalid, not
Incomplete), "[1, 2)" (Invalid), persistent state, redeclaring a name from an earlier
submission (runtime error), side effects kept after a failed submission, error recovery,
.cancel, both quit commands mid-submission, and end of input with a pending submission.

Resolve internal implementation ambiguities using the project's conventions and mention them
in the PR. If an ambiguity affects observable language behavior, syntax, runtime semantics,
diagnostics, or compatibility, don't pick a reading: list the alternatives, ask for a decision
(plan §8), and continue with work that doesn't depend on it. Finish with dotnet build and
dotnet test on src/Dudelang.slnx green with zero warnings.
Commit, push, and open a PR into development titled "Step 6: CLI and REPL".
```

**Review:** new session, Sonnet 5.5, effort `medium`.

```text
Review the open PR for Step 6 (CLI Runner & Interactive REPL) of
docs/dev/Implementation-Plan-Updated.md in the Dudelang repo against §4 Detail 6 and §6 of that
document. Do not edit files and do not touch .github/development/. Check argument handling and
exit codes, the stderr error format, the REPL's Complete/Incomplete/Invalid classification
(keywords in strings or comments, missing conditions, mismatched brackets, open block
comments), session persistence after errors, .cancel, both quit commands, and end of input
mid-submission. Confirm every item in Step 6's "Done when" list has a test. Report findings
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
Also add the four conformance samples from §3 (C1–C4) as end-to-end tests with exactly the
results §3 gives; C4 goes through CliApp so the exit code and stderr are checked too.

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
deterministic, that the C1–C4 conformance tests match §3 exactly, and that the examples are
copied into test output correctly. Report findings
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
signatures, or tests. Add an .editorconfig that matches the formatting agent's rules if there
isn't one, then add a "dotnet format src/Dudelang.slnx --verify-no-changes" step to
.github/workflows/ci.yml. Finish with dotnet build and dotnet test on src/Dudelang.slnx green
with zero warnings and the format check passing, then open a PR into development titled
"Step 9: XML docs and formatting".
```

---

## Step 10A: Hardening (stress, randomized and cross-platform tests)

**Build:** Opus 5.5, effort `high`.

```text
Implement Step 10A (Hardening) of docs/dev/Implementation-Plan-Updated.md (§5 item 9) in the
Dudelang repo.

Before writing anything, read AGENTS.md and .github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md.
Do not read, enter, or modify anything under .github/development/.

Create branch step-10a-hardening from development. Add StressTests:
- Deeply nested parentheses, lists, NOT chains, and blocks at and past each §3 limit; thousands
  of statements; long binary chains; large lists and long strings; mutual recursion; cyclic and
  deeply nested values through display and equality. Each must end in a themed diagnostic.
- In the REPL, a valid submission after each failure must still work.
- Probes that could end the process run the real CLI in a child process and assert it exits
  normally with a themed message.
Add the maximum string length from §3 Limits (owner decision 36). The plan leaves the maximum, the
message, and the error's location open: ask for those first, with a recommendation for each, and
record the answers in §3 before writing the code. Test the exact boundary and one past it, through
PLUS and through the display string of a list of long strings, that a program can catch the
error, and that doubling a string in a loop ends in it.
Add deterministic randomized checks with System.Random and a logged seed (put the seed and the
failing source in the failure message): random keyword casing, curly versus straight
apostrophes, extra horizontal whitespace, and symbol versus phrase operators must give the same
AstPrinter output and results.
Add tests for CRLF and LF line endings and UTF-8 files with and without a BOM. Measure stack
use at the limits on each CI platform and record it in the PR.

Fix bugs these tests find only when the fix is small and obviously within the spec, each with
its own regression test; list anything bigger in the PR instead. Never weaken a test. For
anything a user could observe that the spec doesn't settle, list the alternatives and ask
(plan §8). Finish with dotnet build and dotnet test green with zero warnings and CI green on all
three platforms. Commit, push, and open a PR into development titled "Step 10A: Hardening".
```

**Review:** new session, Opus 5.5, effort `medium`.

```text
Review the open PR for Step 10A of docs/dev/Implementation-Plan-Updated.md in the Dudelang repo
against §3 Limits, §5 item 9, and §6. Do not edit files and do not touch .github/development/.
Check that every limit is tested at its exact boundary, that process-ending probes really run in
a child process, that randomized tests log reproducible seeds, and that no test was weakened.
Report findings ranked by severity.
```

---

## Step 10B: Full v0.1 review

**Review:** Opus 5.5, effort `xhigh`, on `development` after Steps 1 to 10A are merged.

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
v0.1 entry to docs/CHANGELOG.md summarizing what Steps 1–10A of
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
