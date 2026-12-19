❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/RepositoryTemplate-336x220.png" alt="Dudelang">

  <h1>Changelog</h1>

</div>

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased] (targeting 0.1.0.0)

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
- Parser and printer tests, including nesting-limit boundaries and a randomized token test.

### Changed

- Toolchain moved to .NET 11 and C# 15, with the SDK pinned in `global.json`.

- Lexical rules settled in Step 3: `.5` and `5.` are not numbers, a letter or underscore directly after a number (such as `12abc`) is an error, only spaces and tabs count as horizontal whitespace (a non-breaking space is an unexpected character), and LF, CRLF, and CR all end a line.
- Parser rules settled in Step 4: every bad statement is reported at once, only the innermost of several unclosed blocks is reported (also when the end bookend follows), keywords in errors use their canonical spelling, and a call in parentheses may stand alone as a statement.

### Fixed

- Displaying a list with heavily shared sub-lists no longer takes exponential time; display stops after 10,000 elements and ends with `...`.
- Comparing lists that reach a shared sub-list past the nesting-depth limit now raises the depth guard regardless of which occurrence is reached first.
- Comparing a cycle through exactly 128 lists now reports equal instead of raising the depth guard.

***

❰ [Back to repository main page](../README.md)
