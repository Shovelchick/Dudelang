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

### Changed

- Toolchain moved to .NET 11 and C# 15, with the SDK pinned in `global.json`.

### Fixed

- Displaying a list with heavily shared sub-lists no longer takes exponential time; display stops after 10,000 elements and ends with `...`.
- Comparing lists that reach a shared sub-list past the nesting-depth limit now raises the depth guard regardless of which occurrence is reached first.
- Comparing a cycle through exactly 128 lists now reports equal instead of raising the depth guard.

***

❰ [Back to repository main page](../README.md)
