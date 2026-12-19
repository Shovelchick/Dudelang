# Dudelang v0.1 Implementation Plan

## 1. Objective, Scope, and Non-Goals

* **Objective:** Implement **Dudelang v0.1**, an unfiltered, deliberately verbose, *The Big Lebowski*-themed interpreted programming language in modern C# / .NET, including a core library, CLI runner, interactive REPL, sample `.dude` programs, and automated tests.
* **In Scope (v0.1):**
  * `Dudelang.Core`: Lexer (with multi-word phrase matching), recursive-descent Parser, immutable AST, Tree-Walking Interpreter, lexical scoping, built-in standard library, and themed diagnostics.
  * `Dudelang.Cli`: Command-line runner for `.dude` files, debug dump flags (`--tokens`, `--ast`), and an interactive multi-line REPL.
  * `Dudelang.Tests`: Comprehensive xUnit test suite covering lexing, parsing, runtime behavior, error messages, and end-to-end sample programs.
  * `examples/`: Runnable `.dude` sample scripts.
* **Non-Goals (v0.1):** Bytecode VM, IL/C# transpiler, static type checker, classes/structs, multi-file imports, async/concurrency, and IDE/LSP integration.

## 2. Current Repository State & Constraints

* **Repository layout:** Initialized from a `.NET / C#` template with `AGENTS.md`, `.github/agents/`, `README.md` (template), `docs/`, and an empty `src/` (`src/.gitkeep`).
* **Agent instructions:** Before writing code, read `AGENTS.md`, `.github/agents/Dotnet-CSharp-Coding.agent.md`, and `.github/agents/Dotnet-CSharp-TestsAndDebugging.agent.md`.
* **SDK discovery:** Run `dotnet --info` first and target the latest installed .NET SDK on the machine. Enable `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>` via `src/Directory.Build.props`.
* **Zero external runtime dependencies:** `Dudelang.Core` and `Dudelang.Cli` must use only the .NET BCL; `Dudelang.Tests` uses `xUnit` and `Microsoft.NET.Test.Sdk`.

## 3. Dudelang v0.1 Language Specification

### Lexical Rules

* **File extension & encoding:** `.dude`, UTF-8.
* **Case sensitivity:** Keywords and multi-word phrases are **case-insensitive** (canonical style is `UPPERCASE`). Identifiers (`[A-Za-z_][A-Za-z0-9_]*`) are **case-sensitive**.
* **Statement separation:** Newlines terminate statements. Blank lines and leading/trailing horizontal whitespace are ignored.
* **Comments:**
  * Single-line: `DONNY:` ignores everything until the end of the line.
  * Multi-line: `I AM THE WALRUS` … `V.I. LENIN` ignores everything between the delimiters (inclusive). Unterminated block comments raise a syntax error.
* **Literals:**
  * Numbers: 64-bit floating-point (`double`), supporting integers (`42`) and decimals (`3.14`).
  * Strings: Double-quoted (`"..."`) with escape sequences `\n`, `\r`, `\t`, `\"`, `\\`.
  * Booleans & Null: `FAR OUT` (`true`), `BUMMER` (`false`), `NOSSING` (`null`).
  * Lists: `OUR MOST MODESTLY PRICED RECEPTACLE [expr, ...]` or `[expr, ...]`.

### Statements & Keywords

