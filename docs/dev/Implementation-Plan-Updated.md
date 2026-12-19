# Dudelang v0.1 Implementation Plan (Updated)

> This document replaces `docs/dev/IMPLEMENTATION-PLAN.md`. It keeps the original scope and adds every change from the 2026-12-19 review. Section 0 lists what changed. Section 9 says which model and effort level to use for each step.
>
> **Standing rule for every human and AI contributor:** never read, enter, or modify anything under `.github/development/`.

## 0. Changes From the Original Plan

| # | Change | Where |
| --- | --- | --- |
| 1 | `IT'S YOUR ROLL` after a reassignment target is read as the `IT'S` separator followed by a call (a parser special case). The old claim that this was "unambiguous" is gone. | §3 Statements, §4 Detail 2, §7 |
| 2 | Logical `NOT` / `!` now binds looser than equality and comparison, so `NOT n IS 0` means `NOT (n IS 0)`. Unary minus stays tight. | §3 Precedence |
| 3 | All number parsing and formatting uses `CultureInfo.InvariantCulture`. Display rules for whole numbers, NaN and Infinity are defined. | §3 Literals, §3 Display |
| 4 | Curly quotes (`’ ‘ “ ”`) are normalized so macOS smart quotes don't break keywords or strings. | §3 Lexical, §4 Detail 1 |
| 5 | The SDK is pinned with `global.json`, the target is `net10.0` (LTS), tests use `xunit.v3`, packages are managed centrally, and warnings are errors. | §2 |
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
  * `global.json` at the repository root pins the .NET 10 SDK feature band installed on the development machine (`"rollForward": "latestPatch"`). Run `dotnet --list-sdks` and pin the newest installed `10.0.x` SDK.
  * All projects target `net10.0` (LTS).
  * `src/Directory.Build.props` sets `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`, `<AnalysisLevel>latest-recommended</AnalysisLevel>`, and `<InvariantGlobalization>true</InvariantGlobalization>`.
  * `src/Directory.Packages.props` turns on central package management (`ManagePackageVersionsCentrally`) and pins every package version.
  * Tests use **`xunit.v3`** with `xunit.runner.visualstudio` and `Microsoft.NET.Test.Sdk`. Use the latest stable versions at scaffold time and record them in `Directory.Packages.props`.
* **Zero external runtime dependencies:** `Dudelang.Core` and `Dudelang.Cli` use only the .NET BCL.

## 3. Dudelang v0.1 Language Specification

### Lexical Rules

* **File extension & encoding:** `.dude`, UTF-8 (BOM allowed and ignored).
* **Case sensitivity:** Keywords and multi-word phrases are **case-insensitive** (canonical style is `UPPERCASE`). Identifiers (`[A-Za-z_][A-Za-z0-9_]*`) are **case-sensitive**.
* **Quote normalization:** Before matching, the lexer treats `’` (U+2019) and `‘` (U+2018) as `'`. It accepts `“` (U+201C) and `”` (U+201D) as string delimiters, just like `"`. Characters *inside* string literals are never changed.
* **Statement separation:** Newlines end statements. Blank lines and leading/trailing horizontal whitespace are ignored.
* **Line continuation inside brackets:** While the lexer is inside `(` … `)` or `[` … `]` (it tracks nesting depth), newlines are whitespace and produce no `Newline` token.
* **Comments:**
  * Single-line: `DONNY:` ignores everything until the end of the line. It can start wherever a token can start.
  * Multi-line: `I AM THE WALRUS` … `V.I. LENIN` ignores everything between and including the delimiters. Block comments **do not nest**. An unterminated block comment is a syntax error.
* **Literals:**
  * Numbers: 64-bit floating-point (`double`). Both integers (`42`) and decimals (`3.14`) are allowed. They are parsed with `CultureInfo.InvariantCulture` (`.` is always the decimal separator). There is no exponent syntax in v0.1.
  * Strings: Double-quoted (`"..."`) with escape sequences `\n`, `\r`, `\t`, `\"`, `\\`. An unknown escape or an unterminated string is a syntax error. Strings cannot span lines.
  * Booleans & Null: `FAR OUT` (`true`), `BUMMER` (`false`), `NOSSING` (`null`).
  * Lists: `OUR MOST MODESTLY PRICED RECEPTACLE [expr, ...]` or `[expr, ...]`. A trailing comma is allowed.

