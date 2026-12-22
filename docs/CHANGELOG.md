❰ [Back to repository main page](../README.md)

<div align="center">

  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../.github/logo/DudelangLogo-Minimalist.png">
    <img src="../.github/logo/DudelangLogo-Minimalist-Light.png" alt="Dudelang logo" width="336">
  </picture>

  <h1>Changelog</h1>

</div>

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Added

- Any line that starts a statement can optionally open with `DUDE,`.

### Changed

- **Breaking:** comments now start with `REM` instead of `DONNY:`, and `REM` must be the first thing on its line. A comment after code is a syntax error.
- **Breaking:** variables are declared with `MARK <name> AS <value>` instead of `THIS WAS A VALUED <name> IT REALLY TIED THE ROOM TOGETHER AS <value>`. `MARK` is now a reserved word.
- **Breaking:** append is written `SLIP <value> UNDER MY <name>` instead of `SLIP <value> UNDER MY DOOR <name>`.
- **Breaking:** print is written `BLATHER <value>` instead of `I'LL TELL YOU WHAT I'M BLATHERING ABOUT <value>`. `BLATHER` is now a reserved word.
- **Breaking:** else-if is written `HAS IT EVER OCCURRED TO YOU THAT <condition>`, without `MAN`.
- **Breaking:** a constant is declared with `DRAW A LINE IN THE SAND FOR <name> AS <value>`, not `DRAWING`.
- **Breaking:** a while loop is written `I'M STAYING WHILE <condition>` instead of `KEEP ROLLING WHILE <condition>`.
- **Breaking:** else is written `PLAN B` instead of `ALL RIGHT, PLAN B`.

### Removed

- **Breaking:** the `I AM THE WALRUS` … `V.I. LENIN` block comment. Start every line of a longer comment with `REM`.

## [0.1.0.0] - 2026-12-21

> Please see the [release notes](rn/rn0.1.0.0.md) for more details.

### Added