| Construct | Syntax | Semantics |
| --- | --- | --- |
| Program start *(optional)* | `THIS STORY I'M ABOUT TO UNFOLD` | Allowed once at start of file |
| Program end *(optional)* | `WELP, THAT ABOUT DOES HER` | Allowed once at end of file; stops execution |
| Variable declaration | `THIS WAS A VALUED <ident> IT REALLY TIED THE ROOM TOGETHER AS <expr>` | Declares mutable variable in current scope |
| Constant declaration | `DRAWING A LINE IN THE SAND FOR <ident> AS <expr>` | Declares immutable binding in current scope |
| Reassignment | `NEW SHIT HAS COME TO LIGHT FOR <ident> IT'S <expr>` | Updates nearest enclosing mutable binding; fails if undefined or `const` |
| Index assignment | `NEW SHIT HAS COME TO LIGHT FOR <ident>[<index>] IT'S <expr>` | Mutates list element at integer index |
| Print (`stdout`) | `I'LL TELL YOU WHAT I'M BLATHERING ABOUT <expr>` | Writes formatted value + newline |
| Input (`stdin`, expression) | `WHERE'S THE FUCKING MONEY LEBOWSKI` | Reads one line from input stream (returns `NOSSING` on EOF) |
| `if` | `AM I WRONG THAT <cond>` | Opens conditional block |
| `else if` | `HAS IT EVER OCCURRED TO YOU MAN THAT <cond>` | Optional chained branch (0 or more) |
| `else` | `ALL RIGHT, PLAN B` | Optional fallback branch |
| `while` loop | `KEEP ROLLING WHILE <cond>` | Repeats body while `<cond>` is truthy |
| `for-each` loop | `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER <ident> IN <expr>` | Iterates over list elements (or string characters) |
| `break` / `continue` | `OVER THE LINE` / `NEXT FRAME` | Valid only inside loops |
| Function definition | `THIS IS WHAT HAPPENS WHEN YOU <ident>(p1, p2)` | Declares lexically scoped closure in current scope |
| Function call | `IT'S YOUR ROLL <callee>(a1, a2)` or `<callee>(a1, a2)` | Valid as expression or statement |
| Return (value) | `THROWING ROCKS TONIGHT <expr>` | Returns value from enclosing function |
| Return (void) | `FUCK IT, LET'S GO BOWLING` | Returns `NOSSING` from enclosing function |
| `try` / `catch` | `NOTHING IS FUCKED HERE` … `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <ident>` | Catches runtime/thrown errors and binds message string to `<ident>` |
| `throw` | `YOU'RE ENTERING A WORLD OF PAIN <expr>` | Throws catchable runtime error with formatted message |
| `assert` | `THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES <cond>` | Throws runtime error if `<cond>` is falsy |
| List append | `SLIP <expr> UNDER MY DOOR <ident>` | Appends evaluated `<expr>` to list variable `<ident>` |
| Block terminator | `SHUT THE FUCK UP DONNY` | Closes every `if`, `while`, `for-each`, function, and `try/catch` |

### Operator Precedence (Lowest to Highest)

1. **Logical OR:** `OR MAYBE` / `||` *(short-circuiting)*
2. **Logical AND:** `AND ALSO DUDE` / `&&` *(short-circuiting)*
3. **Equality:** `IS` / `==`, `IS NOT` / `!=`
4. **Comparison:** `DRAWS MORE WATER THAN` / `>`, `DRAWS LESS WATER THAN` / `<`, `AT LEAST DRAWS AS MUCH WATER AS` / `>=`, `AT MOST DRAWS AS MUCH WATER AS` / `<=`
5. **Additive:** `PLUS` / `+` *(concatenates if either side is a string)*, `MINUS` / `-`
6. **Multiplicative:** `TIMES` / `*`, `DIVIDED BY` / `/`, `MODULO` / `%`
7. **Unary:** `NOT` / `!`, `-` / `MINUS`
8. **Postfix:** `<expr>(args...)`, `<expr>[index]`
9. **Primary:** literals, identifiers, `(expr)`, list literals, `WHERE'S THE FUCKING MONEY LEBOWSKI`, `IT'S YOUR ROLL <callee>(args...)`

### Truthiness & Equality

* **Falsy values:** `BUMMER`, `NOSSING`, `0` (`0.0`), `""`, and empty list `[]`. Everything else is truthy.
* **Equality (`IS` / `IS NOT`):** Value equality for primitives (`double`, `string`, `bool`, `null`); structural equality for lists; reference equality for functions.

### Built-in Standard Library

| Function | Signature | Behavior |
| --- | --- | --- |
| `WHITE_RUSSIAN` | `(value)` | Converts any value to its string representation |
| `BONES_OR_CLAMS` | `(value)` | Converts number/numeric-string/bool to `double`; throws type error if invalid |
| `STRANDS` | `(value)` | Returns length (`double`) of a string or list |
| `SOMETIMES_YOU_EAT_THE_BAR` | `(min, max)` | Returns random integer in `[min, max]` inclusive |
| `SHOMER_SHABBAS` | `(ms)` | Sleeps for `ms` milliseconds (via injectable delegate for testability) |

### Required Error Message Templates

Every diagnostic must include `SourceSpan` (`Line`, `Column`, `Length`) and format using these templates:

* **Syntax error:** `Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})`
* **Undefined variable:** `Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.`
* **Reassigning a constant:** `Across this line you do not cross, Dude! '{name}' was drawn in the sand.`
* **Division/modulo by zero:** `Mark it zero! Division by zero—you're entering a world of pain.`
* **Type mismatch:** `Obviously you're not a golfer. {detail}`
* **Index out of bounds:** `Over the line, Smokey! Index {index} is out of bounds.`
* **Wrong argument count:** `What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.`
* **Calling non-function:** `Forget it, Donny. You're out of your element—'{name}' is not callable.`
* **Stack overflow guard:** `Nothing is fucked?! Maximum recursion depth ({max}) exceeded.`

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

## 4. Proposed Architecture & Design Decisions

### Project Structure

