❰ [Back to repository main page](../../README.md)

<div align="center">

  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../../.github/logo/DudelangLogo-Minimalist.png">
    <img src="../../.github/logo/DudelangLogo-Minimalist-Light.png" alt="Dudelang logo" width="336">
  </picture>

  <h1>Manual</h1>

</div>

This folder holds the user documentation for Dudelang, an interpreted, *The Big Lebowski*-themed programming language written in C# on .NET 11. Dudelang is early, alpha-stage software (release 0.1.0.0).

| CONTENTS                                  |
|:------------------------------------------|
| [Pages](#pages)                           |
| [Where to start](#where-to-start)         |
| [How the manual stays accurate](#how-the-manual-stays-accurate) |
| [Other documentation](#other-documentation) |

## Pages

| Page | What it covers | Who it is for |
|:-----|:---------------|:--------------|
| [Language reference](LANGUAGE-REFERENCE.md) | The whole language: syntax, values, operators, control flow, functions, the five built-ins, every error message, the command line and REPL, embedding in C#, limits, and the grammar | First-time programmers, experienced developers, and applications that embed Dudelang |

The language reference is one book in one file. It opens with a preface, runs through twenty-one chapters, closes with two appendices, and uses five figures from the [images](images) folder. A contents list at the top links to every part. These are the sections you are most likely to want:

| If you want to | Read |
|:---------------|:-----|
| Run your first program | [2. Getting started](LANGUAGE-REFERENCE.md#2-getting-started) |
| Learn the syntax | [3. Source files and syntax](LANGUAGE-REFERENCE.md#3-source-files-and-syntax) and [5. Variables, constants, and scope](LANGUAGE-REFERENCE.md#5-variables-constants-and-scope) |
| See every operator and its precedence | [6. Expressions and operators](LANGUAGE-REFERENCE.md#6-expressions-and-operators) |
| Look up a keyword you cannot use as a name | [3.5 Reserved words](LANGUAGE-REFERENCE.md#35-reserved-words) |
| Handle errors in a program | [13.6 Try, catch, and throw](LANGUAGE-REFERENCE.md#136-try-catch-and-throw) |
| Understand an error message | [13. Diagnostics and error handling](LANGUAGE-REFERENCE.md#13-diagnostics-and-error-handling) |
| Use the command line or the REPL | [17. Command line and REPL](LANGUAGE-REFERENCE.md#17-command-line-and-repl) |
| Run Dudelang from C# | [15. Embedding and debugging Dudelang](LANGUAGE-REFERENCE.md#15-embedding-and-debugging-dudelang) |
| Find a keyword's exact spelling | [18. Language quick reference](LANGUAGE-REFERENCE.md#18-language-quick-reference) |
| Learn the conventions and what the callouts mean | [Preface](LANGUAGE-REFERENCE.md#preface) |
| Look up a term | [Appendix A. Glossary](LANGUAGE-REFERENCE.md#appendix-a-glossary) |
| Write clearer programs | [Appendix B. Idioms and style](LANGUAGE-REFERENCE.md#appendix-b-idioms-and-style) |

## Where to start

You need the .NET SDK version pinned in [global.json](../../global.json) (11.0.101 or a newer 11.0 patch). From the repository root:

```sh
dotnet build src/Dudelang.slnx
dotnet run --project src/Dudelang.Cli -- run examples/hello.dude
```

The second command prints a greeting and a little arithmetic, and ends with exit code 0. Then read the [language reference](LANGUAGE-REFERENCE.md) from section 1. The programs in [examples/](../../examples) are larger worked examples.

Dudelang uses strong language in its keywords and error messages, on purpose.

## How the manual stays accurate

Every code block marked `dudelang` in the language reference is a complete program, and the test suite runs it. The test compares what it prints, and the errors it ends with, against the blocks written under it. The test also checks that the manual mentions every message template, keyword, operator, and limit that the code has. If the language changes and the manual does not, `dotnet test src/Dudelang.slnx` fails. See [Sources and maintenance](LANGUAGE-REFERENCE.md#21-sources-and-maintenance) for how to add or change an example.

## Other documentation

* [Repository README](../../README.md): project status and how to build.
* [Changelog](../CHANGELOG.md) and [release notes](../rn/rn0.1.0.0.md): what changed in each step.
* [Implementation plan](../dev/Implementation-Plan-Updated.md): the specification the language is built to, including the reasons behind each decision.
* [Known issues](../KNOWN-ISSUES.md) and [troubleshooting](../TROUBLESHOOTING.md).

<br/>

***

❰ [Back to repository main page](../../README.md)