- Approved v0.1 implementation plan and step-by-step build guide in `docs/dev/`.
- Solution scaffold: `Dudelang.Core`, `Dudelang.Cli`, and `Dudelang.Tests` (xUnit v3), with central package management.
- Continuous integration on Linux, Windows, and macOS for every pull request.
- Themed diagnostics: source spans, `DudeError`, syntax and runtime exceptions, and the message templates.
- Runtime value model for numbers, strings, Booleans, and lists, with display, truthiness, and cycle-safe, depth-limited equality.
- Lexer and multi-word phrase table: longest-match, case-insensitive phrases with optional commas and curly apostrophes, both comment styles, strings with straight or curly double quotes, numbers, and bracket tracking. Source with errors never throws; every lexical error is collected with an exact location.
- Themed messages for each lexical error (unexpected character, unterminated string, unknown escape, unterminated block comment, and unclosed, mismatched or unmatched brackets).
- Lexer and phrase-table tests, including a randomized fuzz test.
- Syntax tree, recursive-descent parser, and `AstPrinter`, covering the full v0.1 grammar. Source with errors never throws; every bad statement is reported with its location, and unfinished input is told apart from invalid input.
- Themed messages for each parser error (unexpected tokens, chained comparisons, bare expressions, duplicate parameters, misplaced bookends, and stray block keywords).
- Interpreter, first part: variables, constants, lexical scopes, every operator, lists and indexing, print, input, `if`, `while`, `for-each`, `break`/`continue`, asserts, and `SLIP`.
- Functions with closures and recursion, limited to 512 active calls, and the five built-ins: `WHITE_RUSSIAN`, `BONES_OR_CLAMS`, `STRANDS`, `SOMETIMES_YOU_EAT_THE_BAR`, and `SHOMER_SHABBAS`. Programs can reuse the name of a built-in.
- `try`/`catch` and `throw`. A catch gets the error's message without its location, or the thrown value as text. Only Dudelang's own runtime errors can be caught.
- `DudeRunner`, which parses and runs source on a thread with a 64 MB stack, so programs can use all 512 active calls whatever thread the host is on. If the stack still runs low, the program gets the nesting-depth error, which it can catch, instead of crashing the process.
- `InterpreterOptions.MaxParseDepth`, which lets the host change how deeply source may nest.
- Command-line runner, `dudelang`: run a `.dude` file (with or without `run`), `--tokens` and `--ast` to dump the tokens or syntax tree, and exit codes for success (0), Dudelang errors (1), and bad arguments or unreadable files (2). Errors are written to standard error as `file:line:column: message`.
- Interactive REPL, started by running `dudelang` with no arguments: variables persist between entries, an unfinished block shows the `... > ` prompt, errors don't end the session, `.cancel` discards an unfinished entry, and `.exit` ends the session.
- CLI and REPL tests that drive both through readers and writers.
- Themed messages for each kind of bad argument to a built-in, and for calling a value that has no name.
- Themed messages for each kind of type mismatch, and a location for every runtime error.
- Sample programs in `examples/`: `hello.dude`, `fizzbuzz.dude`, `bowling_score.dude` (scores ten-pin games with functions, loops, lists, `SLIP`, and asserts), and `nihilists_try_catch.dude` (catches every kind of runtime error, including runaway recursion).
- End-to-end tests that run each sample program, through `DudeRunner` and through the command line, and the plan's four conformance samples with their agreed results.
- Parser and printer tests, including the 256-level nesting limit for every kind of block, long operator and call chains, and a randomized token test.
- Tests for the exact message, location, and caught text of every kind of runtime error, for recursion to exactly 512 calls and one past it, and for host exceptions passing through unchanged.
- Interpreter tests, including scoping, evaluation order, closures, the built-ins at and past their bounds, operator, index, and call chains of 20,000 links, and the location of every runtime error.
- Manual index, `docs/man/README.md`.
- XML documentation comments on every public type and member of `Dudelang.Core` and `Dudelang.Cli`.
- An `.editorconfig` with the formatting rules, and a CI step that checks them with `dotnet format --verify-no-changes`.
- Language reference examples that cover every construct, operator and its symbol, literal, value rule, built-in, and error message, with an example for each of the reserved words and for break and continue, void returns, index assignment, `AND ALSO DUDE`, `OR MAYBE`, `NOT`, `WHITE_RUSSIAN`, closures, and block comments. Each example is followed by its exact output, input, or error.
- A maximum string length, `MaxStringLength` (1,000,000 UTF-16 code units). `PLUS`, or displaying a list, that would make a longer string raises `Nothing is fucked?! Maximum string length (1000000) exceeded.`, which a program can catch. String literals are not limited.
- Stress tests (`StressTests`): every limit at its exact boundary and far past it, for every kind of source nesting; thousands of statements; operator, call, and index chains of 100,000 links; lists of 200,000 elements; mutual recursion; cyclic, shared, and deeply nested lists; and the REPL carrying on after each kind of failure. Probes that could end the process run the real `dudelang` command in a child process.
- Randomized rewrite tests (`RandomizedSpellingTests`) with a fixed, logged seed: random keyword case, curly or straight apostrophes, optional commas, extra spaces and tabs, and symbol or phrase operators must give the same syntax tree and results. `DUDELANG_TEST_SEED` picks other seeds.
- Line-ending and encoding tests (`LineEndingTests`): LF, CRLF, and CR files, UTF-8 with and without a byte order mark, give the same output, errors, locations, tokens, and syntax tree.
- Stack tests (`StackHeadroomTests`): each limit must fit in 8 MB of stack, an eighth of what `DudeRunner` reserves, and a CI step records how much stack each limit needs on Linux, Windows, and macOS.
- `LanguageReferenceTests`, which run every example in the language reference and fail when the reference drifts from the language: a message template, keyword, token kind, operator spelling, limit, reserved word, REPL transcript, or `--tokens` and `--ast` output that does not match the code, or a link to a heading that does not exist.

### Changed

- Toolchain moved to .NET 11 and C# 15, with the SDK pinned in `global.json`.