```text
src/
├── Directory.Build.props
├── Dudelang.slnx
├── Dudelang.Core/
│   ├── Diagnostics/
│   │   ├── SourceSpan.cs
│   │   ├── DudeError.cs
│   │   └── DudeException.cs          # Base + DudeSyntaxException, DudeRuntimeException
│   ├── Lexing/
│   │   ├── TokenType.cs
│   │   ├── Token.cs
│   │   ├── PhraseTable.cs            # Longest-match multi-word keyword definitions
│   │   └── Lexer.cs
│   ├── Parsing/
│   │   ├── Expr.cs                   # Sealed record hierarchy
│   │   ├── Stmt.cs                   # Sealed record hierarchy
│   │   └── Parser.cs                 # Recursive-descent parser
│   └── Runtime/
│       ├── DudeValue.cs              # Sealed record hierarchy (Number, String, Bool, Null, List, Function, BuiltIn)
│       ├── DudeEnvironment.cs        # Lexical scope chain with mutability tracking
│       ├── BuiltIns.cs               # Standard library registration
│       ├── InterpreterOptions.cs     # Injectable Output, Input, Random, Sleep, MaxCallDepth
│       └── Interpreter.cs            # Tree-walking evaluator
├── Dudelang.Cli/
│   ├── Program.cs                    # CLI entry point (run, --tokens, --ast, repl)
│   └── Repl.cs                       # Multi-line aware interactive prompt
└── Dudelang.Tests/
    ├── LexerTests.cs
    ├── ParserTests.cs
    ├── InterpreterTests.cs
    ├── ErrorMessageTests.cs
    └── EndToEndExampleTests.cs
examples/
├── hello.dude
├── fizzbuzz.dude
├── bowling_score.dude
└── nihilists_try_catch.dude
```

### Critical Implementation Details

1. **Multi-Word Keyword Lexing (`PhraseTable` + `Lexer`):**
   * Check comments (`DONNY:` and `I AM THE WALRUS` … `V.I. LENIN`) **before** phrase matching.
   * Sort all multi-word and single-word keywords in `PhraseTable` by **descending word count, then descending character length** (longest-match-first).
   * Match phrases **case-insensitively**, collapsing runs of horizontal spaces/tabs between words (never spanning across newlines), and require a **word boundary** at the end of a phrase (so `IS` never matches the prefix of `ISLAND`).
   * Preserve apostrophes and commas inside keyword phrases (`I'M`, `I'LL`, `IT'S`, `WHERE'S`, `LET'S`, `YOU'RE`, `WELP,`, `ALL RIGHT,`, `THIS IS NOT NAM,`). Treat commas inside keyword phrases as optional in `PhraseTable` matching so minor punctuation omissions do not break user scripts.
2. **Control Flow in the Interpreter:**
   * Use internal lightweight signal exceptions (`ReturnSignal`, `BreakSignal`, `ContinueSignal`) caught only by their owning `Function` or loop frame—never caught by `NOTHING IS FUCKED HERE` (`try/catch`).
   * Only `DudeRuntimeException` is caught by `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <err>`.
   * Track call depth in `Interpreter` (default `MaxCallDepth = 512`) so infinite recursion raises a clean `DudeRuntimeException` instead of crashing the .NET host.
3. **Testability (`InterpreterOptions`):**
   * Inject `TextWriter Output`, `TextReader Input`, `Random Random`, and `Action<int> Sleep` so all unit and end-to-end tests run deterministically without touching real console I/O or sleeping in real time.
4. **REPL Block Tracking (`Repl.cs`):**
   * Track nesting depth: increment on block openers (`AM I WRONG THAT`, `KEEP ROLLING WHILE`, `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER`, `THIS IS WHAT HAPPENS WHEN YOU`, `NOTHING IS FUCKED HERE`) and decrement on `SHUT THE FUCK UP DONNY`. Buffer lines with a continuation prompt (`... > `) until depth returns to `0`.

### Alternatives Considered

* **Tree-walking interpreter (chosen):** Fastest path to a working, debuggable language with rich source-span error messages and an interactive REPL; cleanly separates front end (`Lexing`/`Parsing`) from execution (`Runtime`) so a bytecode VM or C# transpiler can be added later without changing the grammar.
* **Bytecode VM / C# transpiler (deferred):** Higher initial complexity and slower iteration while the verbose grammar is still evolving.

## 5. Ordered Implementation Steps

1. **Step 1 — Solution Scaffold**
   * Create `src/Directory.Build.props`, `src/Dudelang.slnx`, `src/Dudelang.Core/Dudelang.Core.csproj`, `src/Dudelang.Cli/Dudelang.Cli.csproj`, and `src/Dudelang.Tests/Dudelang.Tests.csproj`.
   * *Completion criteria:* `dotnet build src/Dudelang.slnx` and `dotnet test src/Dudelang.slnx` succeed cleanly.
