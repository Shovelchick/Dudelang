# Dudelang v0.1 Implementation Plan (Updated)

> This document replaces `docs/dev/IMPLEMENTATION-PLAN.md`. It keeps the original scope and adds every change from the 2026-12-19 review, plus the decisions from the second-opinion review (`docs/dev/Implementation-Review.md`) that the owner approved the same day. Section 0 lists what changed. Section 9 says which model and effort level to use for each step.
>
> **Standing rule for every human and AI contributor:** never read, enter, or modify anything under `.github/development/`.

## 0. Changes From the Original Plan

| # | Change | Where |
| --- | --- | --- |
| 1 | `IT'S YOUR ROLL` after a reassignment target is read as the `IT'S` separator followed by a call (a parser special case). The old claim that this was "unambiguous" is gone. | §3 Statements, §4 Detail 2, §7 |
| 2 | Logical `NOT` / `!` now binds looser than equality and comparison, so `NOT n IS 0` means `NOT (n IS 0)`. Unary minus stays tight. | §3 Precedence |
| 3 | All number parsing and formatting uses `CultureInfo.InvariantCulture`. Display rules for whole numbers, NaN and Infinity are defined. | §3 Literals, §3 Display |
| 4 | Curly quotes (`’ ‘ “ ”`) are normalized so macOS smart quotes don't break keywords or strings. | §3 Lexical, §4 Detail 1 |
| 5 | The SDK is pinned with `global.json`, the target framework is pinned (now `net11.0`, see row 28), tests use `xunit.v3`, packages are managed centrally, and warnings are errors. | §2 |
| 6 | New error templates: redeclaration, break/continue outside a loop, return outside a function, unterminated block, and failed assert. | §3 Errors |
| 7 | `WELP, THAT ABOUT DOES HER` is a pure end bookend. It no longer "stops execution". | §3 Statements |
| 8 | Lists are shared by reference. String indexing is read-only. Display and equality are safe with cycles. | §3 Values |
| 9 | `for-each` gets a fresh binding each iteration and iterates over a snapshot. | §3 Statements |
| 10 | Newlines inside `()` and `[]` are ignored, so long lists and calls can span lines. | §3 Lexical |
| 11 | The catch variable's contents are defined (the themed message without location, or the thrown value as a string). | §3 Statements |
| 12 | `AstPrinter` gives one canonical AST dump. Parser tests and `--ast` both use it, and nothing relies on record equality. | §4 Detail 5 |
| 13 | The REPL counts block depth with the real `Lexer`. The REPL and CLI take `TextReader` / `TextWriter` and have automated tests. | §4 Detail 6 |
| 14 | Control flow uses an `ExecResult` value instead of signal exceptions. | §4 Detail 3 |
| 15 | The interpreter runs on a dedicated large-stack thread so `MaxCallDepth = 512` is safe under xUnit and the CLI. | §4 Detail 4 |
| 16 | New user-facing language reference in `docs/man/`. | §5 Step 8 |

**Second-opinion review (approved 2026-12-19).** These rows come from `docs/dev/Implementation-Review.md`. Where a row changes an earlier one, the newer row wins.

| # | Change | Where |
| --- | --- | --- |
| 17 | `InvariantGlobalization` is removed from the shared build props, because it made the `de-DE` test meaningless. Culture safety comes from explicit `CultureInfo.InvariantCulture` and ordinal comparisons, tested under `de-DE`, `fr-FR`, and `tr-TR`. Replaces part of row 3. | §2, §6, §7 |
| 18 | Redeclaration in the same scope is a **runtime** error only. The parser no longer reports it, so `try`/`catch` and the REPL behave the same way. | §3 Statements, §3 Errors |
| 19 | Stack safety covers more than function calls: a parse-depth limit, a value-depth limit for display and equality, and an `EnsureSufficientExecutionStack` backstop in every recursive walker. Extends row 15. | §3 Limits, §4 Detail 4 |
| 20 | A formal EBNF grammar with accepted and rejected examples, plus a few conformance programs with expected output. | §3 Grammar, §3 Conformance |
| 21 | Defined: constant lists stay mutable, `AND`/`OR` return a Boolean, left-to-right evaluation, empty function bodies, `-0` displays as `0`, overflowing literals are rejected, `BONES_OR_CLAMS` rejects exponents, random and sleep bounds, strings are UTF-16 code units, the for-each snapshot is shallow, and trailing commas are allowed in argument and parameter lists. | §3 |
| 22 | Lexer edge cases: one optional comma with any spacing, a comment always ends a phrase, any straight or curly double quote closes a string (with `\“` and `\”` escapes), and a mismatched closing bracket is a syntax error. | §3 Lexical, §4 Detail 1 |
| 23 | `SLIP` joins the reserved single words. A test keeps the reserved list and the phrase table in sync and flags phrase-prefix collisions. | §7, §5 Step 3 |
| 24 | The REPL classifies each buffer as complete, incomplete, or invalid with the lexer **and** parser, instead of counting block openers, and adds `.cancel`. Replaces the depth-counting part of row 13. | §4 Detail 6 |
| 25 | Continuous integration on every PR from Step 1, on Linux, Windows, and macOS. | §2, §5 Step 1, §6 |
| 26 | Step 5 is split into 5A, 5B, and 5C, and a hardening step (10A) adds stress, randomized, and cross-platform tests before the final review. | §5, §9 |
| 27 | Build sessions no longer pick their own reading of the spec when the choice is visible to users. They stop and ask (see §8). | §8, §9 |
| 28 | The toolchain moves from .NET 10 to **.NET 11** (`net11.0`) and **C# 15**, at the owner's request (2026-12-19). .NET 11 is a released (GA, November 2026) Standard Term Support version, so no preview SDK or preview flags are needed. Replaces the framework part of row 5. | §2 |
| 29 | Display rules settled during Step 2 (owner decisions, 2026-12-19): numbers never use an exponent, curly double quotes are escaped in strings shown inside lists, and a display string stops after `MaxDisplayElements` list elements and ends with `...`. | §3 Display, §3 Limits |
| 30 | Lexical details settled during Step 3 (owner decisions, 2026-12-19): the wording and location of every lexical error, `.5` and `5.` are not numbers, only spaces and tabs are horizontal whitespace, and LF, CRLF, and CR all end a line. | §3 Lexical, §3 Errors |
| 31 | Parser details settled during Step 4 (owner decisions, 2026-12-19): the wording and location of every parser error, every bad statement is reported at once, only the innermost of several unclosed blocks is reported, keywords in errors use their canonical spelling, and `(f(1))` may stand alone as a statement. Step 4 also fixed the `AstPrinter` format. | §3 Grammar, §3 Errors, §4 Detail 5 |
| 32 | Two error details settled in the Step 4 review (owner decisions, 2026-12-19): a block left open before a closing `WELP, THAT ABOUT DOES HER` reports only the missing terminator, and a line that starts with an expression followed by something that can't continue it (`print x`) is reported at its first token. | §3 Errors |
| 33 | Runtime details settled during Step 5A (owner decisions, 2026-12-19): the wording of every type mismatch, the location of every runtime error, a statement that changes a name runs its expressions before it looks the name up, and a `for-each` variable or function parameter shares the scope of the body, so redeclaring it directly in the body is an error. | §3 Statements, §3 Values, §3 Scoping, §3 Errors |
| 34 | Function and built-in details settled during Step 5B (owner decisions, 2026-12-19): parameters can be reassigned, the wording for calling a value without a name, argument-count errors show the declared name, the wording of every built-in type error, where call and built-in errors point, and which whitespace `BONES_OR_CLAMS` allows. | §3 Statements, §3 Built-ins, §3 Errors |
| 35 | A `throw` that nothing catches is located at the start of the statement, like a failed assert (owner decision during Step 5C, 2026-12-19). | §3 Errors |
| 36 | Strings get a maximum length, with a themed runtime error that programs can catch. It is built in Step 10A (owner decision after the Step 5C review, 2026-12-19). The maximum, the wording, and the location are still open. | §3 Limits, §5 |
| 37 | The REPL's `WELP, THAT ABOUT DOES HER` quit command accepts every spelling the lexer accepts for that phrase (any case, the optional comma, any spaces or tabs between words, and comments on the line), but nothing else on the line (owner decision in the Step 6 review, 2026-12-20). | §4 Detail 6 |
| 38 | The maximum string length settled during Step 10A (owner decisions, 2026-12-21): `MaxStringLength` is 1,000,000 UTF-16 code units, the message is the string-length guard in §3 Errors, it points where the nesting-depth guard points for the same operation, and string literals in source are not limited. Settles the open part of row 36. | §3 Limits, §3 Errors |
| 39 | When a REPL entry has a real syntax error while a block, bracket, or block comment is still open, the REPL reports only the real error, not the missing terminator, closing bracket, or `V.I. LENIN`. The end of input still reports them, as at the end of a file (owner decision in the Step 10B review, 2026-12-21). | §4 Detail 6 |
| 40 | On Windows the CLI reads and writes redirected streams as UTF-8 and a console window as Unicode (UTF-16), so the em-dash in two messages and non-ASCII program text survive whatever the console's code page. The console's code page is never changed (owner decision in the Step 10B review, 2026-12-21). | §4 Detail 6 |
| 41 | `SHUT THE FUCK UP DONNY: note` is not a comment: the phrase takes `DONNY` and the colon is an unexpected character. The rule stays, and the language reference warns about it (owner decision in the Step 10B review, 2026-12-21). | §3 Lexical |
| 42 | 0.1.0.1 (owner decision, 2026-12-22): comments start with `REM` as the first thing on the line, apart from spaces and tabs. `DONNY:` and the `I AM THE WALRUS` … `V.I. LENIN` block comment are removed, which replaces the comment rules of rows 39 and 41. A `REM` after code is a syntax error, so `REM` cannot be a name. |
| 43 | 0.1.0.1 (owner decision, 2026-12-22): a variable is declared with `MARK <name> AS <value>`, which replaces `THIS WAS A VALUED … IT REALLY TIED THE ROOM TOGETHER AS`. The old phrases are removed, and `MARK` is a reserved word. | §3 Lexical, Grammar |
| 44 | 0.1.0.1 (owner decision, 2026-12-22): append is written `SLIP <value> UNDER MY <name>`, replacing `UNDER MY DOOR`. | §3 Grammar |
| 45 | 0.1.0.1 (owner decision, 2026-12-22): any line that starts a statement may open with an optional `DUDE,`, which changes nothing. The comma is required, so `DUDE` stays a valid name. | §3 Lexical |
| 46 | 0.1.0.1 (owner decision, 2026-12-22): print is written `BLATHER <expr>`, replacing `I'LL TELL YOU WHAT I'M BLATHERING ABOUT`. `BLATHER` is a reserved word. | §3 Lexical, Grammar |
| 47 | 0.1.0.1 (owner decision, 2026-12-22): else-if is written `HAS IT EVER OCCURRED TO YOU THAT <expr>`, dropping `MAN`. | §3 Grammar |
| 48 | 0.1.0.1 (owner decision, 2026-12-22): a constant is declared with `DRAW A LINE IN THE SAND FOR <name> AS <value>`, replacing `DRAWING`. | §3 Grammar |
| 49 | 0.1.0.1 (owner decision, 2026-12-22): a while loop is written `I'M STAYING WHILE <expr>`, replacing `KEEP ROLLING WHILE`. | §3 Grammar |
| 50 | 0.1.0.1 (owner decision, 2026-12-22): else is written `PLAN B`, replacing `ALL RIGHT, PLAN B`. | §3 Grammar |