### Statements & Keywords

| Construct | Syntax | Semantics |
| --- | --- | --- |
| Program start *(optional)* | `THIS STORY I'M ABOUT TO UNFOLD` | Optional bookend. If present, it must be the first statement; only blank lines and comments may come before it. It has no runtime effect. |
| Program end *(optional)* | `WELP, THAT ABOUT DOES HER` | Optional bookend. If present, it must be the last statement; only blank lines and comments may come after it. It has no runtime effect. (The REPL also treats it as a quit command; see §4.) |
| Variable declaration | `THIS WAS A VALUED <ident> IT REALLY TIED THE ROOM TOGETHER AS <expr>` | Declares a mutable variable in the current scope. Redeclaring a name **in the same scope** is an error. Shadowing in an inner scope is allowed. |
| Constant declaration | `DRAWING A LINE IN THE SAND FOR <ident> AS <expr>` | Declares an immutable binding in the current scope. Same redeclaration rules. |
| Reassignment | `NEW SHIT HAS COME TO LIGHT FOR <ident> IT'S <expr>` | Updates the nearest enclosing mutable binding. Fails if the name is undefined or constant. See the `IT'S YOUR ROLL` special case below. |
| Index assignment | `NEW SHIT HAS COME TO LIGHT FOR <ident>[<index>] IT'S <expr>` | Mutates the list element at an integer index (one level of indexing only in v0.1). |
| Print (`stdout`) | `I'LL TELL YOU WHAT I'M BLATHERING ABOUT <expr>` | Writes the display string of the value plus a newline. |
| Input (`stdin`, expression) | `WHERE'S THE FUCKING MONEY LEBOWSKI` | Reads one line from the input stream. Returns `NOSSING` at end of input. |
| `if` | `AM I WRONG THAT <cond>` | Opens a conditional block. |
| `else if` | `HAS IT EVER OCCURRED TO YOU MAN THAT <cond>` | Optional chained branch (zero or more). |
| `else` | `ALL RIGHT, PLAN B` | Optional fallback branch. |
| `while` loop | `KEEP ROLLING WHILE <cond>` | Repeats the body while `<cond>` is truthy. |
| `for-each` loop | `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER <ident> IN <expr>` | Iterates over list elements or string characters. The loop takes a **snapshot** of the list when it starts, so changing the list inside the body doesn't affect the iteration. Each iteration creates a **fresh mutable binding** for `<ident>` in a new scope, so closures capture that iteration's value. |
| `break` / `continue` | `OVER THE LINE` / `NEXT FRAME` | Valid only inside a loop body, checked at parse time. A function body inside a loop does not count as inside the loop. |
| Function definition | `THIS IS WHAT HAPPENS WHEN YOU <ident>(p1, p2)` | Declares a lexically scoped closure as a **constant** binding in the current scope. Duplicate parameter names are a syntax error. |
| Function call | `IT'S YOUR ROLL <callee>(a1, a2)` or `<callee>(a1, a2)` | Valid as an expression or a statement. |
| Expression statement | `<call>` | Only a call (with or without `IT'S YOUR ROLL`) may stand alone as a statement. Any other bare expression is a syntax error. |
| Return (value) | `THROWING ROCKS TONIGHT <expr>` | Returns a value from the enclosing function. Valid only inside a function body, checked at parse time. |
| Return (void) | `FUCK IT, LET'S GO BOWLING` | Returns `NOSSING` from the enclosing function. Same rule. |
| `try` / `catch` | `NOTHING IS FUCKED HERE` … `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <ident>` … `SHUT THE FUCK UP DONNY` | Exactly one catch clause is required. It catches `DudeRuntimeException` and binds `<ident>` (a fresh mutable binding in the catch scope) to a string: the **themed message without location** for runtime errors, or the thrown value's display string for `throw`. |
| `throw` | `YOU'RE ENTERING A WORLD OF PAIN <expr>` | Throws a catchable runtime error whose message is the display string of `<expr>`. |
| `assert` | `THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES <cond>` | Throws the assertion-failed runtime error if `<cond>` is falsy. |
| List append | `SLIP <expr> UNDER MY DOOR <ident>` | Appends the value of `<expr>` to the list in variable `<ident>`. Type error if it isn't a list. |
| Block terminator | `SHUT THE FUCK UP DONNY` | Closes every `if` chain, `while`, `for-each`, function, and `try/catch`. One terminator closes a whole `if` / `else if` / `else` chain and a whole `try` / `catch`. |