2. **Step 2 — Diagnostics & Runtime Value Model**
   * Implement `SourceSpan`, `DudeError`, `DudeSyntaxException`, `DudeRuntimeException`, and the `DudeValue` record hierarchy with formatting (`ToDisplayString()`) and truthiness (`IsTruthy()`).
   * *Completion criteria:* Unit tests verify truthiness, equality, and display formatting for all value types.
3. **Step 3 — Lexer & Multi-Word Phrase Table**
   * Implement `TokenType`, `Token`, `PhraseTable`, and `Lexer` covering comments, strings/escapes, numbers, symbols, identifiers, and all multi-word keywords.
   * *Completion criteria:* `LexerTests` passes for every keyword, operator alias, word-boundary edge case (e.g., `ISLAND`, `NOTHINGNESS`), both comment styles, and exact line/column spans.
4. **Step 4 — AST & Recursive-Descent Parser**
   * Implement `Expr` and `Stmt` records and `Parser` with full operator precedence, optional program bookends, `if`/`else if`/`else`, `while`, `for-each`, functions, `try`/`catch`, `throw`, `assert`, list literals, and `SLIP ... UNDER MY DOOR`.
   * *Completion criteria:* `ParserTests` verifies precedence, nested blocks, optional bookends, and themed syntax errors on malformed input.
5. **Step 5 — Interpreter, Lexical Scoping & Built-ins**
   * Implement `DudeEnvironment`, `BuiltIns`, `InterpreterOptions`, and `Interpreter`.
   * *Completion criteria:* `InterpreterTests` and `ErrorMessageTests` pass for arithmetic, string concatenation, closures/recursion, `const` immutability, `break`/`continue`, `try`/`catch`, `assert`, list mutation, all 5 built-ins, and all 9 themed error messages.
6. **Step 6 — CLI Runner & Interactive REPL**
   * Implement `Program.cs` (`dudelang run <file.dude>`, `dudelang <file.dude>`, `--tokens`, `--ast`, exit code `0` on success / `1` on Dudelang error / `2` on usage error) and `Repl.cs` (multi-line buffering, persistent session environment, `.exit` / `WELP, THAT ABOUT DOES HER` to quit).
   * *Completion criteria:* Running CLI against `.dude` files and piping multiline input into the REPL works cleanly.
7. **Step 7 — Sample `.dude` Programs & End-to-End Tests**
   * Add `examples/hello.dude`, `examples/fizzbuzz.dude`, `examples/bowling_score.dude`, and `examples/nihilists_try_catch.dude`. Add `EndToEndExampleTests` that execute each example file and assert exact stdout.
   * Update `README.md` (following `.github/agents/Repository-Readme.agent.md`) only if requested.
   * *Completion criteria:* All examples run cleanly via `dotnet run --project src/Dudelang.Cli -- run examples/<file>.dude` and `dotnet test src/Dudelang.slnx` is 100% green.

## 6. Verification Matrix

| Area | Verification Command / Test Suite | Expected Outcome |
| --- | --- | --- |
| Build & Analyzers | `dotnet build src/Dudelang.slnx` | 0 errors, 0 nullable warnings |
| Unit & E2E Tests | `dotnet test src/Dudelang.slnx` | All `LexerTests`, `ParserTests`, `InterpreterTests`, `ErrorMessageTests`, `EndToEndExampleTests` pass |
| CLI File Execution | `dotnet run --project src/Dudelang.Cli -- run examples/fizzbuzz.dude` | Prints expected 15-line FizzBuzz output, exit code `0` |
| Error Handling | Run a `.dude` snippet with division by zero and undefined variable | Prints themed Lebowski error with line/column, exit code `1` |
| REPL | Launch `dotnet run --project src/Dudelang.Cli` and enter a multi-line `if` block | Prompts `... > ` until `SHUT THE FUCK UP DONNY`, then evaluates |

## 7. Risks & Mitigations

* **Identifier vs. keyword collisions:** Short English words like `IS`, `IN`, `AS`, `FOR`, `NOT`, `AND` are part of multi-word phrases. *Mitigation:* Longest-match-first lexing plus strict word-boundary checks; document reserved single words (`IS`, `IN`, `AS`, `NOT`, `PLUS`, `MINUS`, `TIMES`, `MODULO`, `NOSSING`, `BUMMER`) so users do not name variables after them.
* **Punctuation friction in verbose phrases:** Remembering exact commas or apostrophes (`WELP,`, `ALL RIGHT,`, `I'M`) can be annoying. *Mitigation:* Make commas inside multi-word keywords optional in `PhraseTable` while keeping the canonical spelling in docs and examples.
* **Statement ambiguity between assignment and `IT'S`:** `NEW SHIT HAS COME TO LIGHT FOR x IT'S <expr>` is unambiguous because `NEW SHIT HAS COME TO LIGHT FOR` opens the statement and `IT'S` separates the lvalue (`ident` or `ident[index]`) from the RHS expression.