## 1. Objective, Scope, and Non-Goals

* **Objective:** Implement **Dudelang v0.1**, an unfiltered, deliberately verbose, *The Big Lebowski*-themed interpreted programming language in modern C# / .NET. It includes a core library, CLI runner, interactive REPL, sample `.dude` programs, automated tests, and a language reference.
* **In Scope (v0.1):**
  * `Dudelang.Core`: Lexer (with multi-word phrase matching), recursive-descent Parser, immutable AST plus `AstPrinter`, tree-walking Interpreter, lexical scoping, built-in standard library, and themed diagnostics.
  * `Dudelang.Cli`: Command-line runner for `.dude` files, debug dump flags (`--tokens`, `--ast`), and an interactive multi-line REPL.
  * `Dudelang.Tests`: xUnit v3 test suite covering lexing, parsing, runtime behavior, error messages, CLI, REPL, and end-to-end sample programs.
  * `examples/`: Runnable `.dude` sample scripts.
  * `docs/man/`: Dudelang language reference.
* **Non-Goals (v0.1):** Bytecode VM, IL/C# transpiler, static type checker, classes/structs, multi-file imports, async/concurrency, and IDE/LSP integration.

## 2. Repository State, Toolchain, and Constraints

* **Repository layout:** Initialized from a `.NET / C#` template with `AGENTS.md`, `.github/agents/`, `README.md` (template), `docs/`, and an empty `src/` (`src/.gitkeep`).
* **Off-limits:** `.github/development/` must never be read, entered, or modified.
* **Agent instructions:** Before writing code, read `AGENTS.md`, `.github/agents/Dotnet-CSharp-Coding.agent.md`, and `.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md`.
* **Toolchain (approved by the repository owner, 2026-12-19):**
  * `global.json` at the repository root pins the .NET 11 SDK feature band installed on the development machine (`"rollForward": "latestPatch"`, no `allowPrerelease`). Run `dotnet --list-sdks` and pin the newest installed `11.0.x` SDK.
  * All projects target `net11.0`. .NET 11 is a Standard Term Support release (GA November 2026, supported for two years, until about November 2028). Moving to .NET 12 (the next LTS, expected November 2027) is an owner decision for later.
  * `src/Directory.Build.props` sets `<LangVersion>15</LangVersion>`. C# 15 is already the default for `net11.0`; setting it explicitly keeps a future SDK from silently changing the language version.
  * `src/Directory.Build.props` sets `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`, and `<AnalysisLevel>latest-recommended</AnalysisLevel>`. It does **not** set `InvariantGlobalization`: the culture tests in §6 need real cultures, and culture safety comes from the code itself (explicit `CultureInfo.InvariantCulture` for numbers, `StringComparison.OrdinalIgnoreCase` for keywords, ordinal comparison for identifiers). If the CLI ever needs invariant mode for distribution, set it in `Dudelang.Cli.csproj` only, never in the test project.
  * `src/Directory.Packages.props` turns on central package management (`ManagePackageVersionsCentrally`) and pins every package version.
  * Tests use **`xunit.v3`** with `xunit.runner.visualstudio` and `Microsoft.NET.Test.Sdk`. Use the latest stable versions at scaffold time and record them in `Directory.Packages.props`.
  * **Continuous integration:** `.github/workflows/ci.yml` runs on every pull request and on pushes to `development` and `main`. It restores, builds (warnings are errors, so analyzers are enforced), and runs `dotnet test` on `ubuntu-latest`, `windows-latest`, and `macos-latest`, using the SDK from `global.json`. Step 9 adds `dotnet format --verify-no-changes` once the formatting pass and an `.editorconfig` exist. A PR merges only when CI is green.
* **Zero external runtime dependencies:** `Dudelang.Core` and `Dudelang.Cli` use only the .NET BCL.

## 3. Dudelang v0.1 Language Specification

### Lexical Rules

* **File extension & encoding:** `.dude`, UTF-8 (BOM allowed and ignored).
* **Case sensitivity:** Keywords and multi-word phrases are **case-insensitive** (canonical style is `UPPERCASE`). Identifiers (`[A-Za-z_][A-Za-z0-9_]*`) are **case-sensitive**.
* **Quote normalization:** Before matching, the lexer treats `’` (U+2019) and `‘` (U+2018) as `'`. It accepts `“` (U+201C) and `”` (U+201D) as string delimiters, just like `"`. Characters *inside* string literals are never changed.
* **Mixed string delimiters:** A string opens with `"`, `“`, or `”` and closes at the first unescaped `"`, `“`, or `”`, whichever kind it is. So `"Hello World”`, `“Hello World"`, and `“Hello World”` are all the string `Hello World`. To put a literal double quote of any kind inside a string, escape it: `\"`, `\“`, or `\”`.
* **Optional commas in phrases:** Where a phrase contains a comma (`WELP, THAT ABOUT DOES HER`, `FUCK IT, LET'S GO BOWLING`, `THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES`), that comma is optional. At most **one** comma may appear there, with any spaces or tabs before or after it. `PLAN B`, `ALL RIGHT PLAN B`, `ALL RIGHT , PLAN B`, and `ALL RIGHT,PLAN B` all match. `ALL RIGHT,, PLAN B` does not match the phrase, which leads to a syntax error.
* **Statement separation:** Newlines end statements. A line ends with LF, CRLF, or a lone CR. Blank lines and leading/trailing horizontal whitespace are ignored. Only spaces and tabs are horizontal whitespace; any other space character, such as a non-breaking space (U+00A0), is an unexpected character. Assignment is a statement, not an expression, so assignments never nest.
* **Line continuation inside brackets:** While the lexer is inside `(` … `)` or `[` … `]`, newlines are whitespace and produce no `Newline` token. The lexer keeps a **stack** of open brackets (type and position), not just a count. A closing bracket that doesn't match the innermost open one (`[1, 2)`) is a syntax error at the closer, and so is a closer with nothing open.
* **Comments:**
  * A line whose first word is `REM` (any case, after optional spaces or tabs) is a comment. A longer comment is a block of such lines.
  * `REM` anywhere else outside a string is a syntax error: there are no comments after code and no multi-line markers.
* **Statement prefix:** `DUDE,` (any case) at the start of a line, outside brackets and followed by something on the line, is dropped by the lexer. That covers statements, branch and catch lines, terminators, and bookends.
* **Literals:**
  * Numbers: 64-bit floating-point (`double`). Both integers (`42`) and decimals (`3.14`) are allowed. They are parsed with `CultureInfo.InvariantCulture` (`.` is always the decimal separator). A decimal point needs a digit on both sides, so `.5` and `5.` are syntax errors. There is no exponent syntax in v0.1. A letter or underscore can't directly follow a number (`1e3`, `5PLUS 3`, and `12abc` are syntax errors). A literal too large to represent as a finite `double` is a syntax error. (Arithmetic may still produce `Infinity` at runtime.)
  * Strings: Double-quoted (see mixed delimiters above) with escape sequences `\n`, `\r`, `\t`, `\"`, `\“`, `\”`, `\\`. An unknown escape or an unterminated string is a syntax error. Strings cannot span lines.
  * Booleans & Null: `FAR OUT` (`true`), `BUMMER` (`false`), `NOSSING` (`null`).
  * Lists: `OUR MOST MODESTLY PRICED RECEPTACLE [expr, ...]` or `[expr, ...]`. A trailing comma is allowed (also in call arguments and function parameters).

### Statements & Keywords