- Lexical rules settled in Step 3: `.5` and `5.` are not numbers, a letter or underscore directly after a number (such as `12abc`) is an error, only spaces and tabs count as horizontal whitespace (a non-breaking space is an unexpected character), and LF, CRLF, and CR all end a line.
- Parser error wording settled in the Step 4 review: a line that starts with an expression followed by something that cannot continue it (such as `print x`) is reported at its first token.
- Parser rules settled in Step 4: every bad statement is reported at once, only the innermost of several unclosed blocks is reported (also when the end bookend follows), keywords in errors use their canonical spelling, and a call in parentheses may stand alone as a statement.
- The Dudelang logo (the minimalist version) replaces the template logo in the README and the documentation pages.
- Runtime rules settled in Step 5A: a statement that declares or changes a name runs its expressions before it looks the name up, and a `for-each` variable cannot be declared again directly in the loop body.
- Runtime rules settled in Step 5B: function parameters can be reassigned but not declared again directly in the body, argument-count errors show the name a function was declared with, and `BONES_OR_CLAMS` ignores only spaces, tabs, and line breaks around a number.
- The language reference manual `docs/man/LANGUAGE-REFERENCE.md` was added in Step 5B and brought up to date in Step 8. It now describes `try`/`catch` and `throw`, the command line and REPL, `DudeRunner` and embedding, the sample programs, and (since Step 10A) the maximum string length.
- Runtime rule settled in Step 5C: a `throw` that nothing catches is reported at the start of the statement.
- REPL rule settled in the Step 10B review: a mistake typed while a block, bracket, or block comment is still open is reported on its own, without a false error for the missing terminator, closing bracket, or `V.I. LENIN`. The end of input still reports what is left open.
- On Windows, the command line reads and writes files and pipes as UTF-8 and a console window as Unicode, so the em-dash in two error messages and any non-ASCII program text come through whatever the console's code page (Step 10B review).
- The language reference warns that `SHUT THE FUCK UP DONNY: note` is a syntax error, because the phrase takes the word `DONNY` (Step 10B review).
- REPL rule settled in the Step 6 review: `WELP, THAT ABOUT DOES HER` ends the session in any spelling the language accepts for it (any case, with or without the comma, extra spaces, or a comment on the line). Before, only the exact spelling worked, and other spellings were silently ignored.

### Fixed

- Step 10B review (the full v0.1 review, also covering Step 10A): no defects found in how programs run, and nothing that blocks tagging v0.1. It fixed the false REPL error and the Windows console encoding listed under Changed, with REPL tests and `ConsoleEncodingTests`, which check UTF-8 input, output, and the em-dash through the real `dudelang` command in a child process.
- A program that keeps doubling a string now ends in a themed error it can catch. Before Step 10A it ended in a .NET `OverflowException` that it could not catch. The hardening tests found no other defects.
- Step 8 review: no defects found in how programs run. Four sentences in the language reference were corrected: a number literal is too large when it is larger than about 1.8 × 10^308, not when it has more than 308 digits; seven example values are falsy, not eight; the display limit also applies to `throw`; and list equality is described as cycle-safe with a separate nesting limit. The review added tests for the three syntax errors that the language reference describes without an example (a number too large, a non-breaking space, and nesting past 256 levels), and for the links from the manual index into the reference.
- Step 7 review: no defects found in the sample programs or their tests. `bowling_score.dude` now builds its lists of rolls with a recursive function, so one example shows recursion that finishes, and `hello.dude` prints `Bowlers on the lane: 4` instead of the easily misread `Bowlers on lane 4: 4`.
- Step 6 review: no defects found in how files run or how the REPL sorts its input. The review added tests for the exact error lines from the command line, every syntax error in a file being reported, a missing file with `--tokens` and `--ast`, brackets inside an open block in the REPL, functions kept between entries, and input read by a program in the REPL.
- Step 5B and 5C reviews: no defects found in how programs run. The reviews added tests for closures made in loops, call limits inside nested expressions, recovery after host exceptions, and errors thrown again where the stack has run out.
- Step 5A review: the plan now says calls and indexing are located at their first token, as the parser already does. The review found no defects in how programs run.
- Displaying a list with heavily shared sub-lists no longer takes exponential time; display stops after 10,000 elements and ends with `...`.
- Comparing lists that reach a shared sub-list past the nesting-depth limit now raises the depth guard regardless of which occurrence is reached first.
- Comparing a cycle through exactly 128 lists now reports equal instead of raising the depth guard.
- The plan no longer claims expressions are bounded by the parse-depth limit: long operator and call chains add no depth, so every walker over the tree must follow them with a loop.

***

❰ [Back to repository main page](../README.md)