**`IT'S YOUR ROLL` after a reassignment target.** Longest-match lexing turns `IT'S YOUR ROLL` into one token, so in

```text
NEW SHIT HAS COME TO LIGHT FOR x IT'S YOUR ROLL f(1)
```

the separator `IT'S` isn't a separate token. After the target (`<ident>` or `<ident>[<index>]`), the parser accepts either:

* an `ItsSeparator` token followed by an expression, or
* an `ItsYourRoll` token, read as the separator followed by a call expression (the callee and the argument list must follow).

Both forms produce the same `AssignStmt` AST. This is the only place the parser splits a merged phrase token.

### Operator Precedence (Lowest to Highest)

1. **Logical OR:** `OR MAYBE` / `||` *(short-circuiting)*
2. **Logical AND:** `AND ALSO DUDE` / `&&` *(short-circuiting)*
3. **Logical NOT (prefix):** `NOT` / `!`. This is looser than equality, so `NOT n IS 0` means `NOT (n IS 0)`, and `NOT NOT x` is allowed.
4. **Equality:** `IS` / `==`, `IS NOT` / `!=` (`IS NOT` is lexed as one token)
5. **Comparison:** `DRAWS MORE WATER THAN` / `>`, `DRAWS LESS WATER THAN` / `<`, `AT LEAST DRAWS AS MUCH WATER AS` / `>=`, `AT MOST DRAWS AS MUCH WATER AS` / `<=`
6. **Additive:** `PLUS` / `+` *(concatenates if either side is a string)*, `MINUS` / `-`
7. **Multiplicative:** `TIMES` / `*`, `DIVIDED BY` / `/`, `MODULO` / `%`
8. **Unary minus:** `-` / `MINUS` (prefix)
9. **Postfix:** `<expr>(args...)`, `<expr>[index]`
10. **Primary:** literals, identifiers, `(expr)`, list literals, `WHERE'S THE FUCKING MONEY LEBOWSKI`, `IT'S YOUR ROLL <callee>(args...)`

Equality and comparison do not chain: `a IS b IS c` is a syntax error.

### Values, Truthiness, and Equality

* **Types:** Number (`double`), String, Bool, Null, List, Function, BuiltIn.
* **Falsy values:** `BUMMER`, `NOSSING`, `0` (`0.0` and `-0.0`), `""`, NaN, and an empty list `[]`. Everything else is truthy.
* **Equality (`IS` / `IS NOT`):** No type coercion (`1 IS "1"` is `BUMMER`). Primitives compare by value (NaN never equals anything). Lists compare structurally. Functions and built-ins compare by reference. Structural comparison is **cycle-safe**: a pair of lists already being compared counts as equal.
* **Comparison operators:** Number with number, or string with string (ordinal, `StringComparison.Ordinal`). Any other mix is a type mismatch.
* **Arithmetic:** `PLUS` concatenates if either side is a string, using display strings. Otherwise both sides must be numbers. `MINUS`, `TIMES`, `DIVIDED BY`, and `MODULO` require numbers. `MODULO` follows C# `%` (the result takes the sign of the dividend). Division or modulo by `0` is the division-by-zero error.
* **Lists:** Lists are **mutable and shared by reference**. Assigning a list or passing it to a function aliases it.
* **Indexing:** `list[i]` and `string[i]` need an integral number `i` with `0 <= i < length`. A non-integral index is a type mismatch, and an index outside the range (including a negative one) is out of bounds. String indexing returns a one-character string. Strings are immutable, so index assignment on a string is a type mismatch.
* **Display (`ToDisplayString()`), always with `CultureInfo.InvariantCulture`:**
  * Numbers use the shortest round-trip form, so whole numbers have no decimal point (`1`, `-3`, `3.14`, `0.1`). Special values print as `NaN`, `Infinity`, and `-Infinity`.
  * Strings print raw (no quotes) at top level, and quoted with escapes inside lists.
  * Bools print as `FAR OUT` / `BUMMER`, and null prints as `NOSSING`.
  * Lists print as `[1, "two", FAR OUT]`. A list that contains itself prints the inner reference as `[...]`.
  * Functions print as `<function name>`, and built-ins as `<built-in NAME>`.