| Construct | Syntax | Semantics |
| --- | --- | --- |
| Program start *(optional)* | `THIS STORY I'M ABOUT TO UNFOLD` | Optional bookend. If present, it must be the first statement; only blank lines and comments may come before it. It has no runtime effect. |
| Program end *(optional)* | `WELP, THAT ABOUT DOES HER` | Optional bookend. If present, it must be the last statement; only blank lines and comments may come after it. It has no runtime effect. (The REPL also treats it as a quit command; see §4.) |
| Variable declaration | `MARK <ident> AS <expr>` | Declares a mutable variable in the current scope. Redeclaring a name **in the same scope** is a runtime error, checked when the declaration runs (a duplicate that never runs never fails). Shadowing in an inner scope is allowed. In the REPL, every submission shares one global scope, so redeclaring a name from an earlier submission is the same error. |
| Constant declaration | `DRAW A LINE IN THE SAND FOR <ident> AS <expr>` | Declares an immutable binding in the current scope. Same redeclaration rules. Only the **binding** is constant: a list held in a constant can still be changed with `SLIP` or index assignment. |
| Reassignment | `NEW SHIT HAS COME TO LIGHT FOR <ident> IT'S <expr>` | Updates the nearest enclosing mutable binding. Fails if the name is undefined or constant. See the `IT'S YOUR ROLL` special case below. |
| Index assignment | `NEW SHIT HAS COME TO LIGHT FOR <ident>[<index>] IT'S <expr>` | Mutates the list element at an integer index (one level of indexing only in v0.1). |
| Print (`stdout`) | `BLATHER <expr>` | Writes the display string of the value plus a newline. |
| Input (`stdin`, expression) | `WHERE'S THE FUCKING MONEY LEBOWSKI` | Reads one line from the input stream. Returns `NOSSING` at end of input. |
| `if` | `AM I WRONG THAT <cond>` | Opens a conditional block. |
| `else if` | `HAS IT EVER OCCURRED TO YOU THAT <cond>` | Optional chained branch (zero or more). |
| `else` | `PLAN B` | Optional fallback branch. |
| `while` loop | `I'M STAYING WHILE <cond>` | Repeats the body while `<cond>` is truthy. |
| `for-each` loop | `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER <ident> IN <expr>` | Iterates over list elements or string characters (UTF-16 code units, see §3 Values). The loop takes a **shallow snapshot** of the list when it starts, so adding, removing, or replacing elements inside the body doesn't affect the iteration. Nested lists in the snapshot are the same references, so changes made *inside* them are visible. Each iteration creates a **fresh mutable binding** for `<ident>` in a new scope, so closures capture that iteration's value. The body runs in that same scope, so declaring `<ident>` again directly in the body is the redeclaration error. |
| `break` / `continue` | `OVER THE LINE` / `NEXT FRAME` | Valid only inside a loop body, checked at parse time. A function body inside a loop does not count as inside the loop. |
| Function definition | `THIS IS WHAT HAPPENS WHEN YOU <ident>(p1, p2)` | Declares a lexically scoped closure as a **constant** binding in the current scope (so the redeclaration rule applies). Duplicate parameter names are a syntax error. Parameters are mutable variables, new in each call. The body may be empty. A call that reaches the closing `SHUT THE FUCK UP DONNY` without a return gives `NOSSING`. |
| Function call | `IT'S YOUR ROLL <callee>(a1, a2)` or `<callee>(a1, a2)` | Valid as an expression or a statement. |
| Expression statement | `<call>` | Only a call (with or without `IT'S YOUR ROLL`) may stand alone as a statement. Any other bare expression is a syntax error. |
| Return (value) | `THROWING ROCKS TONIGHT <expr>` | Returns a value from the enclosing function. Valid only inside a function body, checked at parse time. |
| Return (void) | `FUCK IT, LET'S GO BOWLING` | Returns `NOSSING` from the enclosing function. Same rule. |
| `try` / `catch` | `NOTHING IS FUCKED HERE` … `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <ident>` … `SHUT THE FUCK UP DONNY` | Exactly one catch clause is required. It catches `DudeRuntimeException` and binds `<ident>` (a fresh mutable binding in the catch scope) to a string: the **themed message without location** for runtime errors, or the thrown value's display string for `throw`. |
| `throw` | `YOU'RE ENTERING A WORLD OF PAIN <expr>` | Throws a catchable runtime error whose message is the display string of `<expr>`. |
| `assert` | `THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES <cond>` | Throws the assertion-failed runtime error if `<cond>` is falsy. |
| List append | `SLIP <expr> UNDER MY <ident>` | Appends the value of `<expr>` to the list in variable `<ident>`. Type error if it isn't a list. |
| Block terminator | `SHUT THE FUCK UP DONNY` | Closes every `if` chain, `while`, `for-each`, function, and `try/catch`. One terminator closes a whole `if` / `else if` / `else` chain and a whole `try` / `catch`. |

**`IT'S YOUR ROLL` after a reassignment target.** Longest-match lexing turns `IT'S YOUR ROLL` into one token, so in

```text
NEW SHIT HAS COME TO LIGHT FOR x IT'S YOUR ROLL f(1)
```

the separator `IT'S` isn't a separate token. After the target (`<ident>` or `<ident>[<index>]`), the parser accepts either:

* an `ItsSeparator` token followed by an expression, or
* an `ItsYourRoll` token, read as the separator followed by a call expression (the callee and the argument list must follow).

Both forms produce the same `AssignStmt` AST. This is the only place the parser splits a merged phrase token. After the split, the parser reads a **full expression** whose first primary is the prefixed call, so the rest of the line still counts:

| Source | Assigns |
| --- | --- |
| `... FOR x IT'S YOUR ROLL f(1)` | `f(1)` |
| `... FOR x IT'S YOUR ROLL f(1) PLUS 2` | `(f(1)) PLUS 2` |
| `... FOR x IT'S YOUR ROLL f(1)[0]` | `(f(1))[0]` |
| `... FOR x[0] IT'S YOUR ROLL f(1) PLUS 2` | `(f(1)) PLUS 2`, into `x[0]` |

Each line gives the same AST as its `IT'S IT'S YOUR ROLL ...` spelling.

### Operator Precedence (Lowest to Highest)

1. **Logical OR:** `OR MAYBE` / `||` *(short-circuiting, result is `FAR OUT` or `BUMMER`)*
2. **Logical AND:** `AND ALSO DUDE` / `&&` *(short-circuiting, result is `FAR OUT` or `BUMMER`)*
3. **Logical NOT (prefix):** `NOT` / `!`. This is looser than equality, so `NOT n IS 0` means `NOT (n IS 0)`, and `NOT NOT x` is allowed.
4. **Equality:** `IS` / `==`, `IS NOT` / `!=` (`IS NOT` is lexed as one token)
5. **Comparison:** `DRAWS MORE WATER THAN` / `>`, `DRAWS LESS WATER THAN` / `<`, `AT LEAST DRAWS AS MUCH WATER AS` / `>=`, `AT MOST DRAWS AS MUCH WATER AS` / `<=`
6. **Additive:** `PLUS` / `+` *(concatenates if either side is a string)*, `MINUS` / `-`
7. **Multiplicative:** `TIMES` / `*`, `DIVIDED BY` / `/`, `MODULO` / `%`
8. **Unary minus:** `-` / `MINUS` (prefix)
9. **Postfix:** `<expr>(args...)`, `<expr>[index]`
10. **Primary:** literals, identifiers, `(expr)`, list literals, `WHERE'S THE FUCKING MONEY LEBOWSKI`, `IT'S YOUR ROLL <callee>(args...)`

Equality and comparison do not chain: `a IS b IS c` and `a < b < c` are syntax errors. One comparison inside one equality is fine, because they are different levels: `a < b IS FAR OUT` means `(a < b) IS FAR OUT`.

Logical operators always return a Boolean based on truthiness: `42 AND ALSO DUDE "Hello"` is `FAR OUT`, and `0 OR MAYBE ""` is `BUMMER`. The right side runs only when it decides the result.

### Grammar (EBNF)

This grammar is the authority for what parses and how it groups. The tables above explain the vocabulary; if they and the grammar disagree, fix whichever is wrong in the same change. Quoted phrases are single tokens from the phrase table, written in canonical spelling (any case, optional commas, and curly apostrophes also match, per the Lexical Rules). `NL` is a `Newline` token. `IDENT`, `NUMBER`, and `STRING` are as in the Lexical Rules.

```ebnf
program        = { NL } , [ "THIS STORY I'M ABOUT TO UNFOLD" , eos ] ,
                 { statement , eos } ,
                 [ "WELP, THAT ABOUT DOES HER" , [ eos ] ] , EOF ;
eos            = NL , { NL } ;            (* may be omitted at the very end of input *)
block          = eos , { statement , eos } ;   (* may be empty; ends at the next
                                                  branch or closing keyword *)

statement      = varDecl | constDecl | assignment | print | ifStmt | whileStmt
               | forEach | funcDecl | return | tryStmt | throw | assert | append
               | "OVER THE LINE" | "NEXT FRAME" | callStmt ;

varDecl        = "MARK" , IDENT , "AS" , expression ;
constDecl      = "DRAW A LINE IN THE SAND FOR" , IDENT , "AS" , expression ;
assignment     = "NEW SHIT HAS COME TO LIGHT FOR" , IDENT , [ index ] ,
                 ( "IT'S" , expression
                 | "IT'S YOUR ROLL" (* split: see the special case above *) ) ;
print          = "BLATHER" , expression ;
ifStmt         = "AM I WRONG THAT" , expression , block ,
                 { "HAS IT EVER OCCURRED TO YOU THAT" , expression , block } ,
                 [ "PLAN B" , block ] ,
                 "SHUT THE FUCK UP DONNY" ;
whileStmt      = "I'M STAYING WHILE" , expression , block , "SHUT THE FUCK UP DONNY" ;
forEach        = "FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER" , IDENT , "IN" , expression ,
                 block , "SHUT THE FUCK UP DONNY" ;
funcDecl       = "THIS IS WHAT HAPPENS WHEN YOU" , IDENT ,
                 "(" , [ IDENT , { "," , IDENT } , [ "," ] ] , ")" ,
                 block , "SHUT THE FUCK UP DONNY" ;
return         = "THROWING ROCKS TONIGHT" , expression | "FUCK IT, LET'S GO BOWLING" ;
tryStmt        = "NOTHING IS FUCKED HERE" , block ,
                 "THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS" , IDENT , block ,
                 "SHUT THE FUCK UP DONNY" ;
throw          = "YOU'RE ENTERING A WORLD OF PAIN" , expression ;
assert         = "THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES" , expression ;
append         = "SLIP" , expression , "UNDER MY" , IDENT ;
callStmt       = postfix ;                (* the outermost node must be a call *)

expression     = logicalOr ;
logicalOr      = logicalAnd , { ( "OR MAYBE" | "||" ) , logicalAnd } ;
logicalAnd     = logicalNot , { ( "AND ALSO DUDE" | "&&" ) , logicalNot } ;
logicalNot     = ( "NOT" | "!" ) , logicalNot | equality ;
equality       = comparison , [ ( "IS" | "==" | "IS NOT" | "!=" ) , comparison ] ;
comparison     = additive , [ compareOp , additive ] ;
compareOp      = "DRAWS MORE WATER THAN" | ">" | "DRAWS LESS WATER THAN" | "<"
               | "AT LEAST DRAWS AS MUCH WATER AS" | ">="
               | "AT MOST DRAWS AS MUCH WATER AS" | "<=" ;
additive       = multiplicative , { ( "PLUS" | "+" | "MINUS" | "-" ) , multiplicative } ;
multiplicative = unary , { ( "TIMES" | "*" | "DIVIDED BY" | "/" | "MODULO" | "%" ) , unary } ;
unary          = ( "MINUS" | "-" ) , unary | postfix ;
postfix        = primary , { arguments | index } ;
arguments      = "(" , [ expression , { "," , expression } , [ "," ] ] , ")" ;
index          = "[" , expression , "]" ;
primary        = NUMBER | STRING | "FAR OUT" | "BUMMER" | "NOSSING" | IDENT
               | "(" , expression , ")" | list
               | "WHERE'S THE FUCKING MONEY LEBOWSKI" | prefixedCall ;
list           = [ "OUR MOST MODESTLY PRICED RECEPTACLE" ] ,
                 "[" , [ expression , { "," , expression } , [ "," ] ] , "]" ;
prefixedCall   = "IT'S YOUR ROLL" , ( IDENT | "(" , expression , ")" ) , arguments ;
```

Notes: binary operators are left-associative and parsed with loops, not recursion. A callee can be any postfix expression (`f(1)(2)` and `fns[0](3)` are fine); the `IT'S YOUR ROLL` prefix takes an identifier or a parenthesized expression, and postfix operators may follow its argument list. The index target of an assignment is one level deep in v0.1. Parentheses only group and leave no node in the tree, so `(f(1))` is a call and may stand alone as a statement.

