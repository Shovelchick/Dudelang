<!--
  README.md for the Dudelang repository.
-->

> [!WARNING]
> Dudelang is in early development. The repository currently contains the
> solution scaffold, diagnostics, runtime value model, lexer, parser, and
> interpreter. There is no command-line runner yet, so `.dude` files cannot be
> run from the command line.

***

<div align="center">

  <img src=".github/logo/original/DudelangLogo-Minimalist.jpeg" alt="Dudelang logo" width="672">

  <h1>Dudelang</h1>

  ![STAGE](https://img.shields.io/badge/Stage-Alpha-red)&nbsp;
  ![LICENSE](https://img.shields.io/badge/License-Apache%202.0-blue)&nbsp;
  ![.NET](https://img.shields.io/badge/.NET-11-512bd4)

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
| 6 onward | CLI, REPL, examples, language reference, hardening | Not started |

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
  deep recursion ends in a themed error instead of crashing the process.
* `Dudelang.Cli`: an empty entry point.
* `Dudelang.Tests`: xUnit v3 tests for the above, including phrase-table self-checks and randomized lexer and parser fuzz tests.
* CI on Linux, Windows, and macOS for every pull request.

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
```

## Documentation

* [Language reference](docs/man/LANGUAGE-REFERENCE.md): a user manual for writing Dudelang programs. It was written before Step 5C, so it still says `try`/`catch` and `throw` do not run.
* [Implementation plan](docs/dev/Implementation-Plan-Updated.md): the language specification and architecture for v0.1.
* [Implementation steps](docs/dev/Implementation-Steps.md): the staged build and review workflow.
* [Changelog](docs/CHANGELOG.md) and [release notes](docs/rn/rn0.1.0.0.md).

## License

Copyright &copy; 2026 [A Pretty Cool Program](https://github.com/APrettyCoolProgram)  
Distributed under the [Apache 2.0 License](LICENSE)