### Scoping

* Built-ins live in a root scope as constants. The program runs in a global scope that is a child of the root, so user code may shadow a built-in name.
* Each block (`if` branch, loop body, function body, try body, catch body) creates a new scope.
* Closures capture their defining scope by reference. Mutual recursion works as long as both functions are declared before the first call runs.

### Built-in Standard Library

| Function | Signature | Behavior |
| --- | --- | --- |
| `WHITE_RUSSIAN` | `(value)` | Returns the display string of any value. |
| `BONES_OR_CLAMS` | `(value)` | Converts a number, numeric string (invariant culture, surrounding whitespace allowed), or bool (`1` / `0`) to a number. Anything else is a type mismatch. |
| `STRANDS` | `(value)` | Returns the length of a string or list. Anything else is a type mismatch. |
| `SOMETIMES_YOU_EAT_THE_BAR` | `(min, max)` | Returns a random integer in `[min, max]`. Both must be integral and `min <= max`, otherwise type mismatch. Uses the injected `Random`. |
| `SHOMER_SHABBAS` | `(ms)` | Sleeps for `ms` milliseconds through the injected `Sleep` delegate. `ms` must be a non-negative integer. |

### Required Error Message Templates

Every diagnostic has a `SourceSpan` (`Line`, `Column`, `Length`, all 1-based except length). The CLI prints `"{file}:{line}:{column}: {message}"` to **stderr**. The catch variable gets `{message}` only.

**Syntax errors (reported before anything runs):**

* **General syntax error:** `Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})`. This covers unexpected tokens and characters, unterminated strings and block comments, bad escapes, misplaced bookends, chained comparisons, and bare non-call expression statements.
* **Unterminated block:** the general template with detail `Missing SHUT THE FUCK UP DONNY for the block opened at line {line}`, located at the opener.
* **Break/continue outside a loop:** `You're not even bowling, Dude. '{keyword}' only works inside a loop.`
* **Return outside a function:** `This is a very complicated case, Maude. '{keyword}' only works inside a function.`

**Runtime errors (`DudeRuntimeException`, catchable):**

* **Undefined variable:** `Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.`
* **Redeclaration in the same scope:** `That's just, like, your opinion, man. '{name}' is already declared in this scope.` (The parser also reports this at parse time when it can, using the same text.)
* **Reassigning a constant:** `Across this line you do not cross, Dude! '{name}' was drawn in the sand.`
* **Division/modulo by zero:** `Mark it zero! Division by zero—you're entering a world of pain.`
* **Type mismatch:** `Obviously you're not a golfer. {detail}`
* **Index out of bounds:** `Over the line, Smokey! Index {index} is out of bounds.`
* **Wrong argument count:** `What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.`
* **Calling non-function:** `Forget it, Donny. You're out of your element—'{name}' is not callable.`
* **Failed assert:** `Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.`
* **Stack overflow guard:** `Nothing is fucked?! Maximum recursion depth ({max}) exceeded.`

All templates live as constants in one class (`Diagnostics/Messages.cs`) so tests and docs can refer to them.

### Reference Sample Program (`examples/fizzbuzz.dude`)

```text
THIS STORY I'M ABOUT TO UNFOLD

DONNY: A function to run FizzBuzz Lebowski-style
THIS IS WHAT HAPPENS WHEN YOU fizzbuzz(limit)
    THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 1

    KEEP ROLLING WHILE n AT MOST DRAWS AS MUCH WATER AS limit
        AM I WRONG THAT (n MODULO 15) IS 0
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT "THE DUDE ABIDES"
        HAS IT EVER OCCURRED TO YOU MAN THAT (n MODULO 3) IS 0
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT "DUDE"
        HAS IT EVER OCCURRED TO YOU MAN THAT (n MODULO 5) IS 0
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT "ABIDES"
        ALL RIGHT, PLAN B
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT n
        SHUT THE FUCK UP DONNY

        NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
    SHUT THE FUCK UP DONNY
SHUT THE FUCK UP DONNY

IT'S YOUR ROLL fizzbuzz(15)

WELP, THAT ABOUT DOES HER
```

