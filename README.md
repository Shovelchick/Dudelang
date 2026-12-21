<!--
  README.md for the Dudelang repository.
-->

> [!WARNING]
> Dudelang is in early development. The repository currently contains the
> solution scaffold, diagnostics, runtime value model, lexer, parser,
> interpreter, a command-line runner with an interactive REPL, four sample
> programs, a language reference, and stress and cross-platform tests. The
> standard library is limited to the five built-ins. The final v0.1 review is
> done, and the first release is 0.1.0.0.

***

<div align="center">

  <picture>
    <source media="(prefers-color-scheme: dark)" srcset=".github/logo/DudelangLogo-Minimalist.png">
    <img src=".github/logo/DudelangLogo-Minimalist-Light.png" alt="Dudelang logo" width="672">
  </picture>

  <br>
  <br>

  ![Stage: Alpha](https://img.shields.io/badge/Stage-Alpha-red)&nbsp;
  ![License: Apache 2.0](https://img.shields.io/badge/License-Apache%202.0-blue)&nbsp;
  ![Target: .NET 11](https://img.shields.io/badge/.NET-11-512bd4)

  <h3>An unfiltered, deliberately verbose, <i>The Big Lebowski</i>-themed programming language.</h3>

</div>

***

<h6 align="center">

  [CHANGELOG](docs/CHANGELOG.md)&nbsp;&bull;&nbsp;[RELEASE NOTES](docs/rn/rn0.1.0.0.md)&nbsp;&bull;&nbsp;[ROADMAP](docs/ROADMAP.md)&nbsp;&bull;&nbsp;[KNOWN ISSUES](docs/KNOWN-ISSUES.md)

</h6>

***

| CONTENTS                                  |
|-------------------------------------------|
| [About Dudelang](#about-dudelang)         |
| [Project status](#project-status)         |
| [Build from source](#build-from-source)   |
| [Usage](#usage)                           |
| [Documentation](#documentation)           |
| [License](#license)                       |

***

## About Dudelang

Dudelang is an interpreted programming language written in C# on .NET. Its
keywords are multi-word phrases and its error messages are in character. The
goal of version 0.1 is a core library, a command-line runner, an interactive
REPL, sample `.dude` programs, an automated test suite, and a language
reference.

Dudelang uses only the .NET base class library. It has no external runtime
dependencies.

## Project status

Version 0.1 is built in steps, each reviewed before the next begins. The
approved plan is [Implementation-Plan-Updated.md](docs/dev/Implementation-Plan-Updated.md)
and the step-by-step guide is [Implementation-Steps.md](docs/dev/Implementation-Steps.md).

| Step | Scope | State |
|------|-------|-------|
| 1 | Solution scaffold and CI | Done |
| 2 | Diagnostics and runtime value model | Done, reviewed |
| 3 | Lexer and multi-word phrase table | Done |
| 4 | AST, printer, and parser | Done, reviewed |
| 5A | Interpreter: variables, expressions, and statements | Done, reviewed |
| 5B | Interpreter: functions, closures, and built-ins | Done, reviewed |
| 5C | Interpreter: error handling, limits, and runner | Done, reviewed |
| 6 | CLI runner and interactive REPL | Done, reviewed |
| 7 | Sample programs and end-to-end tests | Done, reviewed |
| 8 | Language reference, with every example tested | Done, reviewed |
| 9 | XML documentation comments and formatting | Done |
| 10A | Hardening: stress, randomized, and cross-platform tests | Done, reviewed |
| 10B | Full v0.1 review (including the Step 10A review) | Done |
| 11 | Changelog and release tag | Done |

What exists today:

* `Dudelang.Core`: source spans, themed diagnostics and exceptions, the message
  templates, evaluation limits, and the runtime value model (numbers, strings,
  Booleans, lists) with display, truthiness, and cycle-safe equality.
* A lexer that turns source text into tokens: case-insensitive multi-word
  phrases matched longest-first (with optional commas and curly apostrophes),
  both comment styles, strings with straight or curly quotes, numbers, symbols,
  and bracket tracking. Bad source never throws; every lexical error is
  collected with its exact location.
* A recursive-descent parser that turns tokens into an immutable syntax tree,
  following the grammar in the plan. It reports every bad statement at once and
  can tell unfinished input from invalid input. `AstPrinter` writes the tree in
  one canonical text format.
* An interpreter for variables, constants, expressions, lists, printing, input,
  conditions, loops, asserts, functions with closures, the built-ins, and
  `try`/`catch` and `throw`, with themed runtime errors.
* `DudeRunner`, which parses and runs source on a thread with a 64 MB stack, so
  deep recursion ends in a themed error instead of crashing the process. Each
  limit on its own needs at most about 1.4 MB of it (measured on macOS).
* A maximum string length of 1,000,000 characters, with a themed error that a
  program can catch, so a string that keeps doubling can't crash the process.
* `Dudelang.Cli`: the `dudelang` command. It runs a `.dude` file, dumps its
  tokens (`--tokens`) or syntax tree (`--ast`), or starts a REPL that keeps its
  variables between entries, waits for the rest of an unfinished block, and
  reports errors without ending the session.
* `examples/`: four runnable sample programs (`hello.dude`, `fizzbuzz.dude`, `bowling_score.dude`, and `nihilists_try_catch.dude`). Run one with `dotnet run --project src/Dudelang.Cli -- run examples/fizzbuzz.dude`.
* `docs/man/`: the language reference and a manual index. Every example in the reference is run by the test suite, which also checks that the reference mentions every error message, keyword, and operator the code has.
* `Dudelang.Tests`: xUnit v3 tests for the above, including end-to-end tests that check the exact output of every sample program and the plan's conformance samples, tests that run every example in the language reference, CLI and REPL tests driven through readers and writers, phrase-table self-checks, randomized lexer and parser fuzz tests, stress tests at and past every limit (with probes that run the real `dudelang` command in a child process), randomized rewrites of keyword spelling, spacing, and operators that must not change a program, and tests for LF, CRLF, and CR line endings and UTF-8 with and without a byte order mark.
* XML documentation comments on the public types and members of `Dudelang.Core` and `Dudelang.Cli`, and an `.editorconfig` with the formatting rules.
* CI on Linux, Windows, and macOS for every pull request, with a formatting check on Linux and a record of how much stack each limit needs on each platform.

## Build from source

### Requirements

| Requirement | Minimum version | Notes |
|-------------|-----------------|-------|
| .NET SDK    | 11.0.101        | Pinned in [global.json](global.json); newer 11.0 patches are accepted. |

The projects target `net11.0` with C# 15, nullable reference types enabled, and
warnings treated as errors.

### Build and test

From the repository root:

```sh
dotnet restore src/Dudelang.slnx
dotnet build src/Dudelang.slnx
dotnet test src/Dudelang.slnx
dotnet format src/Dudelang.slnx --verify-no-changes
```

## Usage

Run a program, dump its tokens or syntax tree, or start the REPL:

```sh
dotnet run --project src/Dudelang.Cli -- run program.dude
dotnet run --project src/Dudelang.Cli -- --tokens program.dude
dotnet run --project src/Dudelang.Cli -- --ast program.dude
dotnet run --project src/Dudelang.Cli
```

Errors are written to standard error as `file:line:column: message`. The exit
code is 0 on success, 1 for a syntax error or an uncaught runtime error, and 2
for bad arguments or an unreadable file. In the REPL, `.cancel` discards an
unfinished entry, and `.exit` or `WELP, THAT ABOUT DOES HER` ends the session.
On Windows, input and output are UTF-8 in files and pipes and Unicode in a
console window.

## Documentation

* [Manual](docs/man/README.md) and [language reference](docs/man/LANGUAGE-REFERENCE.md): how to write Dudelang programs, with a tested example for every construct and every error message, plus the command line, the REPL, and embedding in C#.
* [Implementation plan](docs/dev/Implementation-Plan-Updated.md): the language specification and architecture for v0.1.
* [Implementation steps](docs/dev/Implementation-Steps.md): the staged build and review workflow.
* [Changelog](docs/CHANGELOG.md) and [release notes](docs/rn/rn0.1.0.0.md).

## License

Copyright &copy; 2026 [A Pretty Cool Program](https://github.com/APrettyCoolProgram)  
Distributed under the [Apache 2.0 License](LICENSE)
