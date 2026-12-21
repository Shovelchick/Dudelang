❰ [Dudelang](../../README.md) ❬ [Release notes](./README.md) ❬ Release 0.1.0.0

<div align="center">

  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../../.github/logo/DudelangLogo-Minimalist.png">
    <img src="../../.github/logo/DudelangLogo-Minimalist-Light.png" alt="Dudelang logo" width="336">
  </picture>

  <h1>Version 0.1.0.0 Release notes</h1>

</div>

| CONTENTS                                  |
|:------------------------------------------|
| [About this release](#about-this-release) |
| [Source code](#source-code)               |
| [Known issues](#known-issues)             |
| [Repository](#repository)                 |
| [Miscellaneous](#miscellaneous)           |

## About this release

Version 0.1.0.0 is the first release of Dudelang, dated December 21, 2026 and
tagged `v0.1.0.0`. It is an early, alpha-stage foundation.
It covers Step 1 (solution scaffold and
CI), Step 2 (diagnostics and runtime value model, with its review), Step 3
(lexer and phrase table), Step 4 (syntax tree, printer, and parser), Step 5A
(interpreter for variables, expressions, and statements, with its review), Step
5B (functions, closures, and built-ins, with its review), Step 5C (error
handling, limits, and runner, with its review), Step 6 (command-line
runner and REPL, with its review), Step 7 (sample programs and
end-to-end tests, with its review), Step 8 (language reference, with
its review), Step 9 (XML documentation and formatting), Step 10A
(hardening: stress, randomized, and cross-platform tests), and Step 10B
(the full v0.1 review, which also reviewed Step 10A) of the
[implementation plan](../dev/Implementation-Plan-Updated.md).

## Source code

### Added

* Solution `src/Dudelang.slnx` with `Dudelang.Core`, `Dudelang.Cli`, and `Dudelang.Tests`.
* Themed diagnostics in `Dudelang.Core`: `SourceSpan`, `DudeError`, `DudeException` (with syntax and runtime variants), and `Messages`, which holds every message template from the plan.
* `DudeLimits`, the evaluation limits for nesting depth, display size, and string length.
* The `DudeValue` hierarchy (numbers, strings, Booleans, lists) with display, truthiness, and cycle-safe, depth-limited `ValueEquals`.
* The lexer in `Dudelang.Core/Lexing`: `Lexer`, `Token`, `TokenType`, `LexResult`, and `PhraseTable`. It matches multi-word phrases longest-first and case-insensitively, accepts optional commas and curly apostrophes, handles both comment styles and strings with mixed straight or curly double quotes, reads numbers and symbols, and tracks open brackets so the REPL can tell when input is incomplete.
* Themed messages for every lexical error, each reported at an exact location.
* The command-line runner in `Dudelang.Cli` (`CliApp`, `Program`, and `Repl`): run a file, `--tokens`, `--ast`, and an interactive REPL with persistent variables, `... > ` continuation lines, `.cancel`, and `.exit`. Errors are written as `file:line:column: message` on standard error. CLI and REPL tests drive both through readers and writers.
* The parser in `Dudelang.Core/Parsing`: `Parser`, `ParseResult`, the `Expr` and `Stmt` syntax tree, and `AstPrinter`. It follows the grammar in the plan, limits source nesting to 256 levels, and tells the REPL when input is unfinished rather than invalid.
* `AstPrinter` writes the tree as one S-expression per statement, the format the CLI's `--ast` option shows.
* Themed messages for every parser error, each reported at an exact location.
* The first part of the interpreter in `Dudelang.Core/Runtime`: `Interpreter` and `InterpreterOptions`. It runs variables, constants, every operator, lists and indexing, print, input, `if`, `while`, `for-each`, `break`/`continue`, asserts, and `SLIP`.
* Functions: declarations, calls, return values, recursion, and closures that keep their defining scope. At most 512 calls may be active at once; the host can change this with `InterpreterOptions.MaxCallDepth`.
* The five built-ins: `WHITE_RUSSIAN` (display string), `BONES_OR_CLAMS` (to a number), `STRANDS` (length), `SOMETIMES_YOU_EAT_THE_BAR` (random whole number), and `SHOMER_SHABBAS` (sleep). They live outside the global scope, so programs can reuse their names. The host can supply the random generator and the sleep through `InterpreterOptions`.
* `try`/`catch` and `throw`. The catch variable holds the error's message without its location, or the display string of the thrown value. Only Dudelang's own runtime errors can be caught; syntax errors stop a program before it runs, and .NET exceptions from the host pass through.
* `DudeRunner`, the way to run source from C#. It parses and runs on a thread with a 64 MB stack, returns the `ParseResult` (with every syntax error, if any), and passes exceptions to the caller unchanged. Sources run by the same runner share their global scope.
* If the host stack runs low before a limit is reached, a program now gets the nesting-depth error, which it can catch. Before, a .NET exception ended the run.
* `InterpreterOptions.MaxParseDepth`, which lets the host change the source nesting limit of 256.
* Themed messages for every kind of bad argument to a built-in, and for calling a value that has no name.
* Themed messages for every kind of type mismatch. Every runtime error is reported at an exact location.
* Four sample programs in `examples/`: `hello.dude`, `fizzbuzz.dude`, `bowling_score.dude`, and `nihilists_try_catch.dude`. Between them they use functions, recursion, loops, lists, `SLIP`, the built-ins, `try`/`catch`/`throw`, and asserts.
* `EndToEndExampleTests`, which run every sample program through `DudeRunner` and through the command line and check the exact output, plus the plan's four conformance samples (C1 to C4) with their agreed results. The sample programs are copied next to the test build so the tests find them.
* A maximum string length of 1,000,000 UTF-16 code units (`DudeLimits.MaxStringLength`). Making a longer string with `PLUS`, or displaying a list whose text would be longer, raises `Nothing is fucked?! Maximum string length (1000000) exceeded.` It points where the nesting-depth error would (the `PLUS`, the argument of `WHITE_RUSSIAN`, or the value being printed or thrown), and a program can catch it. String literals in source are not limited.
* Step 10A hardening tests:
  * `StressTests`: every limit at its exact boundary, one past it, and far past it, for parentheses, lists, `NOT`, `!`, unary minus, indexes, argument lists, and blocks; thousands of statements; operator, call, and index chains of 100,000 links; large lists; long strings; mutual recursion; cyclic, shared, and deeply nested lists through display and equality; and a REPL that carries on after each kind of failure. Probes that could end the process run the real `dudelang` command in a child process and check that it exits normally with a themed message.
  * `RandomizedSpellingTests`: the sample programs and two test programs are rewritten 40 times each with random keyword case, curly or straight apostrophes, optional commas, extra spaces and tabs, and symbol or phrase operators, and must give the same syntax tree and results. The seed is fixed and appears in any failure; `DUDELANG_TEST_SEED` tries others.
  * `LineEndingTests`: files with LF, CRLF, or CR line endings, in UTF-8 with or without a byte order mark, give the same output, error locations, tokens, and syntax tree, and the REPL accepts LF and CRLF input.
  * `StackHeadroomTests`: each limit must fit in 8 MB of stack. Measured on macOS (Apple silicon, Debug build), the most any single limit needs is 1.34 MB (512 active calls); 256 levels of source nesting need 0.33 to 0.73 MB, and displaying and comparing 128-deep lists needs 0.27 MB. 512 calls that each nest 100 unary minuses need 43 MB, and with 250 they end in the catchable nesting-depth error. The new CI step records the same figures for Linux and Windows.
* XML documentation comments on every public type and member of `Dudelang.Core` and `Dudelang.Cli`. No code behavior or signatures changed.
* Tests for diagnostics, messages, values, the lexer, the phrase table, the parser, the printer, and the interpreter, including randomized tests. The Step 5A review added tests for errors on values that are themselves operations or index chains, `Infinity` and `NaN` as an index, the nesting guard from either side of `PLUS` and from `IS NOT`, and the output's own line ending. Step 5B added tests for returns, closures, recursion, call errors, the call limit and its recovery, and each built-in at and past its bounds. The Step 5B review added tests for closures made in a `while` body, an argument that changes the variable being called, where the call limit is reported for a prefixed call, the default random generator and sleep, and more edge cases for built-in arguments. Step 5C added tests for `try`/`catch` and `throw`, the exact message and location of every kind of runtime error, recursion at 500, 512, and 513 calls, recovery after the limit, and host exceptions. The Step 5C review added tests for 512 calls that each sit inside a deeply nested expression, all calls being available again after a host exception, and errors caught and thrown again where the stack has run out. The Step 6 review added tests for the exact text of runtime and syntax errors on the command line, every syntax error in a file being reported, a missing file with `--tokens` and `--ast`, mismatched and open brackets inside an open block in the REPL, functions kept between entries, and a program reading the next line of a REPL session. The Step 7 review added no tests. Step 8 added `LanguageReferenceTests`, which run every example in the language reference (more than 100 of them) and check that the reference still names every message template, keyword phrase, token kind, operator spelling, reserved word, and limit, that the command-line and REPL examples match what the program prints, and that every link to a heading in the reference works. The Step 8 review added tests for the three syntax errors that the reference describes without an example (a number too large, a non-breaking space, and nesting past 256 levels), and for the links from the manual index into the reference.

### Changed

* The toolchain is .NET 11 (`net11.0`) and C# 15, with the SDK pinned in `global.json`.
* Display rules decided during Step 2:
  * Numbers always display as plain digits, never with an exponent.
  * Curly double quotes inside strings shown within a list are escaped.
  * A list's display stops after 10,000 elements and ends with `...`.
* Lexical rules decided during Step 3:
  * `.5` and `5.` are syntax errors; a decimal point needs a digit on both sides.
  * Only spaces and tabs are horizontal whitespace. Other space characters, such as a non-breaking space, are unexpected characters.
  * LF, CRLF, and a lone CR all end a line.
  * Lexical errors use the general themed syntax-error message with a specific detail (see the plan, section 3).
* Parser rules decided during Step 4:
  * Every bad statement is reported at once. If the lexer found errors, only those are shown.
  * When several blocks are left open, only the innermost one is reported, also when `WELP, THAT ABOUT DOES HER` follows.
  * Keywords in error messages use their canonical spelling, however they were typed.
  * A call in parentheses, such as `(f(1))`, may stand alone as a statement.
  * A line that starts with an expression followed by something that cannot continue it, such as `print x`, is reported at its first token, because the first word is usually the mistake.
* Runtime rules decided during Step 5A:
  * A statement that declares or changes a name runs its expressions first, then looks the name up and checks it.
  * A `for-each` variable shares the scope of the loop body, so declaring it again directly in the body is an error. Function parameters follow the same rule.
  * Type-mismatch messages name operators by their phrase, even when the symbol was typed.
* Runtime rules decided during Step 5B:
  * Function parameters can be reassigned.
  * Argument-count errors show the name a function was declared with, even when it is called through another variable.
  * Call errors point at the start of the call. A bad argument to a built-in is reported at that argument.
  * `BONES_OR_CLAMS` ignores only spaces, tabs, and line breaks around a number.
* Steps 6, 7, and 8 add no new language rules. Exit codes are 0 (success), 1 (syntax error or uncaught runtime error), and 2 (bad arguments or an unreadable file).
* Runtime rule decided during Step 5C: a `throw` that nothing catches is reported at the start of the statement.
* REPL rule decided during the Step 6 review: `WELP, THAT ABOUT DOES HER` ends the session in any spelling the language accepts for it (any case, with or without the comma, extra spaces, or a comment on the line), but not with anything else on the line.
* Rules decided during the Step 10B review:
  * A mistake typed in the REPL while a block, bracket, or block comment is still open is reported on its own. Before, it came with a false error for the missing `SHUT THE FUCK UP DONNY`, closing bracket, or `V.I. LENIN`, which was listed first. The end of input still reports what is left open.
  * On Windows, the command line reads and writes files and pipes as UTF-8 and a console window as Unicode, so the em-dash in the division-by-zero and not-callable messages, and any non-ASCII text a program prints or reads, come through whatever the console's code page. The console's code page is not changed.
  * `SHUT THE FUCK UP DONNY: note` stays a syntax error, because the phrase takes the word `DONNY`. The language reference now warns about it and shows `SHUT THE FUCK UP DONNY DONNY: note` instead.

### Fixed

* Step 5A review: the plan now says calls and indexing are located at their first token, as the parser already does. The review found no defects in how programs run.
* Step 5B review: no defects found in how programs run.
* Step 5C review: no defects found in how programs run.
* Step 6 review: no defects found in how files run or how the REPL sorts its input. Typing the quit phrase without its comma, or with extra spaces, now ends the session instead of being silently ignored.
* Step 7 review: no defects found in the sample programs or their tests. `bowling_score.dude` now builds its lists of rolls with a recursive function, and `hello.dude` prints `Bowlers on the lane: 4` instead of `Bowlers on lane 4: 4`.
* Step 8: the language reference's example that reads input did not say which lines it reads, and so printed `Input ended.` instead of the documented result. It now lists its input. No defects were found in how programs run.
* Step 10A: a program that keeps doubling a string now ends in a themed error that it can catch, instead of a .NET exception that it could not. The hardening tests found no other defects.
* Step 10B review (the full v0.1 review, also covering Step 10A): no defects found in how programs run, and nothing that blocks tagging v0.1. It fixed the false REPL error and the Windows console encoding described under Changed, and added tests for both: REPL tests for mistakes inside open blocks and brackets, and `ConsoleEncodingTests`, which run the real `dudelang` command in a child process and check that UTF-8 input, output, and the em-dash come through. The Windows console window itself can't be tested automatically.
* Step 8 review: no defects found in how programs run. Four sentences in the language reference were corrected: the size at which a number literal is too large (about 1.8 × 10^308, not 308 digits), the count of falsy values in the truthiness example, `throw` among the places the display limit applies, and how list equality handles cycles and deep nesting.
* Displaying lists with heavily shared sub-lists no longer takes exponential time.
* A shared sub-list reached again past the nesting-depth limit now raises the depth guard whichever occurrence is compared first.
* A cycle through exactly 128 lists now compares as equal instead of raising the depth guard, matching how it displays.
* The plan's nesting-limit section is corrected: long operator and call chains add no parse depth, so every walker over the tree must follow them with a loop.

### Removed

None.

## Known issues

None.

## Repository

* Added the approved implementation plan and step-by-step guide in `docs/dev/`, plus a second-opinion review.
* Added CI (`.github/workflows/ci.yml`) that restores, builds, and tests on Linux, Windows, and macOS for every pull request and for pushes to `development` and `main`.
* Replaced the README template with the Dudelang README.
* Added the language reference manual, `docs/man/LANGUAGE-REFERENCE.md`, and in Step 8 brought it up to date and added the manual index, `docs/man/README.md`. The reference now covers `try`/`catch` and `throw`, the command line and REPL, `DudeRunner`, the sample programs, the reserved words, and an example for every error message. Examples that the tests found out of date were fixed, and one that read input now says which lines it reads. The root README and the changelog were updated to match.
* Added `.editorconfig` with the formatting rules, and a CI step on Linux that runs `dotnet format src/Dudelang.slnx --verify-no-changes`. The existing code already passed it, so no code was reformatted.
* Step 10A added a CI step that records how much stack each limit needs on each platform. It is informational and never fails the build.
* Replaced the template logo with the Dudelang logo (minimalist version) in the README and every page under `docs/`.

## Miscellaneous

None.

<br/>

***

❰ [Dudelang](../../README.md) ❬ [Release notes](./README.md) ❬ Release 0.1.0.0
