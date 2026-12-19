❰ [Dudelang](../../README.md) ❬ [Release notes](./README.md) ❬ Release 0.1.0.0

<div align="center">

  <img src="../../.github/logo/RepositoryTemplate-336x220.png" alt="Dudelang">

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

Version 0.1.0.0 is the in-development foundation of Dudelang. It is not published,
and no `.dude` program can be run yet. It covers Step 1 (solution scaffold and
CI) and Step 2 (diagnostics and runtime value model, with its review) of the
[implementation plan](../dev/Implementation-Plan-Updated.md).

## Source code

### Added

* Solution `src/Dudelang.slnx` with `Dudelang.Core`, `Dudelang.Cli`, and `Dudelang.Tests`.
* Themed diagnostics in `Dudelang.Core`: `SourceSpan`, `DudeError`, `DudeException` (with syntax and runtime variants), and `Messages`, which holds every message template from the plan.
* `DudeLimits`, the evaluation limits for nesting depth and display size.
* The `DudeValue` hierarchy (numbers, strings, Booleans, lists) with display, truthiness, and cycle-safe, depth-limited `ValueEquals`.
* Tests for diagnostics, messages, and values.

### Changed

* The toolchain is .NET 11 (`net11.0`) and C# 15, with the SDK pinned in `global.json`.
* Display rules decided during Step 2:
  * Numbers always display as plain digits, never with an exponent.
  * Curly double quotes inside strings shown within a list are escaped.
  * A list's display stops after 10,000 elements and ends with `...`.

### Fixed

* Displaying lists with heavily shared sub-lists no longer takes exponential time.
* A shared sub-list reached again past the nesting-depth limit now raises the depth guard whichever occurrence is compared first.
* A cycle through exactly 128 lists now compares as equal instead of raising the depth guard, matching how it displays.

### Removed

None.

## Known issues

None recorded. The lexer, parser, interpreter, CLI, and REPL are not built yet.

## Repository

* Added the approved implementation plan and step-by-step guide in `docs/dev/`, plus a second-opinion review.
* Added CI (`.github/workflows/ci.yml`) that restores, builds, and tests on Linux, Windows, and macOS for every pull request and for pushes to `development` and `main`.
* Replaced the README template with the Dudelang README.

## Miscellaneous

None.

<br/>

***

❰ [Dudelang](../../README.md) ❬ [Release notes](./README.md) ❬ Release 0.1.0.0