**Accepted examples** (grouping shown with parentheses; Step 4 fixes the exact `AstPrinter` format):

| Source | Groups as |
| --- | --- |
| `NOT n IS 0` | `NOT (n IS 0)` |
| `NOT NOT x` | `NOT (NOT x)` |
| `a < b IS FAR OUT` | `(a < b) IS FAR OUT` |
| `a IS b < c` | `a IS (b < c)` |
| `a OR MAYBE b AND ALSO DUDE c` | `a OR MAYBE (b AND ALSO DUDE c)` |
| `- 2 TIMES 3` | `(-2) TIMES 3` |
| `a MINUS MINUS b` | `a MINUS (MINUS b)` |
| `1 MINUS 2 MINUS 3` | `(1 MINUS 2) MINUS 3` |
| `f(1)(2)[0]` | `((f(1))(2))[0]` |
| `IT'S YOUR ROLL f(1)[0]` | `(f(1))[0]` |
| `[1, 2][0]` | index `0` of the list `[1, 2]` |
| `f(1, 2,)` | call with two arguments |
| `x IS NOT FAR OUT` | `x IS NOT (FAR OUT)` (`IS NOT` is one token) |

**Rejected examples** (all syntax errors, reported before anything runs):

| Source | Why |
| --- | --- |
| `a IS b IS c` | Equality doesn't chain |
| `a < b < c` | Comparison doesn't chain |
| `x PLUS 1` (as a statement) | Only a call may stand alone |
| `f(1)[0]` (as a statement) | The outermost node is an index, not a call |
| `f(,)` | Empty argument before a comma |
| `AM I WRONG THAT` followed by a newline | Missing condition |
| `[1, 2)` | Mismatched closing bracket |
| `NEW SHIT HAS COME TO LIGHT FOR x[0][1] IT'S 2` | Index assignment is one level deep |
| `THIS IS WHAT HAPPENS WHEN YOU f(a, a)` | Duplicate parameter |
| `WELP,, THAT ABOUT DOES HER` | Two commas don't match the phrase |

### Values, Truthiness, and Equality

* **Types:** Number (`double`), String, Bool, Null, List, Function, BuiltIn.
* **Falsy values:** `BUMMER`, `NOSSING`, `0` (`0.0` and `-0.0`), `""`, NaN, and an empty list `[]`. Everything else is truthy.
* **Equality (`IS` / `IS NOT`):** No type coercion (`1 IS "1"` is `BUMMER`). Primitives compare by value (NaN never equals anything). Lists compare structurally. Functions and built-ins compare by reference. Structural comparison is **cycle-safe**: a pair of lists already being compared counts as equal. Comparing lists nested deeper than `MaxValueDepth` raises the nesting-depth error.
* **Comparison operators:** Number with number, or string with string (ordinal, `StringComparison.Ordinal`). Any other mix is a type mismatch.
* **Arithmetic:** `PLUS` concatenates if either side is a string, using display strings. Otherwise both sides must be numbers. `MINUS`, `TIMES`, `DIVIDED BY`, and `MODULO` require numbers. `MODULO` follows C# `%` (the result takes the sign of the dividend). Division or modulo by `0` is the division-by-zero error.
* **Lists:** Lists are **mutable and shared by reference**. Assigning a list or passing it to a function aliases it.
* **Strings and Unicode:** A string is a sequence of UTF-16 code units, like a .NET `string`. `STRANDS`, indexing, and `for-each` all count and step by code units, so `STRANDS("😀")` is `2`. This keeps all three consistent; grapheme-aware strings can come in a later version.
* **Indexing:** `list[i]` and `string[i]` need an integral number `i` with `0 <= i < length`. A non-integral index is a type mismatch, and an index outside the range (including a negative one) is out of bounds. String indexing returns a one-code-unit string. Strings are immutable, so index assignment on a string is a type mismatch.
* **Evaluation order:** Always left to right. Binary operands run left then right (except where short-circuiting skips the right side). In a call, the callee runs first, then the arguments from left to right. In `a[i]`, `a` runs before `i`. In index assignment, the index runs before the new value. A statement that declares or changes a name runs all its expressions first, and only then looks the name up and checks it (already declared, undefined, constant, or not a list). This covers declarations, reassignment, index assignment, and `SLIP <expr> UNDER MY <ident>`. Type, range, and division-by-zero checks run after all operands of the operation.
* **Display (`ToDisplayString()`), always with `CultureInfo.InvariantCulture`:**
  * Numbers use the shortest round-trip form, so whole numbers have no decimal point (`1`, `-3`, `3.14`, `0.1`). They are always plain digits, never an exponent (`1000000000000000000000`, not `1E+21`). Special values print as `NaN`, `Infinity`, and `-Infinity`. Negative zero prints as `0` (.NET would print `-0`, so handle it explicitly).
  * Strings print raw (no quotes) at top level, and quoted with escapes inside lists. Curly double quotes are escaped there too (`\“` and `\”`), because either one can close a string.
  * Bools print as `FAR OUT` / `BUMMER`, and null prints as `NOSSING`.
  * Lists print as `[1, "two", FAR OUT]`. A list that contains itself prints the inner reference as `[...]`. A list nested deeper than `MaxValueDepth` (see Limits) raises the nesting-depth error instead of printing. A list with more than `MaxDisplayElements` elements in total is cut short and ends with `...` (see Limits).
  * Functions print as `<function name>`, and built-ins as `<built-in NAME>`.

### Scoping

* Built-ins live in a root scope as constants. The program runs in a global scope that is a child of the root, so user code may shadow a built-in name.
* Each block (`if` branch, loop body, function body, try body, catch body) creates a new scope. A `for-each` variable, a function's parameters, and a catch variable belong to the scope of their body, so the body can't declare the same name again except in a nested block.
* Closures capture their defining scope by reference. Mutual recursion works as long as both functions are declared before the first call runs.

### Built-in Standard Library