## 4. Architecture & Design Decisions

### Project Structure

```text
global.json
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
│   │   └── Parser.cs                 # Recursive-descent parser
│   └── Runtime/
│       ├── DudeValue.cs              # Sealed class hierarchy with explicit equality
│       ├── DudeEnvironment.cs        # Lexical scope chain with mutability tracking
│       ├── BuiltIns.cs               # Standard library registration
│       ├── ExecResult.cs             # Normal / Break / Continue / Return + value
│       ├── InterpreterOptions.cs     # Output, Input, Random, Sleep, MaxCallDepth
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
    └── EndToEndExampleTests.cs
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
   * Check comments (`DONNY:` and `I AM THE WALRUS` … `V.I. LENIN`) **before** phrase matching.
   * Sort all keywords in `PhraseTable` by **descending word count, then descending character length** (longest match first).
   * Match phrases **case-insensitively**, collapsing runs of spaces and tabs between words (never across newlines). Require a **word boundary** at the end of a phrase, so `IS` never matches the start of `ISLAND`.
   * Keep apostrophes and commas inside keyword phrases (`I'M`, `I'LL`, `IT'S`, `WHERE'S`, `LET'S`, `YOU'RE`, `WELP,`, `ALL RIGHT,`, `FUCK IT,`, `THIS IS NOT NAM,`). Commas inside phrases are **optional** when matching.
   * Track `(`/`[` depth and suppress `Newline` tokens while depth > 0.
   * Return a `LexResult` that includes `IsIncomplete`. It is true when input ends inside a block comment or inside open brackets, so the REPL can tell "keep typing" apart from "real error".
2. **Parser:**
   * Keep a loop-depth counter and a function-depth counter (a function body resets loop depth to 0). Use them to report break/continue/return errors at parse time.
   * Handle the `ItsYourRoll`-after-target special case in one helper, `ParseAssignmentValue()`.
   * Report unterminated blocks at the opener's span.
   * Add `ParserTests` cases for `... IT'S YOUR ROLL f(1)` and `... IT'S IT'S YOUR ROLL f(1)` (both valid, same AST), and for `NOT` precedence.
3. **Control flow (`ExecResult`):**
   * `Execute(Stmt)` returns an `ExecResult` (`Normal`, `Break`, `Continue`, `Return` with a value). Loops consume `Break`/`Continue`, functions consume `Return`, and blocks pass anything that isn't `Normal` up to their parent. No exceptions are used for normal control flow.
   * Only `DudeRuntimeException` is caught by `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <err>`. Unexpected .NET exceptions are host bugs and are never caught by Dudelang code.
4. **Call depth and stack safety:**
   * `Interpreter` tracks call depth (default `MaxCallDepth = 512`) and throws the stack-overflow-guard error when it's exceeded.
   * `DudeRunner.Run(...)` runs parsing and interpretation on a dedicated `Thread` with a 64 MB stack and returns the result or the exception to the caller. The CLI, REPL, and tests all go through `DudeRunner`, so the guard fires long before the .NET stack runs out, whatever thread called it.
   * Tests: recursion to depth 500 succeeds, and depth 513 yields the guard message, both run under xUnit.
5. **AST and value equality:**
   * Record equality compares collections by reference, so tests never compare ASTs with `Assert.Equal(recordA, recordB)`. They compare `AstPrinter.Print(ast)` against an expected S-expression string. `--ast` prints the same format.
   * `DudeValue` is a sealed class hierarchy with explicit `DudeValue.ValueEquals(a, b)` (cycle-safe, as in §3). Built-in record equality isn't used for values.
6. **CLI and REPL (`CliApp`, `Repl`):**
   * `CliApp.Run(string[] args, TextReader stdin, TextWriter stdout, TextWriter stderr)` returns the exit code. `Program.Main` only wires up the real console.
   * Commands: `dudelang run <file.dude>`, `dudelang <file.dude>`, `--tokens`, `--ast`, and no arguments to start the REPL. Exit codes: `0` success, `1` Dudelang error (syntax or runtime), `2` usage error or file not found.
   * The REPL counts block depth by running the real `Lexer` on the buffered text: openers (`AM I WRONG THAT`, `KEEP ROLLING WHILE`, `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER`, `THIS IS WHAT HAPPENS WHEN YOU`, `NOTHING IS FUCKED HERE`) minus `SHUT THE FUCK UP DONNY`. It shows the continuation prompt `... > ` while depth > 0 or `LexResult.IsIncomplete` is true. Keywords inside strings and comments never affect the count.
   * The REPL keeps one interpreter environment for the whole session. A line that is just `.exit` or `WELP, THAT ABOUT DOES HER` ends the session. Errors are printed and the session continues.

### Alternatives Considered

* **Tree-walking interpreter (chosen):** The fastest route to a working, debuggable language with rich source-span errors and an interactive REPL. It cleanly separates the front end (`Lexing`/`Parsing`) from execution (`Runtime`), so a bytecode VM or C# transpiler can be added later without changing the grammar.
* **Bytecode VM / C# transpiler (deferred):** More up-front complexity and slower iteration while the verbose grammar is still changing.
* **Signal exceptions for control flow (rejected):** Simple, but .NET exceptions are expensive in hot loops. `ExecResult` is just as simple.

## 5. Ordered Implementation Steps

Each step ends with `dotnet build src/Dudelang.slnx` and `dotnet test src/Dudelang.slnx` green and zero warnings.

1. **Step 1 — Solution Scaffold**
   * Create `global.json`, `src/Directory.Build.props`, `src/Directory.Packages.props`, `src/Dudelang.slnx`, and the three `.csproj` files (Core, Cli referencing Core, Tests referencing Core and Cli). Add one smoke test so `dotnet test` has something to run.
   * *Done when:* build and test succeed with 0 warnings, and the smoke test passes.
2. **Step 2 — Diagnostics & Runtime Value Model**
   * Implement `SourceSpan`, `DudeError`, `DudeSyntaxException`, `DudeRuntimeException`, `Messages`, and the `DudeValue` hierarchy with `ToDisplayString()`, `IsTruthy()`, and cycle-safe `ValueEquals`.
   * *Done when:* `ValueTests` cover truthiness (including `-0.0` and NaN), equality (including no coercion and cycles), and display (whole numbers, decimals, NaN/Infinity, nested and self-containing lists) under a non-English culture as well as invariant.
3. **Step 3 — Lexer & Multi-Word Phrase Table**
   * Implement `TokenType`, `Token`, `PhraseTable`, `LexResult`, and `Lexer`, covering comments, strings/escapes, numbers, symbols, identifiers, all multi-word keywords, smart-quote normalization, optional commas, bracket newline suppression, and `IsIncomplete`.
   * *Done when:* `LexerTests` pass for every keyword and operator alias, word-boundary edge cases (`ISLAND`, `NOTHINGNESS`, `NOTE`), mixed case, curly quotes, both comment styles, multi-line lists, incomplete input, and exact line/column spans.
4. **Step 4 — AST, `AstPrinter` & Recursive-Descent Parser**
   * Implement `Expr` and `Stmt` records, `AstPrinter`, and `Parser`. Cover full precedence (including `NOT`), optional bookends and their placement rules, `if`/`else if`/`else`, `while`, `for-each`, functions, `try`/`catch`, `throw`, `assert`, list literals, `SLIP ... UNDER MY DOOR`, the `IT'S YOUR ROLL` special case, call-only expression statements, and the parse-time break/continue/return checks.
   * *Done when:* `ParserTests` (comparing `AstPrinter` output) check precedence, nested blocks, bookends, the special case, and every syntax error template.
5. **Step 5 — Interpreter, Scoping, Built-ins & Runner**
   * Implement `DudeEnvironment`, `BuiltIns`, `ExecResult`, `InterpreterOptions`, `Interpreter`, and `DudeRunner`.
   * *Done when:* `InterpreterTests` and `ErrorMessageTests` pass for arithmetic, concatenation, string/list indexing, list aliasing, closures (including the per-iteration `for-each` capture), recursion and the depth guard, constant immutability, redeclaration, `break`/`continue`, `try`/`catch` binding contents, `assert`, all 5 built-ins, and every runtime error template.
6. **Step 6 — CLI Runner & Interactive REPL**
   * Implement `CliApp`, `Program`, and `Repl` as described in §4 Detail 6.
   * *Done when:* `CliTests` cover each command, flag, and exit code, plus the stderr error format. `ReplTests` drive the REPL through `StringReader`/`StringWriter`, covering multi-line blocks, keywords inside strings and comments, block comments across lines, persistent state, error recovery, and both quit commands.
7. **Step 7 — Sample `.dude` Programs & End-to-End Tests**
   * Add `examples/hello.dude`, `examples/fizzbuzz.dude`, `examples/bowling_score.dude`, and `examples/nihilists_try_catch.dude`. Link `examples/**/*.dude` into the test project as content (`CopyToOutputDirectory`). `EndToEndExampleTests` run each one through `DudeRunner` and assert the exact stdout.
   * *Done when:* every example runs via `dotnet run --project src/Dudelang.Cli -- run examples/<file>.dude` and the full test suite is green.
8. **Step 8 — Language Reference**
   * Write `docs/man/README.md` (manual index) and `docs/man/LANGUAGE-REFERENCE.md`, following `.github/agents/Dotnet-CSharp-TechnicalDocumentationAndManuals.agent.md`. Cover every construct, operator, built-in, and error message from §3, with a runnable snippet for each, plus the reserved single words (§7). Every snippet must also be added as a test case, so the docs can't drift from the language.
   * Update the root `README.md` (following `.github/agents/Repository-Readme.agent.md`) only if requested.

## 6. Verification Matrix

| Area | Command / Test Suite | Expected Outcome |
| --- | --- | --- |
| Build & analyzers | `dotnet build src/Dudelang.slnx` | 0 errors, 0 warnings (warnings are errors) |
| Unit & E2E tests | `dotnet test src/Dudelang.slnx` | All `ValueTests`, `LexerTests`, `ParserTests`, `InterpreterTests`, `ErrorMessageTests`, `CliTests`, `ReplTests`, `EndToEndExampleTests` pass |
| CLI file execution | `dotnet run --project src/Dudelang.Cli -- run examples/fizzbuzz.dude` | Prints the expected 15 lines of FizzBuzz output, exit code `0` |
| Error handling | Run a snippet with division by zero, and one with an undefined variable | `file:line:col: <themed message>` on stderr, exit code `1` |
| REPL (automated) | `ReplTests` | Multi-line buffering, persistence, and quit behavior pass |
| REPL (manual smoke test) | `dotnet run --project src/Dudelang.Cli`, then type a multi-line `if` block | Prompts `... > ` until `SHUT THE FUCK UP DONNY`, then runs it |
| Locale safety | `ValueTests` run under `de-DE` | `3.14` still displays as `3.14` |

## 7. Risks & Mitigations

* **Identifier vs. keyword collisions:** Short English words like `IS`, `IN`, `AS`, `NOT`, and `PLUS` are keywords in any letter case. *Mitigation:* Longest-match-first lexing, phrase matching only at word starts, and strict end-of-word boundaries. The language reference lists the reserved single words (`IS`, `IN`, `AS`, `NOT`, `PLUS`, `MINUS`, `TIMES`, `MODULO`, `NOSSING`, `BUMMER`) so users don't use them as names.
* **Phrase-prefix collisions (`IT'S` vs `IT'S YOUR ROLL`):** Longest match merges the separator into the call prefix. *Mitigation:* the one parser special case in §3, plus tests. **Rule for future keywords:** a new phrase must not begin with a keyword that can come directly before it in valid code. If it does, document the special case here.
* **Punctuation friction in verbose phrases:** Exact commas and apostrophes are easy to get wrong, and macOS changes `'` to `’`. *Mitigation:* optional commas and quote normalization. Docs and examples keep the canonical spelling.
* **Deep recursion crashing the host:** *Mitigation:* `MaxCallDepth` plus the large-stack `DudeRunner` thread, with tests at the limit.
* **Locale-dependent output:** *Mitigation:* `InvariantGlobalization` plus explicit `CultureInfo.InvariantCulture`, with a `de-DE` test.
* **Cyclic lists:** `SLIP x UNDER MY DOOR x` creates a cycle. *Mitigation:* cycle-safe display (`[...]`) and equality.

## 8. Working Agreement for Contributors (Human or AI)

* Work one step per branch and one step per thread or session. Start every session from this document plus `AGENTS.md`.
* Never touch `.github/development/`.
* Don't change the toolchain decisions in §2 without the owner's approval.
* Don't weaken, skip, or delete a test to make a build pass.

## 9. Model & Effort Routing

All coding is done in Claude Code. The idea: use **Opus 5.5** where a wrong design decision is expensive (lexer, parser, interpreter, and reviews), **Sonnet 5.5** for well-specified building work, and **Haiku 5.5** for mechanical chores. Start each step in a **fresh thread or session** with this document as the shared source of truth. Review each step in a **separate** session from the one that built it, so the reviewer isn't anchored on the builder's reasoning.

Effort levels: `low` < `medium` < `high` < `xhigh` < `max`. Opus 5.5 and Haiku 5.5 default to `medium`, and Sonnet 5.5 defaults to `high`, so set effort explicitly. Coding work benefits from higher effort. Keep `max` for the rare case where `xhigh` has already failed.

### Per-step routing

| Step / task | Build with | Effort | Review with | Notes |
| --- | --- | --- | --- | --- |
| Spec changes (editing §3 later) | Opus 5.5 | high | ChatGPT or Gemini (optional second opinion) | Ambiguities in the spec are the most expensive bugs |
| 1. Scaffold | Sonnet 5.5 | medium | none (CI is the check) | Haiku 5.5 also works, but Sonnet gets SDK, `slnx`, and central package details right more reliably |
| 2. Diagnostics & values | Sonnet 5.5 | high | Opus 5.5, high | Small but foundational: equality, display, and cycle safety |
| 3. Lexer & phrase table | **Opus 5.5** | **high** (`xhigh` if tests keep failing) | Opus 5.5, high, separate session; optional ChatGPT/Gemini edge-case hunt | The trickiest part: boundaries, longest match, quotes, incomplete input |
| 4. AST, printer & parser | **Opus 5.5** | **high** | Opus 5.5, high, separate session | Precedence, the `IT'S YOUR ROLL` special case, parse-time checks |
| 5. Interpreter & runner | **Opus 5.5** | **high** | Opus 5.5, high, separate session | Scoping, closures, `ExecResult`, the stack thread |
| 6. CLI & REPL | Sonnet 5.5 | high | Sonnet 5.5, medium | Well specified. The REPL depth logic reuses the lexer |
| 7. Examples & E2E tests | Sonnet 5.5 | medium | Opus 5.5, medium (check the examples show off the language) | Writing `.dude` programs is creative but low-risk |
| 8. Language reference | Sonnet 5.5 | medium | Opus 5.5, medium (accuracy against §3) | Tests back the snippets |
| Debugging a failing test | Sonnet 5.5 | high | n/a | Switch to Opus 5.5 at high if two attempts don't fix it |
| XML doc comments, formatting passes | Haiku 5.5 | medium | n/a | Mechanical. Use the matching `.github/agents/` specialist file |
| Commit messages, changelog entries | Haiku 5.5 | low | n/a | Use `GitHub-CommitMessage.md` / `Repository-Changelog.md` |
| End-of-v0.1 full review | Opus 5.5 | xhigh | ChatGPT or Gemini (optional) | One whole-repo pass before tagging v0.1 |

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
later steps. Follow §2–§4 exactly. If the spec is ambiguous, pick the most reasonable reading,
note it in the PR description, and continue. Finish with dotnet build and dotnet test on
src/Dudelang.slnx green with zero warnings, then open a PR for Step {N}.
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