| Function | Signature | Behavior |
| --- | --- | --- |
| `WHITE_RUSSIAN` | `(value)` | Returns the display string of any value. |
| `BONES_OR_CLAMS` | `(value)` | Converts a number, numeric string, or bool (`1` / `0`) to a number. A numeric string has the same shape as a number literal with an optional leading `-` or `+`, and spaces, tabs, and line breaks may surround it (no other whitespace, as in source code). Exponents (`"1e3"`), thousands separators, `"Infinity"`, `"NaN"`, and values too large for a finite `double` are type mismatches. Anything else is a type mismatch too. |
| `STRANDS` | `(value)` | Returns the length of a string or list. Anything else is a type mismatch. |
| `SOMETIMES_YOU_EAT_THE_BAR` | `(min, max)` | Returns a random integer in `[min, max]`, both ends included. Both must be integral, within ±2^53 (±9007199254740992, the range where every integer is exact in a `double`), and `min <= max`, otherwise type mismatch. Uses the injected `Random` (`NextInt64(min, max + 1)`, which can't overflow in that range). |
| `SHOMER_SHABBAS` | `(ms)` | Sleeps for `ms` milliseconds through the injected `Sleep` delegate. `ms` must be an integer from `0` to `2147483647` (`int.MaxValue`, about 24.8 days), otherwise type mismatch. Returns `NOSSING`. |

### Required Error Message Templates

Every diagnostic has a `SourceSpan` (`Line`, `Column`, `Length`, all 1-based except length). The CLI prints `"{file}:{line}:{column}: {message}"` to **stderr**. The catch variable gets `{message}` only.

**Syntax errors (reported before anything runs):**

* **General syntax error:** `Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})`. This covers unexpected tokens and characters, unterminated strings and block comments, bad escapes, mismatched brackets, number literals too large to represent, misplaced bookends, chained comparisons, bare non-call expression statements, duplicate parameters, and source nested deeper than `MaxParseDepth` (detail `Nested deeper than {max} levels`).
* **Lexical errors:** the general template with one of these details:

  | Problem | Detail | Located at |
  | --- | --- | --- |
  | Unexpected character | `Unexpected character '@'`, or its code point if it is invisible (`Unexpected character U+00A0`) | The character |
  | Unterminated string | `Missing closing quote for this string` | The opening quote |
  | Comment after code on its line | `REM only starts a comment at the beginning of a line` | `REM` |
  | Unknown escape | `Unknown escape '\q'` | The backslash |
  | Bracket never closed | `Missing ']' for the '[' opened at line {line}` | The opening bracket |
  | Mismatched closing bracket | `Expected ']' to close the '[' opened at line {line}, but found ')'` | The closing bracket |
  | Closing bracket with nothing open | `Found ')' with no '(' to close` | The closing bracket |
  | Number literal too large | `Number is too large` | The number |
  | Word touching a number | `Unexpected 'PLUS' right after a number` | The word |

* **Parser errors:** the general template with one of these details:

  | Problem | Detail | Located at |
  | --- | --- | --- |
  | Wrong or missing token | `Expected {expected}, but found {found}`, such as `Expected a value, but found 'PLUS'`. `{expected}` is `a value`, `a name`, `a statement`, `the end of the line`, or the phrase or symbol in quotes. `{found}` is the token in quotes, `the end of the line`, or `the end of the input` | The token found |
  | Statement that starts with an expression other than a call, followed by something that can't continue it (`print x`) | `Expected a statement, but found {first token}`, because the first word is usually the mistake | The start of the statement |
  | Chained equality or comparison | `Comparisons can't be chained` | The second operator |
  | Bare expression that isn't a call | `Only a call can stand alone as a statement` | The start of the statement |
  | Duplicate parameter | `Duplicate parameter '{name}'` | The repeated name |
  | Misplaced start bookend | `'THIS STORY I'M ABOUT TO UNFOLD' must be the first statement` | The bookend |
  | Misplaced end bookend | `'WELP, THAT ABOUT DOES HER' must be the last statement` | The bookend |
  | Terminator with nothing open | `Found 'SHUT THE FUCK UP DONNY' with no block to close` | The terminator |
  | Stray `else`, `else if`, or `catch` | `Found '{keyword}' with no '{opener}' waiting for it` | The stray phrase |
  | Host stack runs low while parsing | `Nested too deeply` | Where parsing stopped |

* **Unterminated block:** the general template with detail `Missing SHUT THE FUCK UP DONNY for the block opened at line {line}`, located at the opener. When several blocks are open at the end of the input, only the innermost is reported. A branch or `catch` that belongs to a block further out also ends the blocks inside it, which are then unterminated. So does a `WELP, THAT ABOUT DOES HER` on the last line: it is in its place, so only the missing terminator is reported.
* **Break/continue outside a loop:** `You're not even bowling, Dude. '{keyword}' only works inside a loop.`
* **Return outside a function:** `This is a very complicated case, Maude. '{keyword}' only works inside a function.`

**Reporting syntax errors:** every bad statement is reported, in source order. After an error the rest of that line is skipped, and the body of a block with a bad first line still belongs to that block. Nesting past `MaxParseDepth` stops parsing. If the lexer found errors, only those are reported, except that an unclosed bracket or comment is reported together with any parser errors before the end of the input. Keyword phrases in messages (`{keyword}`, `{expected}`, `{found}`) always use their canonical spelling, however they were typed; symbols, names, and literals appear as written.

**Runtime errors (`DudeRuntimeException`, catchable):**

* **Undefined variable:** `Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.`
* **Redeclaration in the same scope:** `That's just, like, your opinion, man. '{name}' is already declared in this scope.` (Runtime only. The parser never reports it, so a `try`/`catch` around the duplicate always gets to catch it.)
* **Reassigning a constant:** `Across this line you do not cross, Dude! '{name}' was drawn in the sand.`
* **Division/modulo by zero:** `Mark it zero! Division by zero—you're entering a world of pain.`
* **Type mismatch:** `Obviously you're not a golfer. {detail}`, with one of these details:

  | Problem | Detail |
  | --- | --- |
  | `MINUS`, `TIMES`, `DIVIDED BY`, or `MODULO` without two numbers | `'{operator}' needs two numbers, but got {left} and {right}.` |
  | `PLUS` with neither two numbers nor a string | `'PLUS' needs two numbers or at least one string, but got {left} and {right}.` |
  | Comparison of anything but two numbers or two strings | `'{operator}' needs two numbers or two strings, but got {left} and {right}.` |
  | Unary minus on a non-number | `'MINUS' needs a number, but got {value}.` |
  | Index that isn't a whole number | `An index must be a whole number, but got {value}.`, with the number itself if it is one (`but got 1.5.`) |
  | Indexing something else than a list or string | `Only a list or a string can be indexed, but got {value}.` |
  | Index assignment to something else than a list | `Only a list's elements can be changed, but '{name}' is {value}.` |
  | `for-each` over something else than a list or string | `Only a list or a string can be looped over, but got {value}.` |
  | `SLIP` into something else than a list | `Only a list can be appended to, but '{name}' is {value}.` |
  | `STRANDS` of something else than a list or string | `'STRANDS' needs a list or a string, but got {value}.` |
  | `BONES_OR_CLAMS` of something else than a number, string, or Boolean | `'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got {value}.` |
  | `BONES_OR_CLAMS` of a string that isn't a number | `'BONES_OR_CLAMS' can't read {text} as a number.`, with the string in quotes as it displays inside a list (`can't read "1e3" as a number.`) |
  | `SOMETIMES_YOU_EAT_THE_BAR` bound that isn't a whole number within ±2^53 | `'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got {value}.`, with the number itself if it is one |
  | `SOMETIMES_YOU_EAT_THE_BAR` with `min > max` | `'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got {min} and {max}.` |
  | `SHOMER_SHABBAS` time that isn't a whole number in range | `'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got {value}.`, with the number itself if it is one |

  `{left}`, `{right}`, and `{value}` name the type: `a number`, `a string`, `a Boolean`, `NOSSING`, `a list`, `a function`, or `a built-in`. `{operator}` is always the phrase, even if the symbol was typed.
* **Index out of bounds:** `Over the line, Smokey! Index {index} is out of bounds.`
* **Wrong argument count:** `What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.` `{name}` is the name the function was declared with, even when it is called through another variable.
* **Calling non-function:** `Forget it, Donny. You're out of your element—'{name}' is not callable.` A callee that isn't a plain name, as in `5(1)` or `fns[0](1)`, is named by its type without quotes: `You're out of your element—a number is not callable.`
* **Failed assert:** `Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.`
* **Stack overflow guard:** `Nothing is fucked?! Maximum recursion depth ({max}) exceeded.`
* **Nesting-depth guard:** `Nothing is fucked?! Maximum nesting depth ({max}) exceeded.` Raised when displaying or comparing values nested deeper than `MaxValueDepth`, and by the host-stack backstop (see Limits).
* **String-length guard:** `Nothing is fucked?! Maximum string length ({max}) exceeded.` Raised when `PLUS` or a list's display string would make a string longer than `MaxStringLength` (see Limits).

**Where runtime errors point:**

| Error | Located at |
| --- | --- |
| Wrong operand types, division or modulo by zero, the nesting-depth guard from `PLUS`, `IS`, or `IS NOT`, and the string-length guard from `PLUS` | The operator |
| Undefined variable, redeclaration, reassigning a constant, and `SLIP` or index assignment to a variable that doesn't hold a list | The name |
| Index that isn't a whole number or is out of bounds | The index |
| Value that can't be indexed, looped over, or (past the nesting limit) printed or thrown, or whose display string would be too long to print or throw | That value |
| Wrong argument count, calling a non-function, the stack overflow guard, and `SOMETIMES_YOU_EAT_THE_BAR` with `min > max` | The start of the call |
| Any other bad argument to a built-in, including the nesting-depth and string-length guards from `WHITE_RUSSIAN` | That argument |
| Failed assert and `throw` | The start of the statement |
| The nesting-depth guard from the host-stack backstop (see Limits) | The statement or expression that was about to run |

An index or value that is itself an operation is located at its operator. Calls and indexing have no operator, so `x[0][1]` is located at its first token, `x`, when `x[0]` can't be indexed.

All templates live as constants in one class (`Diagnostics/Messages.cs`) so tests and docs can refer to them.

### Limits

Every recursive part of the implementation has a limit, so hostile or accidental input produces a themed error instead of crashing the process. The defaults live in `Runtime/DudeLimits.cs`.

| Limit | Default | What counts | Error |
| --- | ---: | --- | --- |
| `MaxCallDepth` | 512 | Active Dudelang function calls (user functions and built-ins). Incremented on entry, decremented on every exit, including exits by exception. | Stack overflow guard (runtime, catchable) |
| `MaxParseDepth` | 256 | Nesting in source: each `(` group, list literal, argument list, index, prefix operator (`NOT`, `!`, unary minus), and block body adds one level while the parser is inside it. Long binary chains like `1 PLUS 2 PLUS 3 ...` add nothing, because they're parsed with loops. | General syntax error, at the token that goes too deep |
| `MaxValueDepth` | 128 | List nesting while displaying or comparing values. Cycles are handled separately (`[...]` and "already being compared"). | Nesting-depth guard (runtime, catchable) |
| `MaxStringLength` | 1,000,000 | UTF-16 code units (what `STRANDS` counts) in a string made by `PLUS`, or in the display string of a list. | String-length guard (runtime, catchable) |
| `MaxDisplayElements` | 10,000 | List elements written into one display string, counted across all nested lists (a nested list is itself one element of its parent). | None. The text stops there and ends with `...`, with no closing brackets. |

`MaxDisplayElements` exists because a few shared lists can stand for an astronomical number of elements: `x = [x, x]` repeated 100 times would take 2^100 steps to print. Exactly 10,000 elements print in full. It applies wherever a display string is used (printing, `PLUS` with a string, `WHITE_RUSSIAN`, `throw`), it never changes the list itself, and anything after the cut isn't visited, so it can't raise the nesting-depth error.

**String length (decided in Step 10A):** without a maximum, a program that keeps doubling a string (`s PLUS s` in a loop) would end in a .NET `OverflowException` that it can't catch. The limit applies wherever a program can make a longer string: `PLUS`, and the display string of a list (printing, `PLUS` with a string, `WHITE_RUSSIAN`, `throw`). A string of exactly `MaxStringLength` code units is allowed, and one more fails. A string or number shown on its own is never longer than the value itself, so only lists are checked when displayed. String literals in source are not limited, and neither are error messages that quote a value; such a string can still be printed, but `PLUS` can't make it any longer.

Exactly 512 active calls is allowed, and the 513th fails. All counters return to their starting value after any error, so a REPL session or a `try`/`catch` can keep going.

There is no separate evaluation counter: bracket, prefix-operator, and block nesting is bounded by `MaxParseDepth`, and calls are bounded by `MaxCallDepth`. Chains are the exception: `1 PLUS 1 PLUS ...`, `a OR MAYBE b OR MAYBE ...`, and `f()()()...` add no parse depth, but their tree nests to the left without limit. Every walker over the tree (`AstPrinter`, the evaluator) must therefore follow the left side of a chain with a loop, not recursion, so that a long chain that parses also prints and runs. As a **host backstop**, every recursive walker (parser, `AstPrinter`, evaluator, display, equality) calls `RuntimeHelpers.EnsureSufficientExecutionStack()` on entry. If the real stack runs low before a limit is hit, the resulting `InsufficientExecutionStackException` becomes the general syntax error (while parsing) or the nesting-depth guard (while running). Unlike a stack overflow, it can be caught, so the process survives on every platform whatever its stack size.


### Reference Sample Program (`examples/fizzbuzz.dude`)

```text
THIS STORY I'M ABOUT TO UNFOLD

REM A function to run FizzBuzz Lebowski-style
THIS IS WHAT HAPPENS WHEN YOU fizzbuzz(limit)
    MARK n AS 1

    I'M STAYING WHILE n AT MOST DRAWS AS MUCH WATER AS limit
        AM I WRONG THAT (n MODULO 15) IS 0
            BLATHER "THE DUDE ABIDES"
        HAS IT EVER OCCURRED TO YOU THAT (n MODULO 3) IS 0
            BLATHER "DUDE"
        HAS IT EVER OCCURRED TO YOU THAT (n MODULO 5) IS 0
            BLATHER "ABIDES"
        PLAN B
            BLATHER n
        SHUT THE FUCK UP DONNY

        NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
    SHUT THE FUCK UP DONNY
SHUT THE FUCK UP DONNY

IT'S YOUR ROLL fizzbuzz(15)

WELP, THAT ABOUT DOES HER
```

### Conformance Samples

Small programs with agreed results, so every step works toward the same behavior. Step 7 turns each one into an end-to-end test.

**C1: merged call prefix followed by more expression.** Prints `12`.

```text
THIS IS WHAT HAPPENS WHEN YOU f(n)
    THROWING ROCKS TONIGHT n TIMES 10
SHUT THE FUCK UP DONNY
MARK x AS 0
NEW SHIT HAS COME TO LIGHT FOR x IT'S YOUR ROLL f(1) PLUS 2
BLATHER x
```

**C2: redeclaration is caught at runtime.** Prints `That's just, like, your opinion, man. 'x' is already declared in this scope.`

```text
NOTHING IS FUCKED HERE
    MARK x AS 1
    MARK x AS 2
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    BLATHER err
SHUT THE FUCK UP DONNY
```

**C3: logic, display, and constant lists.** Prints `FAR OUT`, `0`, `[1, "two", BUMMER]`, and `[1, "two", BUMMER, 4]` on four lines.

```text
BLATHER 42 AND ALSO DUDE "Hello"
BLATHER -0.0
DRAW A LINE IN THE SAND FOR stuff AS [1, "two", NOT FAR OUT]
BLATHER stuff
SLIP 4 UNDER MY stuff
BLATHER stuff
```

**C4: rejected before running.** Prints nothing to stdout. The CLI reports the general syntax error (chained comparison) at line 2 and exits with code `1`; the first line never runs.

```text
BLATHER "never printed"
BLATHER 1 IS 1 IS 1
```

## 4. Architecture & Design Decisions

### Project Structure

```text
global.json
.github/workflows/
└── ci.yml                            # Build + test on Linux, Windows, macOS
src/
├── Directory.Build.props
├── Directory.Packages.props
├── Dudelang.slnx
├── Dudelang.Core/
│   ├── Diagnostics/
│   │   ├── SourceSpan.cs
│   │   ├── DudeError.cs
│   │   ├── DudeException.cs          # Base + DudeSyntaxException, DudeRuntimeException
│   │   └── Messages.cs               # Every themed template as a constant
│   ├── Lexing/
│   │   ├── TokenType.cs
│   │   ├── Token.cs
│   │   ├── PhraseTable.cs            # Longest-match multi-word keyword definitions
│   │   ├── LexResult.cs              # Tokens + errors + IsIncomplete (for the REPL)
│   │   └── Lexer.cs
│   ├── Parsing/
│   │   ├── Expr.cs                   # Sealed record hierarchy
│   │   ├── Stmt.cs                   # Sealed record hierarchy
│   │   ├── AstPrinter.cs             # Canonical S-expression dump (tests + --ast)
│   │   ├── ParseResult.cs            # Program + errors + IsIncomplete (for the REPL)
│   │   └── Parser.cs                 # Recursive-descent parser
│   └── Runtime/
│       ├── DudeLimits.cs             # Default depth and display limits
│       ├── DudeValue.cs              # Sealed class hierarchy with explicit equality
│       ├── DudeEnvironment.cs        # Lexical scope chain with mutability tracking
│       ├── BuiltIns.cs               # Standard library registration
│       ├── ExecResult.cs             # Normal / Break / Continue / Return + value
│       ├── InterpreterOptions.cs     # Output, Input, Random, Sleep, MaxCallDepth, MaxParseDepth
│       ├── Interpreter.cs            # Tree-walking evaluator
│       └── DudeRunner.cs             # Runs the interpreter on a large-stack thread
├── Dudelang.Cli/
│   ├── Program.cs                    # Thin Main → CliApp.Run
│   ├── CliApp.cs                     # Run(args, stdin, stdout, stderr) → exit code
│   └── Repl.cs                       # Multi-line REPL over TextReader/TextWriter
└── Dudelang.Tests/
    ├── ValueTests.cs
    ├── LexerTests.cs
    ├── ParserTests.cs
    ├── InterpreterTests.cs
    ├── ErrorMessageTests.cs
    ├── CliTests.cs
    ├── ReplTests.cs
    ├── EndToEndExampleTests.cs       # Examples + §3 conformance samples
    └── StressTests.cs                # Step 10A: limits, randomized and child-process probes
examples/
├── hello.dude
├── fizzbuzz.dude
├── bowling_score.dude
└── nihilists_try_catch.dude
docs/man/
├── README.md                         # Manual index (the root README already links here)
└── LANGUAGE-REFERENCE.md
```

### Critical Implementation Details

1. **Multi-word keyword lexing (`PhraseTable` + `Lexer`):**
   * Normalize curly quotes while matching, as described in §3.
   * Try phrase matching **only at the start of a word**: the previous character is the start of the line, whitespace, or punctuation that isn't part of an identifier.
   * Check for a `REM` comment **before** phrase matching.
   * Sort all keywords in `PhraseTable` by **descending word count, then descending character length** (longest match first).
   * Match phrases **case-insensitively**, collapsing runs of spaces and tabs between words (never across newlines). Require a **word boundary** at the end of a phrase, so `IS` never matches the start of `ISLAND`.
   * Keep apostrophes and commas inside keyword phrases (`I'M`, `I'LL`, `IT'S`, `WHERE'S`, `LET'S`, `YOU'RE`, `WELP,`, `FUCK IT,`, `THIS IS NOT NAM,`). Commas inside phrases are **optional** when matching, following the one-comma rule in §3.
   * A comment between two words stops phrase matching; never skip a comment to continue a phrase.
   * Keep a stack of open `(`/`[` with their spans. Suppress `Newline` tokens while it isn't empty, and report a mismatched or unopened closer as a syntax error.
   * Compare keywords with `StringComparison.OrdinalIgnoreCase` (never the current culture), so Turkish casing can't break `IS` or `IN`.
   * Return a `LexResult` that includes `IsIncomplete`. It is true when input ends inside a block comment or inside open brackets, so the REPL can tell "keep typing" apart from "real error".
   * `PhraseTable` tests check the table itself: no duplicate phrases, every phrase that is a word-prefix of another is on an explicit allowlist (`IS` / `IS NOT`, `IT'S` / `IT'S YOUR ROLL`, plus any others found, each documented in §7), and every single-word keyword appears in the §7 reserved list. A failure names the shortest conflicting input.
2. **Parser:**
   * Keep a loop-depth counter and a function-depth counter (a function body resets loop depth to 0). Use them to report break/continue/return errors at parse time.
   * Follow the §3 grammar production for production. Every accepted and rejected example in §3 becomes a `ParserTests` case.
   * Handle the `ItsYourRoll`-after-target special case in one helper, `ParseAssignmentValue()`, which then parses a full expression (see the table in §3).
   * Report unterminated blocks at the opener's span.
   * Track nesting depth against `MaxParseDepth` (§3 Limits) and call `RuntimeHelpers.EnsureSufficientExecutionStack()` in each recursive method.
   * Return a `ParseResult` whose `IsIncomplete` is true when the **only** problem is that input ended inside an open block (no `SHUT THE FUCK UP DONNY` yet) or the lexer reported `IsIncomplete`. Any other error makes it false.
   * Same-scope redeclaration is **not** checked here (it's a runtime error).
   * Add `ParserTests` cases for every row of the `IT'S YOUR ROLL` table in §3, each compared with its `IT'S IT'S YOUR ROLL` spelling, plus `NOT` precedence.
3. **Control flow (`ExecResult`):**
   * `Execute(Stmt)` returns an `ExecResult` (`Normal`, `Break`, `Continue`, `Return` with a value). Loops consume `Break`/`Continue`, functions consume `Return`, and blocks pass anything that isn't `Normal` up to their parent. No exceptions are used for normal control flow.
   * Only `DudeRuntimeException` is caught by `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <err>`. Unexpected .NET exceptions are host bugs and are never caught by Dudelang code.
4. **Call depth and stack safety:**
   * `Interpreter` tracks call depth (default `MaxCallDepth = 512`) and throws the stack-overflow-guard error when it's exceeded. The counter is decremented in a `finally`, so it recovers after errors.
   * Display and `ValueEquals` track list depth against `MaxValueDepth`, and every recursive walker calls `RuntimeHelpers.EnsureSufficientExecutionStack()` (§3 Limits).
   * `DudeRunner.Run(...)` runs parsing and interpretation on a dedicated `Thread` with a 64 MB stack and returns the result or the exception to the caller. The CLI, REPL, and tests all go through `DudeRunner`. The big stack keeps the limits from tripping early; the backstop, not the stack size, is what guarantees the process survives. Step 10A measured real stack use (`StackHeadroomTests.MeasureStackUse`, which CI runs on all three platforms and prints): on macOS arm64, Debug, each limit on its own needs at most 1.34 MB (512 active calls; 256 levels of source nesting need 0.33 to 0.73 MB; 128-deep display and equality need 0.27 MB), so 64 MB stays. Limits combined can need more: 512 calls that each nest 100 unary minuses need 43 MB, and with 250 they end in the nesting-depth error. A test keeps every single limit within 8 MB on every platform.
   * Tests: recursion to depth 500 and exactly 512 succeeds, depth 513 yields the guard message, and a normal recursion right after the guard error succeeds again, all run under xUnit. Parse depth 256 parses and 257 fails. A list nested 128 deep displays and 129 raises the nesting-depth guard. `--ast` gets its own deep-nesting test.
5. **AST and value equality:**
   * Record equality compares collections by reference, so tests never compare ASTs with `Assert.Equal(recordA, recordB)`. They compare `AstPrinter.Print(ast)` against an expected S-expression string. `--ast` prints the same format.
   * The format is one S-expression per statement, with bodies indented two spaces, `\n` line breaks on every platform, and no final line break. Operators print as their symbols (`-` with one operand is unary minus), names print bare, strings print quoted with escapes, and the fixed values print as `#true`, `#false`, and `#null` because `true` is a valid name. Bookends, parentheses, and which spelling was used don't show. For example:

     ```text
     (program
       (function f (a b)
         (if
           (when (== a 0)
             (return b))
           (else
             (return (call f (- a 1) b)))))
       (assign-index x 0 (call f 1 2)))
     ```

     The other forms are `var`, `const`, `assign`, `print`, `while`, `for-each`, `break`, `continue`, `(try (do ...) (catch e ...))`, `throw`, `assert`, `append`, `list`, `index`, and `(read-line)`.
   * `DudeValue` is a sealed class hierarchy with explicit `DudeValue.ValueEquals(a, b)` (cycle-safe, as in §3). Built-in record equality isn't used for values.
6. **CLI and REPL (`CliApp`, `Repl`):**
   * `CliApp.Run(string[] args, TextReader stdin, TextWriter stdout, TextWriter stderr)` returns the exit code. `Program.Main` only wires up the real console. On Windows it reads and writes redirected streams as UTF-8 and a console window as Unicode, without changing the console's code page, so the em-dash in two messages survives.
   * Commands: `dudelang run <file.dude>`, `dudelang <file.dude>`, `--tokens`, `--ast`, and no arguments to start the REPL. Exit codes: `0` success, `1` Dudelang error (syntax or runtime), `2` usage error or file not found.
   * After each line, the REPL lexes and parses the whole buffer and sorts it into one of three results. Counting block openers alone isn't enough: `AM I WRONG THAT` with no condition would wait forever, and `[1, 2)` would look balanced.

     | Result | When | REPL action |
     | --- | --- | --- |
     | Complete | It parses with no errors | Run it in the session environment, then clear the buffer |
     | Incomplete | `ParseResult.IsIncomplete` (open block, open bracket, or open block comment, and nothing else wrong) | Show `... > ` and keep the buffer |
     | Invalid | Any other syntax error | Print the diagnostics, clear the buffer, keep the session. Leave out the errors for a block, bracket, or block comment that is still open, because the entry wasn't finished |

     Because it uses the real lexer and parser, keywords inside strings and comments never matter. An unfinished block comment asks for more lines in the REPL but is a syntax error at the end of a file.
   * The REPL keeps one interpreter environment for the whole session. Runtime errors are printed and the session continues. Side effects that finished before an error (assignments, `SLIP`, output) stay; submissions aren't transactional.
   * Commands, each recognized only as a whole line: `.exit` or `WELP, THAT ABOUT DOES HER` (in any spelling the lexer accepts for the phrase, with comments allowed on the line) ends the session, even in the middle of a pending submission (which is discarded). `.cancel` discards the pending submission and returns to the normal prompt without touching session state. End of input (Ctrl+D / Ctrl+Z) with a pending submission reports it the way the end of a file would, then ends the session with exit code `0`. Other dot-commands (`.help`, `.vars`, `.reset`) are out of scope for v0.1.

### Alternatives Considered

* **Tree-walking interpreter (chosen):** The fastest route to a working, debuggable language with rich source-span errors and an interactive REPL. It cleanly separates the front end (`Lexing`/`Parsing`) from execution (`Runtime`), so a bytecode VM or C# transpiler can be added later without changing the grammar.
* **Bytecode VM / C# transpiler (deferred):** More up-front complexity and slower iteration while the verbose grammar is still changing.
* **Signal exceptions for control flow (rejected):** Simple, but .NET exceptions are expensive in hot loops. `ExecResult` is just as simple.

## 5. Ordered Implementation Steps

Each step ends with `dotnet build src/Dudelang.slnx` and `dotnet test src/Dudelang.slnx` green and zero warnings.

1. **Step 1 — Solution Scaffold**
   * Create `global.json`, `src/Directory.Build.props`, `src/Directory.Packages.props`, `src/Dudelang.slnx`, the three `.csproj` files (Core, Cli referencing Core, Tests referencing Core and Cli), and `.github/workflows/ci.yml` (§2). Add one smoke test so `dotnet test` has something to run.
   * *Done when:* build and test succeed with 0 warnings, the smoke test passes, and CI is green on all three platforms for the Step 1 PR.
2. **Step 2 — Diagnostics & Runtime Value Model**
   * Implement `SourceSpan`, `DudeError`, `DudeSyntaxException`, `DudeRuntimeException`, `Messages`, `DudeLimits`, and the `DudeValue` hierarchy with `ToDisplayString()`, `IsTruthy()`, and cycle-safe, depth-limited `ValueEquals`. These exception types are the ones every later step throws.
   * *Done when:* `ValueTests` cover truthiness (including `-0.0` and NaN), equality (including no coercion, cycles, and the `MaxValueDepth` boundary), and display (whole numbers, decimals, `-0` as `0`, NaN/Infinity, nested and self-containing lists, the `MaxValueDepth` boundary). Display tests run under invariant, `de-DE`, `fr-FR`, and `tr-TR`, and each culture test first checks that the host itself formats `3.14` as `3,14` (for `de-DE` and `fr-FR`), so the test proves something.
3. **Step 3 — Lexer & Multi-Word Phrase Table**
   * Implement `TokenType`, `Token`, `PhraseTable`, `LexResult`, and `Lexer`, covering comments, strings/escapes, numbers, symbols, identifiers, all multi-word keywords, smart-quote normalization, mixed string delimiters, the one-comma rule, comments ending phrases, the bracket stack, and `IsIncomplete`.
   * *Done when:* `LexerTests` pass for every keyword and operator alias, word-boundary edge cases (`ISLAND`, `NOTHINGNESS`, `NOTE`), mixed case (including under `tr-TR`), curly quotes in phrases and as any mix of string delimiters, curly quotes escaped inside strings, every comma variant from §3, a comment inside a phrase, both comment styles, multi-line lists, mismatched brackets, overflowing number literals, incomplete input, and exact line/column spans; and the `PhraseTable` self-checks from §4 Detail 1 pass.
4. **Step 4 — AST, `AstPrinter` & Recursive-Descent Parser**
   * Implement `Expr` and `Stmt` records, `AstPrinter`, `ParseResult`, and `Parser`, following the §3 grammar. Cover full precedence (including `NOT`), optional bookends and their placement rules, `if`/`else if`/`else`, `while`, `for-each`, functions (empty bodies, trailing parameter commas), `try`/`catch`, `throw`, `assert`, list literals, `SLIP ... UNDER MY`, the `IT'S YOUR ROLL` special case, call-only expression statements, the parse-time break/continue/return checks, `MaxParseDepth`, and `ParseResult.IsIncomplete`.
   * *Done when:* `ParserTests` (comparing `AstPrinter` output) check every accepted and rejected example in §3, precedence, nested blocks, bookends, every row of the special-case table, every syntax error template, the parse-depth boundary (256 passes, 257 fails, for both nested parentheses and nested blocks), and `IsIncomplete` for an open block versus a missing condition.
5. **Step 5 — Interpreter, in three parts.** Each part is its own branch, PR, and review.
   * **5A — Environments, expressions, and statements.** Implement `DudeEnvironment`, `ExecResult`, `InterpreterOptions` (Output, Input), and the `Interpreter` for declarations, assignment (including index assignment), all operators, lists, indexing, print, input, `if`, `while`, `for-each`, `break`/`continue`, `assert`, and `SLIP`. Runtime errors throw the Step 2 exception types.
     * *Done when:* `InterpreterTests` cover shadowing, nearest-binding lookup, constants (rebinding fails, list contents still change), runtime redeclaration (same submission, unreachable duplicate, shadowing in a child block), left-to-right evaluation order, short-circuiting with Boolean results, arithmetic and concatenation, list aliasing, indexing and its errors, the shallow `for-each` snapshot, and nested `break`/`continue`.
   * **5B — Functions, closures, and built-ins.** Add function declarations, calls, returns, closures, `MaxCallDepth` counting, `BuiltIns`, and `Random`/`Sleep` in `InterpreterOptions`.
     * *Done when:* tests cover return propagation through nested blocks and loops, empty bodies and fall-through returning `NOSSING`, closures (including the per-iteration `for-each` capture), mutual recursion, argument-count errors, calling a non-function, and all five built-ins with their bounds (`BONES_OR_CLAMS` rejecting `"1e3"`, the random range at ±2^53 including the inclusive maximum, the sleep maximum).
   * **5C — Errors, limits, and runner.** Add `try`/`catch`/`throw`, the stack-safety backstop, and `DudeRunner` on its 64 MB thread.
     * *Done when:* `InterpreterTests` and `ErrorMessageTests` cover catch boundaries (only `DudeRuntimeException`), catch binding contents, the C2 conformance sample, every runtime error template word for word, the call-depth boundary (500, 512 pass; 513 fails; recovery afterwards), the value-depth guard from running code, and host exceptions passing through `DudeRunner` to the caller unchanged.
6. **Step 6 — CLI Runner & Interactive REPL**
   * Implement `CliApp`, `Program`, and `Repl` as described in §4 Detail 6.
   * *Done when:* `CliTests` cover each command, flag, and exit code, plus the stderr error format. `ReplTests` drive the REPL through `StringReader`/`StringWriter`, covering multi-line blocks, keywords inside strings and comments, block comments across lines, `AM I WRONG THAT` with no condition (invalid, not incomplete), `[1, 2)` (invalid), persistent state, redeclaring a name from an earlier submission, side effects kept after a failed submission, error recovery, `.cancel`, both quit commands mid-submission, and end of input with a pending submission.
7. **Step 7 — Sample `.dude` Programs & End-to-End Tests**
   * Add `examples/hello.dude`, `examples/fizzbuzz.dude`, `examples/bowling_score.dude`, and `examples/nihilists_try_catch.dude`. Link `examples/**/*.dude` into the test project as content (`CopyToOutputDirectory`). `EndToEndExampleTests` run each one through `DudeRunner` and assert the exact stdout, and also run the §3 conformance samples C1–C4 with their agreed results.
   * *Done when:* every example runs via `dotnet run --project src/Dudelang.Cli -- run examples/<file>.dude`, the conformance samples pass, and the full test suite is green.
8. **Step 8 — Language Reference**
   * Write `docs/man/README.md` (manual index) and `docs/man/LANGUAGE-REFERENCE.md`, following `.github/agents/Dotnet-CSharp-TechnicalDocumentationAndManuals.agent.md`. Cover every construct, operator, built-in, and error message from §3, with a runnable snippet for each, plus the reserved single words (§7). Every snippet must also be added as a test case, so the docs can't drift from the language.
   * Update the root `README.md` (following `.github/agents/Repository-Readme.agent.md`) only if requested.
9. **Steps 9–11** (XML docs and formatting, hardening, final review, release) are in `docs/dev/Implementation-Steps.md`. Step **10A — Hardening** belongs to the plan's acceptance criteria:
   * Add `StressTests`: deeply nested expressions, blocks, and lists at and past each limit; thousands of statements; long binary chains; large lists and long strings; mutual recursion; cyclic values. Each must end in a themed diagnostic, and in the REPL a valid submission afterwards must still work. Probes that could end the process run the real CLI in a **child process**.
   * Add the maximum string length (§3 Limits) once the owner has settled its open details, with tests at the exact boundary and one past it, for a catch that gets the error, and for a program that keeps doubling a string.
   * Add deterministic randomized checks using `System.Random` with a logged seed (the seed and the failing source appear in the failure message): random keyword casing, curly versus straight apostrophes, extra horizontal whitespace, and symbol versus phrase operators must all give the same `AstPrinter` output and results.
   * Cross-platform: CI covers Linux, Windows, and macOS. Add tests for CRLF and LF line endings and UTF-8 files with and without a BOM, and record measured stack use per platform.
   * *Done when:* all of the above pass in CI on every platform.

## 6. Verification Matrix

| Area | Command / Test Suite | Expected Outcome |
| --- | --- | --- |
| Build & analyzers | `dotnet build src/Dudelang.slnx` | 0 errors, 0 warnings (warnings are errors) |
| Unit & E2E tests | `dotnet test src/Dudelang.slnx` | All `ValueTests`, `LexerTests`, `ParserTests`, `InterpreterTests`, `ErrorMessageTests`, `CliTests`, `ReplTests`, `EndToEndExampleTests` pass |
| CLI file execution | `dotnet run --project src/Dudelang.Cli -- run examples/fizzbuzz.dude` | Prints the expected 15 lines of FizzBuzz output, exit code `0` |
| Error handling | Run a snippet with division by zero, and one with an undefined variable | `file:line:col: <themed message>` on stderr, exit code `1` |
| REPL (automated) | `ReplTests` | Multi-line buffering, persistence, and quit behavior pass |
| REPL (manual smoke test) | `dotnet run --project src/Dudelang.Cli`, then type a multi-line `if` block | Prompts `... > ` until `SHUT THE FUCK UP DONNY`, then runs it |
| Locale safety | `ValueTests` and `LexerTests` under invariant, `de-DE`, `fr-FR`, and `tr-TR` (no `InvariantGlobalization`) | The host formats `3.14` as `3,14` under `de-DE`, yet Dudelang parses and displays `3.14` everywhere, and `is`/`in` still match under `tr-TR` |
| Limits | Limit tests (Steps 2, 4, 5C) and `StressTests` (Step 10A) | Every limit gives a themed diagnostic at its exact boundary (`MaxDisplayElements` shortens the text instead); no input crashes the process |
| Conformance | `EndToEndExampleTests` | C1–C4 from §3 give their agreed results |
| CI | `.github/workflows/ci.yml` | Green on Linux, Windows, and macOS for every PR |

## 7. Risks & Mitigations

* **Identifier vs. keyword collisions:** Short English words like `IS`, `IN`, `AS`, `NOT`, and `PLUS` are keywords in any letter case. *Mitigation:* Longest-match-first lexing, phrase matching only at word starts, and strict end-of-word boundaries. The language reference lists the reserved single words (`IS`, `IN`, `AS`, `NOT`, `PLUS`, `MINUS`, `TIMES`, `MODULO`, `NOSSING`, `BUMMER`, `SLIP`) so users don't use them as names. A `PhraseTable` test fails if a single-word keyword is missing from this list.
* **Phrase-prefix collisions (`IT'S` vs `IT'S YOUR ROLL`):** Longest match merges the separator into the call prefix. *Mitigation:* the one parser special case in §3, plus tests. **Rule for future keywords:** a new phrase must not begin with a keyword that can come directly before it in valid code. If it does, document the special case here. The `PhraseTable` self-checks (§4 Detail 1) flag duplicates and new prefix overlaps automatically; the allowed overlaps are `IS` / `IS NOT` and `IT'S` / `IT'S YOUR ROLL`.
* **Punctuation friction in verbose phrases:** Exact commas and apostrophes are easy to get wrong, and macOS changes `'` to `’`. *Mitigation:* optional commas and quote normalization. Docs and examples keep the canonical spelling.
* **Deep recursion or nesting crashing the host:** A .NET stack overflow ends the process and can't be caught, and the parser, printer, display, and equality can all recurse before any function runs. *Mitigation:* the three limits in §3 Limits, the `EnsureSufficientExecutionStack` backstop in every recursive walker, the large-stack `DudeRunner` thread, boundary tests, and child-process stress probes in Step 10A.
* **Locale-dependent output:** *Mitigation:* explicit `CultureInfo.InvariantCulture` and ordinal comparisons, with tests under `de-DE`, `fr-FR`, and `tr-TR`. `InvariantGlobalization` is deliberately off in the shared props, because it would make those tests pass without proving anything.
* **Sessions making incompatible choices:** Separate build sessions could each resolve the same gap differently. *Mitigation:* the §3 grammar and conformance samples, and the §8 rule that user-visible ambiguities go to the owner.
* **Cyclic lists:** `SLIP x UNDER MY x` creates a cycle. *Mitigation:* cycle-safe display (`[...]`) and equality.

## 8. Working Agreement for Contributors (Human or AI)

* Work one step per branch and one step per thread or session. Start every session from this document plus `AGENTS.md`.
* Never touch `.github/development/`.
* Don't change the toolchain decisions in §2 without the owner's approval.
* Don't weaken, skip, or delete a test to make a build pass.
* **Spec ambiguities:** Resolve internal implementation questions (naming, data structures, helper layout) using the project's conventions, and mention them in the PR. If an ambiguity affects anything a user can observe (syntax, runtime behavior, output, diagnostics, or compatibility), don't pick a reading. List the alternatives in the PR description or the thread, ask the owner for a decision, and keep going with the parts that don't depend on it. Once decided, the answer goes into §3 before the code relies on it.
* **Regressions:** every confirmed language bug gets an automated test that fails before the fix and passes after it. Expected outputs and message text come from §3, never copied from the implementation's own output.

## 9. Model & Effort Routing

All coding is done in Claude Code. The idea: use **Opus 5.5** where a wrong design decision is expensive (lexer, parser, interpreter, and reviews), **Sonnet 5.5** for well-specified building work, and **Haiku 5.5** for mechanical chores. Start each step in a **fresh thread or session** with this document as the shared source of truth. Review each step in a **separate** session from the one that built it, so the reviewer isn't anchored on the builder's reasoning.

Effort levels: `low` < `medium` < `high` < `xhigh` < `max`. Opus 5.5 and Haiku 5.5 default to `medium`, and Sonnet 5.5 defaults to `high`, so set effort explicitly. Coding work benefits from higher effort. Keep `max` for the rare case where `xhigh` has already failed.

### Per-step routing

| Step / task | Build with | Effort | Review with | Notes |
| --- | --- | --- | --- | --- |
| Spec changes (editing §3 later) | Opus 5.5 | high | ChatGPT or Gemini (optional second opinion) | Ambiguities in the spec are the most expensive bugs |
| 1. Scaffold + CI | Sonnet 5.5 | medium | none (CI is the check) | Haiku 5.5 also works, but Sonnet gets SDK, `slnx`, and central package details right more reliably |
| 2. Diagnostics & values | Sonnet 5.5 | high | Opus 5.5, high | Small but foundational: equality, display, and cycle safety |
| 3. Lexer & phrase table | **Opus 5.5** | **high** (`xhigh` if tests keep failing) | Opus 5.5, high, separate session; optional ChatGPT/Gemini edge-case hunt | The trickiest part: boundaries, longest match, quotes, incomplete input |
| 4. AST, printer & parser | **Opus 5.5** | **high** | Opus 5.5, high, separate session | Precedence, the `IT'S YOUR ROLL` special case, parse-time checks |
| 5A. Environments, expressions, statements | **Opus 5.5** | **high** | Opus 5.5, high, separate session | Scoping, evaluation order, `ExecResult` |
| 5B. Functions, closures, built-ins | **Opus 5.5** | **high** | Opus 5.5, high, separate session | Closure capture, call depth, built-in bounds |
| 5C. Errors, limits, runner | **Opus 5.5** | **high** | Opus 5.5, high, separate session | Catch boundaries, stack backstop, the runner thread |
| 6. CLI & REPL | Sonnet 5.5 | high | Sonnet 5.5, medium | Well specified. The REPL depth logic reuses the lexer |
| 7. Examples & E2E tests | Sonnet 5.5 | medium | Opus 5.5, medium (check the examples show off the language) | Writing `.dude` programs is creative but low-risk |
| 8. Language reference | Sonnet 5.5 | medium | Opus 5.5, medium (accuracy against §3) | Tests back the snippets |
| Debugging a failing test | Sonnet 5.5 | high | n/a | Switch to Opus 5.5 at high if two attempts don't fix it |
| XML doc comments, formatting passes | Haiku 5.5 | medium | n/a | Mechanical. Use the matching `.github/agents/` specialist file |
| Commit messages, changelog entries | Haiku 5.5 | low | n/a | Use `GitHub-CommitMessage.md` / `Repository-Changelog.md` |
| 10A. Hardening (stress, randomized, cross-platform) | Opus 5.5 | high | Opus 5.5, medium | Finding what breaks is a design task |
| End-of-v0.1 full review (10B) | Opus 5.5 | xhigh | ChatGPT or Gemini (optional) | One whole-repo pass before tagging v0.1 |

### Where ChatGPT and Gemini fit

They're optional, and they're for **independent second opinions, not for writing code**. Keeping all code generation in one toolchain keeps the style consistent and keeps everyone following `AGENTS.md`. Different model families catch different things, so they're most useful in three places:

1. **Spec review:** paste §3 and ask for ambiguities, contradictions, and parsing traps (the `IT'S YOUR ROLL` collision is exactly this kind of issue).
2. **Adversarial test ideas for the lexer and parser:** ask for `.dude` snippets likely to break a longest-match, case-insensitive phrase lexer. Turn the good ones into tests.
3. **Final v0.1 review:** a second whole-repo read alongside the Opus pass.

Treat their output as suggestions. Make the actual edits in Claude Code.

### Prompt templates

Use one thread per step. Replace `{N}` and `{name}`.

**Build a step (Opus 5.5 or Sonnet 5.5 per the table):**

```text
Implement Step {N} ({name}) of docs/dev/Implementation-Plan-Updated.md in the Dudelang repo.
Read AGENTS.md and the agent files it lists for coding and tests first. Do not read,
enter, or modify anything under .github/development/. Stay within Step {N}; don't start
later steps. Follow §2–§4 exactly, including the §3 grammar. Resolve internal implementation
ambiguities using the project's conventions. If an ambiguity affects observable language
behavior, syntax, runtime semantics, diagnostics, or compatibility, list the alternatives and
ask for a decision before implementing that part (§8); continue with independent work. Finish
with dotnet build and dotnet test on src/Dudelang.slnx green with zero warnings, then open a PR
for Step {N}.
```

**Review a step (separate session, Opus 5.5 at high):**

```text
Review the PR for Step {N} of docs/dev/Implementation-Plan-Updated.md against §3–§5 of that
document. Do not edit files and do not touch .github/development/. Report spec deviations,
missing tests from the step's "Done when" list, correctness bugs, and edge cases, ranked by
severity.
```

**Debug (Sonnet 5.5 at high; escalate to Opus 5.5 after two failed attempts):**

```text
These tests fail on the Step {N} branch: {test names + output}. Find the root cause and fix
it without weakening, skipping, or deleting tests. Don't touch .github/development/.
```

**Second opinion (ChatGPT or Gemini; paste §3 or the relevant source):**

```text
You are reviewing the spec for an esoteric, verbose programming language whose keywords are
multi-word, case-insensitive phrases lexed longest-match-first. List ambiguities,
contradictions, and inputs likely to break the lexer or parser, each with a minimal example
snippet. Don't rewrite the spec.
```
