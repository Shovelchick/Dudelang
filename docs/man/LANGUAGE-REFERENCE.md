<div align="center">

  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../../.github/logo/DudelangLogo-Minimalist.png">
    <img src="../../.github/logo/DudelangLogo-Minimalist-Light.png" alt="Dudelang logo" width="336">
  </picture>

  <h1>Dudelang Language Reference and User Manual</h1>

</div>

---

> **Language version:** 0.1 (release 0.1.0.0)  
> **Implementation baseline:** Steps 1 to 10B of the [implementation plan](../dev/Implementation-Plan-Updated.md), December 21, 2026  
> **Audience:** First-time programmers, experienced developers, and applications embedding Dudelang  
> **Edition:** First edition, for release 0.1.0.0 (December 21, 2026)  
> **Status:** Alpha. Read the [Preface](#preface) first if this is your first visit.

---

> [!WARNING]
> Dudelang is early, alpha-stage software. Everything the v0.1 plan promises for the language is implemented, including `try`/`catch`, the command-line runner, the interactive console, and a maximum string length ([section 16](#16-limits-and-responsible-execution)). This manual describes release 0.1.0.0.
>
> Dudelang intentionally uses strong language in its keywords and diagnostic messages.

---

## Contents

- [Preface](#preface)
  - [About this book](#about-this-book)
  - [Who should read it](#who-should-read-it)
  - [How the book is organized](#how-the-book-is-organized)
  - [Conventions used in this book](#conventions-used-in-this-book)
  - [Getting help](#getting-help)
- [1. Welcome to Dudelang](#1-welcome-to-dudelang)
- [2. Getting started](#2-getting-started)
- [3. Source files and syntax](#3-source-files-and-syntax)
- [4. Values and data types](#4-values-and-data-types)
- [5. Variables, constants, and scope](#5-variables-constants-and-scope)
- [6. Expressions and operators](#6-expressions-and-operators)
- [7. Input and output](#7-input-and-output)
- [8. Lists and strings](#8-lists-and-strings)
- [9. Decisions and conditions](#9-decisions-and-conditions)
- [10. Loops and iteration](#10-loops-and-iteration)
- [11. Functions and closures](#11-functions-and-closures)
- [12. Built-in standard library](#12-built-in-standard-library)
- [13. Diagnostics and error handling](#13-diagnostics-and-error-handling)
- [14. Complete example programs](#14-complete-example-programs)
- [15. Embedding and debugging Dudelang](#15-embedding-and-debugging-dudelang)
- [16. Limits and responsible execution](#16-limits-and-responsible-execution)
- [17. Command line and REPL](#17-command-line-and-repl)
- [18. Language quick reference](#18-language-quick-reference)
- [19. Syntax grammar](#19-syntax-grammar)
- [20. Troubleshooting and FAQ](#20-troubleshooting-and-faq)
- [21. Sources and maintenance](#21-sources-and-maintenance)
- [Appendix A. Glossary](#appendix-a-glossary)
- [Appendix B. Idioms and style](#appendix-b-idioms-and-style)

**Figures**

1. How a Dudelang program runs ([section 2](#how-programs-execute))
2. Nested scopes and name lookup ([section 5.3](#53-lexical-scope-and-shadowing))
3. Operator precedence, highest to lowest ([section 6.4](#64-operator-precedence))
4. How `try` and `catch` run ([section 13.6](#136-try-catch-and-throw))
5. How the REPL handles each line ([section 17.5](#175-the-repl))

---

## Preface

### About this book

Dudelang is an interpreted programming language. Its keywords are deliberately conversational and themed on *The Big Lebowski*, so a program reads more like a line of dialogue than a list of commands. This book is the complete reference for release 0.1.0.0. It covers the language itself, the values it works with, the built-in standard library, error handling, the command-line runner and the interactive console, embedding the interpreter in C#, the execution limits, and the formal grammar.

The book is meant to be read in order by someone who has never programmed, and to be used as a lookup by everyone else. Each chapter stands on what came before it, but the tables, the error catalogue in [section 13](#13-diagnostics-and-error-handling), and the quick reference in [section 18](#18-language-quick-reference) can each be read alone.

> [!IMPORTANT]
> Dudelang is early, alpha-stage software. This book describes what the release does today. Where a feature is not implemented, the book says so. It does not describe planned features as if they existed.

### Who should read it

- **First-time programmers** should start with [section 1](#1-welcome-to-dudelang), then work through [sections 2 to 11](#2-getting-started) in order. Each example is a complete program with its expected output.
- **Experienced developers** can go straight to [section 3](#3-source-files-and-syntax), [section 6](#6-expressions-and-operators), [section 13](#13-diagnostics-and-error-handling), and the [grammar in section 19](#19-syntax-grammar).
- **Developers embedding Dudelang in C#** should read [section 15](#15-embedding-and-debugging-dudelang) and [section 16](#16-limits-and-responsible-execution) before running untrusted code.

### How the book is organized

| Part | Chapters | What it covers |
|:-----|:---------|:---------------|
| Learning the language | [1 to 5](#1-welcome-to-dudelang) | What Dudelang is, how to run a first program, syntax, values, and variables |
| Writing programs | [6 to 11](#6-expressions-and-operators) | Operators, input and output, lists and strings, decisions, loops, and functions |
| Standard library and errors | [12 to 14](#12-built-in-standard-library) | The five built-in functions, every error class and message, and complete example programs |
| Running Dudelang | [15 to 17](#15-embedding-and-debugging-dudelang) | Embedding, limits, the command line, and the REPL |
| Reference | [18 to 21](#18-language-quick-reference) | Quick reference, grammar, troubleshooting, and how this book is kept accurate |
| Appendices | [A and B](#appendix-a-glossary) | Glossary, and idioms and style |

### Conventions used in this book

- `Monospace` marks code, keywords, file names, and commands.
- Keyword phrases appear in uppercase, as in `THIS WAS A VALUED`. The language accepts any letter case, and [section 3.2](#32-case-identifiers-and-phrases) explains the rules.
- A block tagged `dudelang` is a complete program. The blocks that follow it, tagged `input`, `output`, and `error`, show what the program reads, prints, and reports. The test suite runs every one of these programs ([section 21](#21-sources-and-maintenance)).
- A block tagged `text` shows a template or a terminal session. It is not run.
- A block tagged `csharp` shows host code. It is not run by the test suite, but it uses the API exactly as [section 15](#15-embedding-and-debugging-dudelang) describes it.
- Angle brackets, as in `<value>`, mark a placeholder. Replace the whole thing, brackets included.
- Figures are numbered and captioned. Each one is drawn from the behavior the implementation has, and is cross-checked against the text beside it.

The book uses five kinds of callout:

> [!NOTE]
> A note adds context that a careful reader will want, but that you can skip on a first reading.

> [!TIP]
> A tip is a shortcut or a habit that avoids a common mistake.

> [!IMPORTANT]
> An important callout states a rule that the rest of the section depends on.

> [!WARNING]
> A warning describes a trap that produces an error, or a result that is surprising but correct.

> [!CAUTION]
> A caution describes a risk to data, to your machine, or to a program that runs untrusted code.

### Getting help

- Start with [section 20](#20-troubleshooting-and-faq), which lists the most common symptoms and their causes.
- For the diagnostic a program prints, find its message in [section 13](#13-diagnostics-and-error-handling). Every message template is listed there, word for word.
- The [repository README](../../README.md) explains how to build the project, and [the release notes](../rn/rn0.1.0.0.md) say what changed in this release.
- The [known issues](../KNOWN-ISSUES.md) page and the [changelog](../CHANGELOG.md) list what is missing or changed.

## 1. Welcome to Dudelang

Dudelang is a dynamically typed, interpreted programming language with deliberately verbose, conversational keywords inspired by *The Big Lebowski*. Rather than writing conventional statements such as `print`, `if`, and `return`, programmers use phrases that the lexer recognizes as individual keywords.

For example, a Dudelang program that displays a message uses:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Hello, Dude!"
```

Expected output:

```output
Hello, Dude!
```

The language has familiar programming fundamentals: variables, arithmetic, decisions, repetition, lists, functions, lexical scopes, and a small standard library. There are no type annotations or explicit memory management. The interpreter executes the abstract syntax tree (AST) directly.

### What works today?

| Capability | Status |
| --- | --- |
| Lexing, parsing, syntax diagnostics, AST display | Implemented |
| Variables, constants, arithmetic, comparison, logical operators | Implemented |
| Strings, lists, indexing, mutation, input and output | Implemented |
| Conditions, while loops, for-each, break, continue, assert | Implemented |
| Functions, recursion, closures, five built-in functions | Implemented |
| Try/catch, throw | Implemented |
| Standalone `.dude` file execution, `--tokens`, `--ast`, and an interactive REPL | Implemented ([section 17](#17-command-line-and-repl)) |
| Sample programs | Four, in `examples/` ([section 14.6](#146-the-sample-programs)) |
| Imports, classes, static type checking, concurrency, bytecode VM | Outside the v0.1 scope |

> [!NOTE]
> Every example marked as Dudelang code is a complete program, and the test suite runs it (`LanguageReferenceTests`). The block after it shows exactly what it prints; an `input` block shows the lines it reads, and an `error` block shows the diagnostics it ends with, one `line:column: message` per line. Syntax templates use plain-text fences. If this manual and the language ever disagree, the test fails.

## 2. Getting started

### Prerequisites

Dudelang is written in C# 15 on .NET 11. The repository pins SDK **11.0.101** with latest-patch roll-forward. Its core and CLI use only the .NET base class library; the test project has additional test dependencies. CI targets macOS, Linux, and Windows.

From a terminal at the root of the Dudelang repository:

```sh
dotnet --version
dotnet restore src/Dudelang.slnx
dotnet build src/Dudelang.slnx
dotnet test src/Dudelang.slnx
```

A successful build creates the three projects' outputs under their respective `bin` directories. The tests check language behavior. Restoring test packages may require internet access or a populated local NuGet cache.

| Project | Purpose |
| --- | --- |
| `src/Dudelang.Core` | Lexer, parser, diagnostics, runtime values, interpreter, built-ins |
| `src/Dudelang.Cli` | The command-line runner and the interactive REPL |
| `src/Dudelang.Tests` | xUnit v3 tests, including lexer, parser, value and interpreter tests |

To run a program from the repository root:

```sh
dotnet run --project src/Dudelang.Cli -- run examples/hello.dude
```

The rest of this manual writes that command as `dudelang`. [Section 17](#17-command-line-and-repl) lists every command.

### Your first program

Create a UTF-8 text file called `hello.dude` and enter:

```dudelang
THIS STORY I'M ABOUT TO UNFOLD

DONNY: This is my first Dudelang program.
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Hello, world!"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 PLUS 3

WELP, THAT ABOUT DOES HER
```

Expected output:

```output
Hello, world!
5
```

The first and last phrases are optional program bookends; the comment is ignored. Each print evaluates its expression and writes one line. The runner reads the text file and passes its contents to the parser, which validates the entire program before execution begins. Run it with `dudelang run hello.dude`.

### How programs execute

```text
.dude source text
       |
       v
Lexer: matches phrases and symbols, produces tokens
       |
       v
Parser: validates syntax, produces an abstract syntax tree
       |
       v
Interpreter: evaluates expressions and executes statements
       |
       v
Host-provided output, input, random generator and sleep
```

![Diagram: .dude source flows to the lexer, then the parser, then the interpreter, which uses the host. Lexer and parser errors go to a diagnostics box instead.](images/fig-1-how-a-program-runs.svg)

*Figure 1. How a Dudelang program runs. Diagnostics from the lexer or the parser go to standard error, and nothing runs.*

If lexing or parsing fails, the interpreter is not called. If a runtime error occurs, execution stops at that point unless a `try`/`catch` in the program catches it. Completed side effects remain.

## 3. Source files and syntax

### 3.1 Files and statements

The file extension is `.dude`, encoded as UTF-8. A leading Unicode byte-order mark is ignored by the lexer. The core receives a .NET string; the command-line runner decodes the file, and an embedding host does it for itself.

- A newline normally ends a statement. LF, CRLF, and lone CR are recognized.
- Blank lines and indentation do not affect meaning.
- Only ASCII spaces and tabs are horizontal whitespace outside literals and comments.
- Newlines inside parentheses or square brackets are treated as whitespace.
- Every control-flow or function block has an explicit terminator: `SHUT THE FUCK UP DONNY`.
- Semicolons, braces, ordinary `=` assignment, and backslash line continuation are not language syntax.
- A function call is the only kind of expression allowed to stand on its own as a statement.

Optional bookends can appear independently. A start bookend must be first; an end bookend must be last. Comments and blank lines can surround them.

### 3.2 Case, identifiers, and phrases

Keywords are case-insensitive; identifiers are case-sensitive. An identifier begins with an ASCII letter or underscore, followed by ASCII letters, digits or underscores: `[A-Za-z_][A-Za-z0-9_]*`.

Examples of valid names: `score`, `Score`, `player_2`, `_total`, `true`. The last is a name, not a Boolean literal.

Examples of invalid names: `2player`, `player-score`, `café`, and a reserved single-word keyword such as `PLUS` ([section 3.5](#35-reserved-words)).

```dudelang
this was a valued score it really tied the room together as 10
THIS WAS A VALUED Score IT REALLY TIED THE ROOM TOGETHER AS 20
i'll tell you what i'm blathering about [score, Score]
```

Expected output:

```output
[10, 20]
```

Keyword matching uses the longest phrase first, so `IS NOT` is a comparison token rather than an `IS` token followed by `NOT`. Words in a phrase can be separated by runs of spaces or tabs, but not by a newline or comment. Curly apostrophes inside keyword phrases match straight apostrophes. The canonical style used throughout this manual is uppercase phrases with straight punctuation.

Commas shown inside keyword phrases are optional. For instance, `ALL RIGHT, PLAN B`, `ALL RIGHT PLAN B`, `ALL RIGHT , PLAN B` and `ALL RIGHT,PLAN B` all match. At most one comma may appear at that position: `ALL RIGHT,, PLAN B` is a syntax error ([section 13.3](#133-syntax-errors)). Commas separating arguments or list elements are **not** optional.

The same phrase can be written in any letter case, with any run of spaces or tabs between its words, and with straight (`'`) or curly (`’`) apostrophes:

```dudelang
i’ll tell you what i’m blathering about "curly apostrophes"
AM I WRONG THAT   BUMMER
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "never"
ALL RIGHT ,  PLAN B
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "extra spaces and a comma"
SHUT THE FUCK UP DONNY
```

Output:

```output
curly apostrophes
extra spaces and a comma
```

The optional comma also covers the other phrases that contain one: `WELP, THAT ABOUT DOES HER`, `FUCK IT, LET'S GO BOWLING`, and `THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES`.

### 3.3 Comments

```dudelang
DONNY: A comment occupying an entire line.
I AM THE WALRUS
This text is ignored.
So is this line.
V.I. LENIN
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Still here" DONNY: Inline comment.
```

Expected output:

```output
Still here
```

| Syntax | Meaning |
| --- | --- |
| `DONNY:` | Ignore the remainder of the current line |
| `I AM THE WALRUS` … `V.I. LENIN` | Ignore text until the closing phrase |

Block comments do not nest. They also consume their internal line breaks, so use a newline outside the comment when you intend to separate statements. A missing closing comment marker is a syntax error. Neither comment form is recognized inside quoted strings.

> [!WARNING]
> The block terminator `SHUT THE FUCK UP DONNY` already ends in `DONNY`, so `SHUT THE FUCK UP DONNY: end of loop` does not start a comment. The phrase takes the word, and the colon left over is a syntax error. Write `DONNY:` again after a space.

```dudelang
AM I WRONG THAT FAR OUT
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Inside"
SHUT THE FUCK UP DONNY: end of the if
```

Error:

```error
3:23: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Unexpected character ':')
```

With the comment written after the terminator, the block closes as intended:

```dudelang
AM I WRONG THAT FAR OUT
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Inside"
SHUT THE FUCK UP DONNY DONNY: end of the if
```

Output:

```output
Inside
```

### 3.4 Multiline formatting

```dudelang
THIS WAS A VALUED scores IT REALLY TIED THE ROOM TOGETHER AS [
    10,
    20,
    30,
]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT (
    scores[0] PLUS
    scores[2]
)
```

Expected output:

```output
40
```

Trailing commas are allowed in lists, argument lists, and parameter lists. An expression cannot simply continue onto a new line after an operator outside brackets. Even inside brackets, a multi-word keyword itself must stay on one line.

### 3.5 Reserved words

These single words are keywords in every letter case, so none of them can be a name. Multi-word phrases are recognized as units, and the individual words inside them are **not** reserved: `far`, `out`, and `DUDE` are fine names. `IT'S` cannot be a name either, because of its apostrophe.

| Word | Used for |
| --- | --- |
| `AS` | Constant declarations: `DRAWING A LINE IN THE SAND FOR <name> AS <value>` |
| `BUMMER` | The Boolean false |
| `IN` | `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER <name> IN <collection>` |
| `IS` | Equality |
| `MINUS` | Subtraction and negation |
| `MODULO` | Remainder |
| `NOSSING` | Null |
| `NOT` | Logical NOT |
| `PLUS` | Addition and concatenation |
| `SLIP` | Appending to a list |
| `TIMES` | Multiplication |

```dudelang
THIS WAS A VALUED far IT REALLY TIED THE ROOM TOGETHER AS 1
THIS WAS A VALUED DUDE IT REALLY TIED THE ROOM TOGETHER AS 2
THIS WAS A VALUED out IT REALLY TIED THE ROOM TOGETHER AS 3
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [far, DUDE, out]
```

Output:

```output
[1, 2, 3]
```

A reserved word is rejected where a name is expected, in any letter case:

```dudelang
THIS WAS A VALUED plus IT REALLY TIED THE ROOM TOGETHER AS 1
```

Error:

```error
1:19: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a name, but found 'PLUS')
```

Built-in function names such as `STRANDS` are ordinary names, not reserved words ([section 12](#12-built-in-standard-library)).

## 4. Values and data types

A value has a type at runtime. A variable can be reassigned to a value of another type.

| Type | Example | Display |
| --- | --- | --- |
| Number | `42`, `3.14`, `-8` | `42`, `3.14`, `-8` |
| String | `"Dude"` | `Dude` |
| Boolean | `FAR OUT`, `BUMMER` | `FAR OUT`, `BUMMER` |
| Null | `NOSSING` | `NOSSING` |
| List | `[1, "two", FAR OUT]` | `[1, "two", FAR OUT]` |
| Function | Name of a declared user function | `<function name>` |
| Built-in | `STRANDS` | `<built-in STRANDS>` |

Printing a function or a built-in shows its kind and name. A function body may be empty:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU nothingMuch()
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT nothingMuch
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS
I'LL TELL YOU WHAT I'M BLATHERING ABOUT nothingMuch()
```

Output:

```output
<function nothingMuch>
<built-in STRANDS>
NOSSING
```

### 4.1 Numbers

All numbers are 64-bit IEEE 754 floating-point values (.NET `double`). There are no separate integer and decimal types.

- Use digits and an optional decimal point with digits on both sides: `0`, `42`, `0.5`, `12.75`.
- Negative numbers use the unary minus operator, `MINUS` or `-`.
- Exponents, digit separators, hexadecimal literals, and a leading unary plus are not supported in source.
- `.5`, `5.`, `1e3`, `1_000`, and a literal too large to be finite are syntax errors.
- Arithmetic may produce infinity or NaN even though these are not numeric literal spellings.
- Whole numbers through ±9,007,199,254,740,992 (2^53) are exactly representable; beyond this, not every consecutive integer is representable.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 7 DIVIDED BY 2
I'LL TELL YOU WHAT I'M BLATHERING ABOUT -7 MODULO 3
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 0.1 PLUS 0.2
I'LL TELL YOU WHAT I'M BLATHERING ABOUT -0.0
```

Expected output:

```output
3.5
-1
0.30000000000000004
0
```

> [!CAUTION]
> Binary floating-point arithmetic may round decimal fractions. Do not rely on exact equality for arbitrary calculated decimals or use Dudelang as an exact financial arithmetic system.

Arithmetic that overflows gives infinity, and infinity minus infinity gives NaN. They display as `Infinity`, `-Infinity`, and `NaN`. Infinity equals itself; NaN never equals anything, not even itself:

```dudelang
THIS WAS A VALUED big IT REALLY TIED THE ROOM TOGETHER AS 1
THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 0
KEEP ROLLING WHILE n DRAWS LESS WATER THAN 400
    NEW SHIT HAS COME TO LIGHT FOR big IT'S big TIMES 10
    NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
SHUT THE FUCK UP DONNY
THIS WAS A VALUED nan IT REALLY TIED THE ROOM TOGETHER AS big MINUS big
I'LL TELL YOU WHAT I'M BLATHERING ABOUT big
I'LL TELL YOU WHAT I'M BLATHERING ABOUT -big
I'LL TELL YOU WHAT I'M BLATHERING ABOUT nan
I'LL TELL YOU WHAT I'M BLATHERING ABOUT big IS big
I'LL TELL YOU WHAT I'M BLATHERING ABOUT nan IS nan
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [nan] IS [nan]
```

Output:

```output
Infinity
-Infinity
NaN
FAR OUT
BUMMER
BUMMER
```


### 4.2 Strings

Strings are immutable sequences of UTF-16 code units. Use double quotes, including straight or curly double quotes. The first unescaped double quote of any accepted kind closes the string. A string cannot contain an actual source newline.

| Escape | Meaning |
| --- | --- |
| `\n` | Line feed |
| `\r` | Carriage return |
| `\t` | Tab |
| `\"` | Straight double quote |
| `\“` | Left curly double quote |
| `\”` | Right curly double quote |
| `\\` | Backslash |

Unknown escapes such as `\q` and `\u0041` are invalid.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT “Hello, Dude”
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "He said \"Far out!\""
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "First\nSecond"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "C:\\Games"
```

Expected output:

```output
Hello, Dude
He said "Far out!"
First
Second
C:\Games
```

A string may open with any of the three double-quote characters and close with any of them, so mixed pairs work. Escape a quote of any kind to put it inside the string:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Hello World”
I'LL TELL YOU WHAT I'M BLATHERING ABOUT “Say \“cheese\””
```

Output:

```output
Hello World
Say “cheese”
```

A string cannot contain an actual source newline; the missing closing quote is reported ([section 13.3](#133-syntax-errors)).

Single quotes do not delimit strings. The apostrophes found in themed keywords are part of those keywords.

### 4.3 Booleans, null and truthiness

`FAR OUT` is true, `BUMMER` is false, and `NOSSING` represents the absence of a value.

Conditions and logical operators also accept non-Boolean values by applying truthiness:

| Falsy | Truthy examples |
| --- | --- |
| `BUMMER`, `NOSSING` | `FAR OUT` |
| `0`, `-0.0`, NaN | `42`, `-1`, positive or negative infinity |
| `""` | `"0"`, `" "`, `"BUMMER"` |
| `[]` | `[NOSSING]`, `[0]` |
| — | Functions and built-ins |

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT NOT ""
I'LL TELL YOU WHAT I'M BLATHERING ABOUT NOT [0]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT NOT NOSSING
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 42 AND ALSO DUDE "Hello"
```

Expected output:

```output
FAR OUT
BUMMER
FAR OUT
FAR OUT
```

Every row of the table, checked with a double `NOT` (infinity and NaN come from the previous section):

```dudelang
THIS WAS A VALUED big IT REALLY TIED THE ROOM TOGETHER AS 1
THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 0
KEEP ROLLING WHILE n DRAWS LESS WATER THAN 400
    NEW SHIT HAS COME TO LIGHT FOR big IT'S big TIMES 10
    NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
SHUT THE FUCK UP DONNY
THIS WAS A VALUED values IT REALLY TIED THE ROOM TOGETHER AS [BUMMER, NOSSING, 0, -0.0, big MINUS big, "", [], FAR OUT, 42, -1, big, -big, "0", " ", "BUMMER", [NOSSING], [0], STRANDS]
FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER v IN values
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT NOT NOT v
SHUT THE FUCK UP DONNY
```

Output:

```output
BUMMER
BUMMER
BUMMER
BUMMER
BUMMER
BUMMER
BUMMER
FAR OUT
FAR OUT
FAR OUT
FAR OUT
FAR OUT
FAR OUT
FAR OUT
FAR OUT
FAR OUT
FAR OUT
FAR OUT
```

The first seven values (`BUMMER` to `[]`) are falsy, and everything after them is truthy.

## 5. Variables, constants, and scope

### 5.1 Declare and update a variable

Syntax:

```text
THIS WAS A VALUED <name> IT REALLY TIED THE ROOM TOGETHER AS <expression>
NEW SHIT HAS COME TO LIGHT FOR <name> IT'S <expression>
```

Every variable declaration includes an initializer. Reassignment changes an existing mutable binding; it does not declare a new name.

```dudelang
THIS WAS A VALUED score IT REALLY TIED THE ROOM TOGETHER AS 10
NEW SHIT HAS COME TO LIGHT FOR score IT'S score PLUS 5
I'LL TELL YOU WHAT I'M BLATHERING ABOUT score
NEW SHIT HAS COME TO LIGHT FOR score IT'S "Game over"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT score
```

Expected output:

```output
15
Game over
```

### 5.2 Constants

```dudelang
DRAWING A LINE IN THE SAND FOR maxFrames AS 10
DRAWING A LINE IN THE SAND FOR roster AS ["Dude"]
SLIP "Walter" UNDER MY DOOR roster
NEW SHIT HAS COME TO LIGHT FOR roster[0] IT'S "Maude"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT maxFrames
I'LL TELL YOU WHAT I'M BLATHERING ABOUT roster
```

Expected output:

```output
10
["Maude", "Walter"]
```

> [!IMPORTANT]
> A constant protects its **binding**, not the contents of a list it refers to. You may mutate or append to a constant list, but cannot replace the list with another value. Function declarations and the original built-in bindings are constants too.

### 5.3 Lexical scope and shadowing

Scopes determine which names are visible. The global scope is the parent of top-level blocks; built-ins live in a root scope outside globals. Each condition branch and loop iteration creates a scope. A function call creates a scope linked to the function's defining scope, not the caller's scope.

![Diagram: three nested boxes. The root scope holds the built-ins, the global scope holds top-level declarations, and a block scope holds names for one branch, iteration, or call.](images/fig-2-scopes.svg)

*Figure 2. Nested scopes. Name lookup starts in the innermost scope and moves outward.*

```dudelang
THIS WAS A VALUED label IT REALLY TIED THE ROOM TOGETHER AS "outer"
AM I WRONG THAT FAR OUT
    THIS WAS A VALUED label IT REALLY TIED THE ROOM TOGETHER AS "inner"
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT label
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT label
AM I WRONG THAT FAR OUT
    NEW SHIT HAS COME TO LIGHT FOR label IT'S "updated"
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT label
```

Expected output:

```output
inner
outer
updated
```

A declaration may shadow an outer name, including a built-in. It must not redeclare a name in the same scope. An assignment searches outwards for the nearest existing binding. After a block ends, its local names no longer resolve from the outside; a closure may retain them.

> [!NOTE]
> Undefined names and same-scope redeclarations are runtime errors, not static checks. A declaration in a branch that never executes cannot cause a redeclaration error. Initializer and assignment expressions are evaluated before checking the destination name.

## 6. Expressions and operators

An expression produces a value. It can consist of a literal, variable name, call, index, or combination of operators and subexpressions. Assignments, print, and block constructs are statements, not expressions.

### 6.1 Arithmetic

| Phrase | Symbol | Meaning |
| --- | --- | --- |
| `PLUS` | `+` | Add two numbers or concatenate when either operand is a string |
| `MINUS` | `-` | Subtract, or negate one number |
| `TIMES` | `*` | Multiply |
| `DIVIDED BY` | `/` | Divide |
| `MODULO` | `%` | Remainder (sign follows the dividend) |

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 PLUS 3 TIMES 4
I'LL TELL YOU WHAT I'M BLATHERING ABOUT (2 PLUS 3) TIMES 4
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 20 - 5 - 2
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Frames: " PLUS 10
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "List: " PLUS [1, 2]
```

Expected output:

```output
14
20
13
Frames: 10
List: [1, 2]
```

Every operator has a symbol that does the same thing:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 + 3 * 4
I'LL TELL YOU WHAT I'M BLATHERING ABOUT (10 - 4) / 4
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 10 % 4
I'LL TELL YOU WHAT I'M BLATHERING ABOUT -(2 + 1)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT - 5 MINUS - 5
```

Output:

```output
14
1.5
2
-3
0
```

Apart from string concatenation with `PLUS`, arithmetic requires numbers; there is no implicit conversion from a Boolean or numeric string. Dividing or taking a remainder by zero, including negative zero, raises a runtime error. List addition is not list concatenation.

### 6.2 Equality and ordering

| Phrase | Symbol | Meaning |
| --- | --- | --- |
| `IS` | `==` | Equal |
| `IS NOT` | `!=` | Not equal |
| `DRAWS MORE WATER THAN` | `>` | Greater than |
| `DRAWS LESS WATER THAN` | `<` | Less than |
| `AT LEAST DRAWS AS MUCH WATER AS` | `>=` | Greater than or equal |
| `AT MOST DRAWS AS MUCH WATER AS` | `<=` | Less than or equal |

Equality works on any values without conversion. Different types are unequal; primitives compare by value, lists compare structurally (including nested contents), and functions/built-ins compare by reference. NaN is never equal, even to itself or within a list compared with itself. A list that contains itself is safe to compare: a pair of lists already being compared counts as equal. Comparing lists nested deeper than 128 levels raises the nesting-depth error ([section 16](#16-limits-and-responsible-execution)).

Ordering is defined only for two numbers or two strings. String comparison uses ordinal UTF-16 ordering, not dictionary order or the current locale. Ordering comparisons involving NaN are false.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 IS "1"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [1, [2]] IS [1, [2]]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Dude" IS "dude"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 10 AT LEAST DRAWS AS MUCH WATER AS 10
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "A" DRAWS LESS WATER THAN "a"
```

Expected output:

```output
BUMMER
FAR OUT
BUMMER
FAR OUT
FAR OUT
```

All four orderings, each as a phrase and as a symbol, and the symbol spellings of equality:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 DRAWS MORE WATER THAN 1
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 > 1
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 DRAWS LESS WATER THAN 1
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 < 1
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 AT LEAST DRAWS AS MUCH WATER AS 2
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 >= 3
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 AT MOST DRAWS AS MUCH WATER AS 2
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 <= 1
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 == 1
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 != 1
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 IS NOT 2
```

Output:

```output
FAR OUT
FAR OUT
BUMMER
BUMMER
FAR OUT
BUMMER
FAR OUT
BUMMER
FAR OUT
BUMMER
FAR OUT
```

Functions and built-ins compare by reference, and a function equals only itself:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU f()
SHUT THE FUCK UP DONNY
THIS IS WHAT HAPPENS WHEN YOU g()
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT f IS f
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [f] IS [f]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT f IS g
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS IS STRANDS
```

Output:

```output
FAR OUT
FAR OUT
BUMMER
FAR OUT
```


### 6.3 Logic and short-circuiting

| Phrase | Symbol | Behavior |
| --- | --- | --- |
| `NOT` | `!` | Inverts truthiness |
| `AND ALSO DUDE` | `&&` | True when both operands are truthy; skips right operand if left is falsy |
| `OR MAYBE` | `\|\|` | True when either operand is truthy; skips right operand if left is truthy |

Logical operators return a **Boolean**, not one of the original operand values.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT BUMMER AND ALSO DUDE (1 / 0)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT FAR OUT OR MAYBE missing
I'LL TELL YOU WHAT I'M BLATHERING ABOUT NOT 1 IS 0
```

Expected output:

```output
BUMMER
FAR OUT
FAR OUT
```

The deliberately unsafe right operands are never evaluated in these examples.

The symbols `!`, `&&`, and `||` do the same as `NOT`, `AND ALSO DUDE`, and `OR MAYBE`. `NOT` can repeat, and `NOT n IS 0` means `NOT (n IS 0)`:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT !FAR OUT
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 && 0
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 0 || "yes"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT NOT NOT 5
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 0 OR MAYBE ""
THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 3
I'LL TELL YOU WHAT I'M BLATHERING ABOUT NOT n IS 0
I'LL TELL YOU WHAT I'M BLATHERING ABOUT (NOT n) IS 0
```

Output:

```output
BUMMER
BUMMER
FAR OUT
FAR OUT
BUMMER
FAR OUT
BUMMER
```


### 6.4 Operator precedence

From highest (binds most tightly) to lowest:

| Level | Operators | Associativity |
| --- | --- | --- |
| 1 | Grouping `(expr)`, primary expressions | Explicit grouping |
| 2 | Call `f(...)`, index `x[...]` | Left-to-right chaining |
| 3 | Unary `MINUS`, `-` | Right |
| 4 | `TIMES`, `DIVIDED BY`, `MODULO` and symbols | Left |
| 5 | Binary `PLUS`, `MINUS` and symbols | Left |
| 6 | Ordering comparisons | Non-associative |
| 7 | `IS`, `IS NOT`, `==`, `!=` | Non-associative |
| 8 | `NOT`, `!` | Right |
| 9 | `AND ALSO DUDE`, `&&` | Left |
| 10 | `OR MAYBE`, `\|\|` | Left |

![Ladder of ten precedence levels, from grouping at the top to OR MAYBE at the bottom, with each level's associativity](images/fig-3-operator-precedence.svg)

*Figure 3. Operator precedence, highest to lowest. The table above gives the same information in words.*

> [!TIP]
> Dudelang's logical NOT binds less tightly than equality and ordering. `NOT n IS 0` means `NOT (n IS 0)`. To compare the inverted value itself, use `(NOT n) IS 0`.

Comparison and equality operators do not chain at their own precedence level. Instead of `1 < x < 10`, write `1 < x AND ALSO DUDE x < 10`. Mixed levels, such as `1 < 2 IS FAR OUT`, are valid.

Evaluation is left-to-right: operators evaluate both operands before checking types (except short-circuit logic), calls evaluate the callee before arguments, and indexing evaluates the target before the index. Argument expressions execute from left to right even if the callee ultimately isn't callable or the argument count is incorrect.

## 7. Input and output

### 7.1 Print

`I'LL TELL YOU WHAT I'M BLATHERING ABOUT <expression>` writes the value's display string followed by the host writer's newline. Print accepts one expression. Use concatenation or a list when combining multiple values.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Player: " PLUS "Maude"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [10, "pins", FAR OUT, NOSSING]
```

Expected output:

```output
Player: Maude
[10, "pins", FAR OUT, NOSSING]
```

Numbers display plainly, strings inside lists are quoted and escaped, and curly quotes inside a string are escaped when it is shown in a list:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1000000 TIMES 1000000
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 0.000001
I'LL TELL YOU WHAT I'M BLATHERING ABOUT ["a\"b", "tab\there", "back\\slash"]
```

Output:

```output
1000000000000
0.000001
["a\"b", "tab\there", "back\\slash"]
```


Numbers display independently of locale using plain decimal digits (no exponent), with the shortest round-trip representation expanded as necessary. Special numbers display as `NaN`, `Infinity`, and `-Infinity`. Strings print without quotes when printed directly; in lists, strings are quoted and escaped.

### 7.2 Read input

`WHERE'S THE FUCKING MONEY LEBOWSKI` is an expression that reads one line from the host's input. It removes the line terminator, returns a string (including an empty string for a blank input line), returns `NOSSING` at end of input, and does not automatically print a prompt.

Example with input lines `Maude` and `7`:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Enter your name:"
THIS WAS A VALUED player IT REALLY TIED THE ROOM TOGETHER AS WHERE'S THE FUCKING MONEY LEBOWSKI
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Enter your score:"
THIS WAS A VALUED entry IT REALLY TIED THE ROOM TOGETHER AS WHERE'S THE FUCKING MONEY LEBOWSKI
AM I WRONG THAT player IS NOSSING OR MAYBE entry IS NOSSING
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Input ended."
ALL RIGHT, PLAN B
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT player PLUS ": " PLUS BONES_OR_CLAMS(entry)
SHUT THE FUCK UP DONNY
```

Input:

```input
Maude
7
```

Expected output:

```output
Enter your name:
Enter your score:
Maude: 7
```

Without any input, both reads give `NOSSING`:

```dudelang
THIS WAS A VALUED line IT REALLY TIED THE ROOM TOGETHER AS WHERE'S THE FUCKING MONEY LEBOWSKI
I'LL TELL YOU WHAT I'M BLATHERING ABOUT line IS NOSSING
```

Output:

```output
FAR OUT
```

A blank input line is an empty string, not `NOSSING`:

```dudelang
THIS WAS A VALUED line IT REALLY TIED THE ROOM TOGETHER AS WHERE'S THE FUCKING MONEY LEBOWSKI
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(line)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT WHERE'S THE FUCKING MONEY LEBOWSKI
```

Input:

```input

```

Output:

```output
0
NOSSING
```

> [!CAUTION]
> The first example checks for end of input but assumes the score is valid numeric text. `BONES_OR_CLAMS` raises an error for malformed input. Wrap the conversion in a `try`/`catch` to handle that ([section 13.6](#136-try-catch-and-throw)).

## 8. Lists and strings

### 8.1 Create and read lists

Lists are ordered, mutable collections that can hold mixed types, including other lists and functions. Both forms of list literal are equivalent:

```dudelang
THIS WAS A VALUED items IT REALLY TIED THE ROOM TOGETHER AS OUR MOST MODESTLY PRICED RECEPTACLE [1, "two", [3, 4]]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT items
I'LL TELL YOU WHAT I'M BLATHERING ABOUT items[0]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT items[2][1]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(items)
```

Expected output:

```output
[1, "two", [3, 4]]
1
4
3
```

Indexes start at zero and must be finite whole numbers satisfying `0 <= index < length`. Negative indexes do not count from the end. Empty lists have no valid index.

### 8.2 Modify and append

```dudelang
THIS WAS A VALUED pins IT REALLY TIED THE ROOM TOGETHER AS [3, 7]
NEW SHIT HAS COME TO LIGHT FOR pins[0] IT'S 5
SLIP 10 UNDER MY DOOR pins
I'LL TELL YOU WHAT I'M BLATHERING ABOUT pins
```

Expected output:

```output
[5, 7, 10]
```

Index assignment accepts a name followed by one index. The initializers may be expressions; the index and replacement value are evaluated in that order before looking up the list. `SLIP` accepts an expression and a variable name holding a list.

Nested indexing is supported for reads but not direct nested assignment. Use an intermediate alias for a nested list:

```dudelang
THIS WAS A VALUED rows IT REALLY TIED THE ROOM TOGETHER AS [[1, 2], [3, 4]]
THIS WAS A VALUED row IT REALLY TIED THE ROOM TOGETHER AS rows[1]
NEW SHIT HAS COME TO LIGHT FOR row[0] IT'S 99
I'LL TELL YOU WHAT I'M BLATHERING ABOUT rows
```

Expected output:

```output
[[1, 2], [99, 4]]
```

### 8.3 Reference sharing and cycles

Assigning one list to another variable shares the same list. Passing it to a function does the same. Reassigning the alias to a new list does not reassign the original variable.

```dudelang
THIS WAS A VALUED original IT REALLY TIED THE ROOM TOGETHER AS [1]
THIS WAS A VALUED alias IT REALLY TIED THE ROOM TOGETHER AS original
SLIP 2 UNDER MY DOOR alias
I'LL TELL YOU WHAT I'M BLATHERING ABOUT original
SLIP original UNDER MY DOOR original
I'LL TELL YOU WHAT I'M BLATHERING ABOUT original
```

Expected output:

```output
[1, 2]
[1, 2, [...]]
```

A self-reference displays as `[...]` rather than expanding forever. This is not a copy or a special stored value. Independent lists with equal elements compare equal even when not the same object.

> [!NOTE]
> No standard-library operations for slicing, removing an element, sorting, or copying a list are supplied at this baseline. You can implement common operations by building a new list and iterating.

### 8.4 String indexing and Unicode

Strings support indexed reads and iteration but not mutation through index assignment or `SLIP`.

```dudelang
THIS WAS A VALUED word IT REALLY TIED THE ROOM TOGETHER AS "Dude"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT word[0]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT word[STRANDS(word) - 1]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS("😀")
```

Expected output:

```output
D
e
2
```

A UTF-16 code unit is not always a complete Unicode character. Supplementary characters such as the emoji above use two units; indexing or iterating may split them. Combining sequences also count multiple units. Dudelang does not currently offer grapheme-aware operations.

## 9. Decisions and conditions

An if-chain evaluates conditions in order. The first truthy branch runs; all later branches are skipped. If none match, the optional else branch runs. Each selected branch has its own local scope.

```dudelang
THIS WAS A VALUED score IT REALLY TIED THE ROOM TOGETHER AS 8
AM I WRONG THAT score IS 10
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Strike!"
HAS IT EVER OCCURRED TO YOU MAN THAT score >= 7
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Nice roll."
ALL RIGHT, PLAN B
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Try again."
SHUT THE FUCK UP DONNY
```

Expected output:

```output
Nice roll.
```

Zero or more else-if branches may follow the opening if, followed by at most one else. Use a single terminator after the entire chain. For nested chains, each chain needs its own terminator.

```dudelang
AM I WRONG THAT [1]
    AM I WRONG THAT BUMMER
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "unreachable"
    ALL RIGHT, PLAN B
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "nested"
    SHUT THE FUCK UP DONNY
SHUT THE FUCK UP DONNY
```

Expected output:

```output
nested
```

## 10. Loops and iteration

### 10.1 While

`KEEP ROLLING WHILE <condition>` evaluates the condition before every iteration. The body does not execute when the initial condition is falsy. A new local scope is created each iteration.

```dudelang
THIS WAS A VALUED frame IT REALLY TIED THE ROOM TOGETHER AS 1
KEEP ROLLING WHILE frame <= 3
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Frame " PLUS frame
    NEW SHIT HAS COME TO LIGHT FOR frame IT'S frame PLUS 1
SHUT THE FUCK UP DONNY
```

Expected output:

```output
Frame 1
Frame 2
Frame 3
```

### 10.2 For-each

`FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER <name> IN <expression>` traverses a list or string. The collection expression is evaluated once. Each iteration has a fresh mutable loop variable in the scope of its body.

```dudelang
FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER pin IN [3, 7, 10]
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT pin
SHUT THE FUCK UP DONNY
FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER letter IN "Dude"
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT letter
SHUT THE FUCK UP DONNY
```

Expected output:

```output
3
7
10
D
u
d
e
```

Lists are iterated using a shallow snapshot of their elements. Appending or replacing top-level slots during iteration does not change the scheduled sequence. Nested lists remain shared, so mutations to their contents are visible.

```dudelang
THIS WAS A VALUED rolls IT REALLY TIED THE ROOM TOGETHER AS [1, 2]
FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER roll IN rolls
    SLIP roll TIMES 10 UNDER MY DOOR rolls
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT roll
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT rolls
```

Expected output:

```output
1
2
[1, 2, 10, 20]
```

### 10.3 Break and continue

- `OVER THE LINE` immediately exits the nearest enclosing loop.
- `NEXT FRAME` skips the rest of the current iteration and continues the nearest enclosing loop.
- Both are syntax errors outside a loop. A function nested syntactically inside a loop cannot break or continue the surrounding loop.

```dudelang
FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER n IN [1, 2, 3, 4, 5]
    AM I WRONG THAT n IS 2
        NEXT FRAME
    SHUT THE FUCK UP DONNY
    AM I WRONG THAT n IS 4
        OVER THE LINE
    SHUT THE FUCK UP DONNY
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT n
SHUT THE FUCK UP DONNY
```

Expected output:

```output
1
3
```

> [!WARNING]
> While loops have no iteration limit. Always include an exit condition or a reachable break; when embedding, do not run untrusted programs directly without external time and resource controls.

## 11. Functions and closures

### 11.1 Declare, call, and return

A function packages reusable code. Declaring one creates a constant function binding; the body runs only when called.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU add(a, b)
    THROWING ROCKS TONIGHT a PLUS b
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT add(3, 4)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT IT'S YOUR ROLL add(10, 2)
```

Expected output:

```output
7
12
```

The syntax for calling a function is `name(arguments)` or `IT'S YOUR ROLL name(arguments)`. Parameters have no declared type. Exactly the declared number of arguments is required. Arguments are evaluated before the call, and each parameter is a fresh mutable binding in the function body scope.

`THROWING ROCKS TONIGHT <expression>` returns a value and exits the function, including any nested branches and loops. `FUCK IT, LET'S GO BOWLING` exits and returns `NOSSING`. Reaching a function's closing terminator without a return also returns `NOSSING`.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU greet(name)
    AM I WRONG THAT name IS NOSSING
        FUCK IT, LET'S GO BOWLING
    SHUT THE FUCK UP DONNY
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Hello, " PLUS name
SHUT THE FUCK UP DONNY
IT'S YOUR ROLL greet("Maude")
I'LL TELL YOU WHAT I'M BLATHERING ABOUT greet(NOSSING)
```

Expected output:

```output
Hello, Maude
NOSSING
```

Both return phrases work from inside nested branches and loops:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU firstEven(values)
    FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER v IN values
        AM I WRONG THAT v MODULO 2 IS 0
            THROWING ROCKS TONIGHT v
        SHUT THE FUCK UP DONNY
    SHUT THE FUCK UP DONNY
    FUCK IT, LET'S GO BOWLING
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT firstEven([1, 3, 4, 6])
I'LL TELL YOU WHAT I'M BLATHERING ABOUT firstEven([1, 3])
```

Output:

```output
4
NOSSING
```

A call used as a standalone statement discards its return value. Extra parentheses around a call, as in `(f(1))`, are allowed, and the statement still counts as a call. A bare expression such as `1 PLUS 2` or `f()[0]` is not allowed as a statement, because its outermost part is not a call.

### 11.2 Calls in reassignment

Longest-match lexing treats `IT'S YOUR ROLL` as a single phrase. The grammar explicitly allows it to serve as the beginning of the reassignment value, including the rest of the expression.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU timesTen(n)
    THROWING ROCKS TONIGHT n TIMES 10
SHUT THE FUCK UP DONNY
THIS WAS A VALUED result IT REALLY TIED THE ROOM TOGETHER AS 0
NEW SHIT HAS COME TO LIGHT FOR result IT'S YOUR ROLL timesTen(1) PLUS 2
I'LL TELL YOU WHAT I'M BLATHERING ABOUT result
NEW SHIT HAS COME TO LIGHT FOR result IT'S timesTen(2)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT result
```

Expected output:

```output
12
20
```

Writing the explicit separator followed by the prefixed call (`IT'S IT'S YOUR ROLL timesTen(1)`) also parses, but the merged form is more readable. It works the same way when the target is a list element:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU timesTen(n)
    THROWING ROCKS TONIGHT n TIMES 10
SHUT THE FUCK UP DONNY
THIS WAS A VALUED xs IT REALLY TIED THE ROOM TOGETHER AS [0, 0]
NEW SHIT HAS COME TO LIGHT FOR xs[1] IT'S YOUR ROLL timesTen(1) PLUS 2
NEW SHIT HAS COME TO LIGHT FOR xs[0] IT'S IT'S YOUR ROLL timesTen(5)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT xs
```

Output:

```output
[50, 12]
```



### 11.3 Recursion

A function may call itself after it has been declared, or call another declared function. Mutual recursion is possible when both definitions execute before the first call.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU factorial(n)
    AM I WRONG THAT n <= 1
        THROWING ROCKS TONIGHT 1
    SHUT THE FUCK UP DONNY
    THROWING ROCKS TONIGHT n TIMES factorial(n - 1)
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT factorial(5)
```

Expected output:

```output
120
```

This example assumes a nonnegative whole-number input. Recursion must have a base case. The default maximum active call depth is 512; the next call raises a catchable error ([section 16](#16-limits-and-responsible-execution)).

Two functions may call each other, as long as both are declared before the first call runs:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU isEven(n)
    AM I WRONG THAT n IS 0
        THROWING ROCKS TONIGHT FAR OUT
    SHUT THE FUCK UP DONNY
    THROWING ROCKS TONIGHT isOdd(n - 1)
SHUT THE FUCK UP DONNY
THIS IS WHAT HAPPENS WHEN YOU isOdd(n)
    AM I WRONG THAT n IS 0
        THROWING ROCKS TONIGHT BUMMER
    SHUT THE FUCK UP DONNY
    THROWING ROCKS TONIGHT isEven(n - 1)
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT isEven(10)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT isOdd(7)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT isEven(7)
```

Output:

```output
FAR OUT
FAR OUT
BUMMER
```



### 11.4 First-class functions and lexical closures

Functions are values. They may be stored in variables and lists, passed as arguments, returned, and called through another expression. A nested function captures its defining environment by reference, which allows it to preserve state beyond the lifetime of the outer function call.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU makeCounter(start)
    THIS WAS A VALUED count IT REALLY TIED THE ROOM TOGETHER AS start
    THIS IS WHAT HAPPENS WHEN YOU next()
        NEW SHIT HAS COME TO LIGHT FOR count IT'S count PLUS 1
        THROWING ROCKS TONIGHT count
    SHUT THE FUCK UP DONNY
    THROWING ROCKS TONIGHT next
SHUT THE FUCK UP DONNY
THIS WAS A VALUED first IT REALLY TIED THE ROOM TOGETHER AS makeCounter(0)
THIS WAS A VALUED second IT REALLY TIED THE ROOM TOGETHER AS makeCounter(100)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [first(), first(), second(), first()]
```

Expected output:

```output
[1, 2, 101, 3]
```

Each call to `makeCounter` produces an independent environment. The returned function holds onto that environment.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU doubleIt(n)
    THROWING ROCKS TONIGHT n TIMES 2
SHUT THE FUCK UP DONNY
THIS IS WHAT HAPPENS WHEN YOU apply(fn, value)
    THROWING ROCKS TONIGHT fn(value)
SHUT THE FUCK UP DONNY
THIS WAS A VALUED functions IT REALLY TIED THE ROOM TOGETHER AS [doubleIt]
I'LL TELL YOU WHAT I'M BLATHERING ABOUT apply(functions[0], 6)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT functions[0](7)
```

Expected output:

```output
12
14
```

Normal calls accept any postfix callee, including `makeCounter(0)()` and `functions[0](7)`. With the themed prefix, the callee must be a name or a parenthesized expression, such as `IT'S YOUR ROLL (functions[0])(7)`.

### 11.5 Parameter and closure rules

- Function parameters use case-sensitive names; duplicate names are rejected at parse time.
- Parameters and direct declarations in the function body share a scope. A local declaration cannot reuse a parameter name there, but a nested branch may shadow it.
- Reassigning a parameter changes that local binding, not the caller's binding. Mutating a shared list passed as an argument changes the list itself.
- A declaration inside a branch or loop does not become globally visible.
- A function captures variables, not frozen copies of their values. A function created in a for-each iteration captures that iteration's fresh loop binding.
- There are no default, optional, named, or variadic arguments at this baseline.

A function made inside a loop captures that iteration's own loop variable, and a parameter can be reassigned without touching the caller's variable:

```dudelang
THIS WAS A VALUED makers IT REALLY TIED THE ROOM TOGETHER AS []
FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER n IN [1, 2, 3]
    THIS IS WHAT HAPPENS WHEN YOU show()
        THROWING ROCKS TONIGHT n TIMES 10
    SHUT THE FUCK UP DONNY
    SLIP show UNDER MY DOOR makers
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [makers[0](), makers[1](), makers[2]()]
THIS IS WHAT HAPPENS WHEN YOU bump(n, found)
    NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
    SLIP n UNDER MY DOOR found
SHUT THE FUCK UP DONNY
THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 5
THIS WAS A VALUED seen IT REALLY TIED THE ROOM TOGETHER AS []
bump(n, seen)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [n, seen]
```

Output:

```output
[10, 20, 30]
[5, [6]]
```



## 12. Built-in standard library

All five built-ins are available from the start of an interpreter session. Their names are case-sensitive identifiers, so uppercase spelling matters. User code may shadow them in a nearer scope, but cannot reassign the original constant binding:

```dudelang
THIS WAS A VALUED STRANDS IT REALLY TIED THE ROOM TOGETHER AS "mine now"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS
AM I WRONG THAT FAR OUT
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS
SHUT THE FUCK UP DONNY
```

Output:

```output
mine now
mine now
```

Each built-in is also a value, so it can be stored, passed, and compared like a function. A built-in's own errors are listed in [section 13.4](#134-runtime-errors).

| Function | Arguments | Returns |
| --- | --- | --- |
| `WHITE_RUSSIAN(value)` | Any value | Display string |
| `BONES_OR_CLAMS(value)` | Number, numeric string, Boolean | Number |
| `STRANDS(value)` | List or string | Length |
| `SOMETIMES_YOU_EAT_THE_BAR(min, max)` | Two bounded whole numbers | Random whole number |
| `SHOMER_SHABBAS(ms)` | Nonnegative bounded whole number | `NOSSING` |

### 12.1 WHITE_RUSSIAN

Returns the same display string used by print and string concatenation, including quotes around strings within lists, special Boolean/null names, cycle handling, and display limits.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT WHITE_RUSSIAN([1, "two", FAR OUT])
I'LL TELL YOU WHAT I'M BLATHERING ABOUT WHITE_RUSSIAN(NOSSING)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT WHITE_RUSSIAN(42) IS "42"
```

Expected output:

```output
[1, "two", FAR OUT]
NOSSING
FAR OUT
```

### 12.2 BONES_OR_CLAMS

Converts a number unchanged, `FAR OUT` to 1, `BUMMER` to 0, or a numeric string to a finite number. Numeric strings may include an optional leading sign; surrounding spaces, tabs, CR or LF are accepted. A decimal point requires digits on both sides. Exponents, commas, special strings such as `"NaN"`, and out-of-range numbers are rejected.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT BONES_OR_CLAMS("  +12.5 ")
I'LL TELL YOU WHAT I'M BLATHERING ABOUT BONES_OR_CLAMS(FAR OUT)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT BONES_OR_CLAMS(BUMMER)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT BONES_OR_CLAMS("-3") PLUS 5
```

Expected output:

```output
12.5
1
0
2
```

Passing a list, null, function, built-in, or a nonnumeric string raises a type-mismatch error. Already numeric nonfinite values pass through unchanged; conversion of a string must yield a finite value.

### 12.3 STRANDS

Returns the number of elements in a list or number of UTF-16 code units in a string. It is not recursive; the length of a nested list counts each top-level element once.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS([])
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS([1, [2, 3]])
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS("Dude")
```

Expected output:

```output
0
2
4
```

Other argument types raise a type-mismatch error.

### 12.4 SOMETIMES_YOU_EAT_THE_BAR

Returns a random whole number between `min` and `max`, inclusive. Both arguments must be whole numbers in the range -9007199254740992 to 9007199254740992, and the lower bound cannot exceed the upper bound.

```dudelang
THIS WAS A VALUED roll IT REALLY TIED THE ROOM TOGETHER AS SOMETIMES_YOU_EAT_THE_BAR(1, 6)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT roll >= 1 AND ALSO DUDE roll <= 6
I'LL TELL YOU WHAT I'M BLATHERING ABOUT SOMETIMES_YOU_EAT_THE_BAR(10, 10)
```

Expected output:

```output
FAR OUT
10
```

The result comes from the host-provided .NET random generator. A seeded generator can make testing repeatable in a given runtime. This is not a cryptographic random number API.

### 12.5 SHOMER_SHABBAS

Requests a synchronous wait of `ms` milliseconds through the host's sleep callback. The argument must be a whole number from 0 to 2147483647 inclusive; it returns `NOSSING`.

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Before"
SHOMER_SHABBAS(0)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "After"
```

Expected output:

```output
Before
After
```

> [!CAUTION]
> The default callback is `Thread.Sleep`, which blocks the executing thread. A host may substitute a callback for testing or enforce a wait limit. A large valid argument can otherwise block for about 24.8 days.

## 13. Diagnostics and error handling

### 13.1 Syntax versus runtime errors

| Error class | Detected | Effect |
| --- | --- | --- |
| Lexical error | While reading tokens | Prevents execution |
| Parser error | While validating syntax | Prevents execution |
| Runtime error | While executing a valid tree | Stops execution unless a `try`/`catch` catches it ([section 13.6](#136-try-catch-and-throw)); completed side effects remain |
| Host exception | Outside or underneath language evaluation | Not a Dudelang error: a `try`/`catch` cannot catch it, and it reaches the host unchanged |

The lexer and parser collect diagnostics rather than throwing for ordinary invalid source. The parser returns no program when there are syntax errors. It normally recovers at the next statement line and reports errors in source order; hard lexical errors take precedence over parser diagnostics. Nesting limits can stop parsing early.

An incomplete block, bracket, or block comment is distinguished from invalid input using `IsIncomplete` when no independent error exists. The REPL uses this to wait for more lines ([section 17](#17-command-line-and-repl)). A missing closing quote is a syntax error, not a request for a multiline string.

### 13.2 Understanding locations

Dudelang diagnostics contain a message and, when available, a source span: line and column are one-based, length is a character count (UTF-16 units) that may be zero at end of input. The command-line runner prints each one as `file:line:column: message` on standard error. The snippets in this manual show the same thing without the file name: an `error` block lists one `line:column: message` per diagnostic.

This **invalid** program prints nothing, because parsing fails before anything runs. The second `IS` is the reported token:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "This will not print"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 IS 1 IS 1
```

Error:

```error
2:48: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Comparisons can't be chained)
```

In contrast, this program fails while running, so it prints `First` before the error. Completed side effects stay:

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "First"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 10 / 0
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Never reached"
```

Output:

```output
First
```

Error:

```error
2:44: Mark it zero! Division by zero—you're entering a world of pain.
```

The span tells you what to inspect even when it is not the precise source of the underlying logical mistake.

### 13.3 Syntax errors

Every syntax error uses one general message with a detail in the parentheses:

```text
Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})
```

The details are listed below. Keyword phrases in a detail always use their canonical spelling, however they were typed; symbols, names, and literals appear as written.

**Lexical errors**

| Problem | Detail | Located at |
| --- | --- | --- |
| Unexpected character | `Unexpected character {character}` | The character |
| Unterminated string | `Missing closing quote for this string` | The opening quote |
| Unknown escape | `Unknown escape '\{character}'` | The backslash |
| Unterminated block comment | `Missing V.I. LENIN for the comment opened at line {line}` | `I AM THE WALRUS` |
| Bracket never closed | `Missing '{closer}' for the '{opener}' opened at line {line}` | The opening bracket |
| Mismatched closing bracket | `Expected '{closer}' to close the '{opener}' opened at line {line}, but found '{found}'` | The closing bracket |
| Closing bracket with nothing open | `Found '{closer}' with no '{opener}' to close` | The closing bracket |
| Number literal too large | `Number is too large` | The number |
| Word touching a number | `Unexpected '{word}' right after a number` | The word |

`{character}` is the character in single quotes (`'@'`), or its code point when it is invisible (`U+00A0`, a non-breaking space). `{character}` in the escape detail is whatever followed the backslash.

**Parser errors**

| Problem | Detail | Located at |
| --- | --- | --- |
| Wrong or missing token | `Expected {expected}, but found {found}` | The token found |
| Chained equality or comparison | `Comparisons can't be chained` | The second operator |
| Bare expression that is not a call | `Only a call can stand alone as a statement` | The start of the statement |
| Duplicate parameter | `Duplicate parameter '{name}'` | The repeated name |
| Misplaced start bookend | `'THIS STORY I'M ABOUT TO UNFOLD' must be the first statement` | The bookend |
| Misplaced end bookend | `'WELP, THAT ABOUT DOES HER' must be the last statement` | The bookend |
| Terminator with nothing open | `Found 'SHUT THE FUCK UP DONNY' with no block to close` | The terminator |
| Stray `ALL RIGHT, PLAN B`, `HAS IT EVER OCCURRED TO YOU MAN THAT`, or catch phrase | `Found '{keyword}' with no '{opener}' waiting for it` | The stray phrase |
| Block never closed | `Missing SHUT THE FUCK UP DONNY for the block opened at line {line}` | The block's opening phrase |
| Source nested too deeply | `Nested deeper than {max} levels` | The token that goes too deep |
| The host stack runs low while parsing | `Nested too deeply` | Where parsing stopped |

In `Expected {expected}, but found {found}`, `{expected}` is `a value`, `a name`, `a statement`, `the end of the line`, or a phrase or symbol in quotes. `{found}` is the token in quotes, `the end of the line`, or `the end of the input`. A line that starts with an expression followed by something that cannot continue it (such as `print x`) is reported at its first token as `Expected a statement, but found ...`, because the first word is usually the mistake.

Two more syntax errors do not use the general message:

| Problem | Message | Located at |
| --- | --- | --- |
| Break or continue outside a loop | `You're not even bowling, Dude. '{keyword}' only works inside a loop.` | The phrase |
| Return outside a function | `This is a very complicated case, Maude. '{keyword}' only works inside a function.` | The phrase |

`{keyword}` is the phrase in its canonical spelling. A function body inside a loop does not count as inside the loop.

**How syntax errors are reported**

- Every bad statement is reported, in source order. After an error the rest of that line is skipped, and the body of a block with a bad first line still belongs to that block.
- If the lexer found errors, only those are reported, except that an unclosed bracket or block comment is reported together with any parser errors before the end of the input.
- When several blocks are open at the end of the input, only the innermost is reported. A branch or catch that belongs to a block further out also ends the blocks inside it, which are then unterminated. A `WELP, THAT ABOUT DOES HER` on the last line is in its place, so only the missing terminator is reported.
- Nesting past 256 levels stops parsing.

**Examples**

Each example below is a complete program. None of them runs, because every one is rejected before execution begins.

**An unexpected character**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 5 @ 3
```

Error:

```error
1:43: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Unexpected character '@')
```

**A string that never closes (a string cannot span lines, so a second error follows when the next quote opens a new string)**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "line one
line two"
```

Error:

```error
1:41: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Missing closing quote for this string)
2:9: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Missing closing quote for this string)
```

**An unknown escape**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "a\qb"
```

Error:

```error
1:43: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Unknown escape '\q')
```

**A block comment that never closes**

```dudelang
I AM THE WALRUS
This comment never ends.
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Missing V.I. LENIN for the comment opened at line 1)
```

**A bracket that never closes**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [1, 2
```

Error:

```error
1:41: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Missing ']' for the '[' opened at line 1)
```

**A closing bracket of the wrong kind**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [1, 2)
```

Error:

```error
1:46: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected ']' to close the '[' opened at line 1, but found ')')
```

**A closing bracket with nothing to close**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1)
```

Error:

```error
1:42: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Found ')' with no '(' to close)
```

**A word touching a number**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2PLUS 3
```

Error:

```error
1:42: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Unexpected 'PLUS' right after a number)
```

**A value is missing**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT PLUS 3
```

Error:

```error
1:41: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a value, but found 'PLUS')
```

**A line that does not start with a statement**

```dudelang
print x
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a statement, but found 'print')
```

**Two commas where a phrase allows one**

```dudelang
AM I WRONG THAT FAR OUT
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1
ALL RIGHT,, PLAN B
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2
SHUT THE FUCK UP DONNY
```

Error:

```error
3:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a statement, but found 'ALL')
```

**A reserved word used as a name**

```dudelang
THIS WAS A VALUED IS IT REALLY TIED THE ROOM TOGETHER AS 1
```

Error:

```error
1:19: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a name, but found 'IS')
```

**A chained comparison**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 IS 1 IS 1
```

Error:

```error
1:48: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Comparisons can't be chained)
```

**A bare expression**

```dudelang
1 PLUS 2
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Only a call can stand alone as a statement)
```

**A duplicate parameter**

```dudelang
THIS IS WHAT HAPPENS WHEN YOU f(a, a)
SHUT THE FUCK UP DONNY
```

Error:

```error
1:36: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Duplicate parameter 'a')
```

**A start bookend that is not first**

```dudelang
THIS STORY I'M ABOUT TO UNFOLD
THIS STORY I'M ABOUT TO UNFOLD
```

Error:

```error
2:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. ('THIS STORY I'M ABOUT TO UNFOLD' must be the first statement)
```

**An end bookend that is not last**

```dudelang
WELP, THAT ABOUT DOES HER
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. ('WELP, THAT ABOUT DOES HER' must be the last statement)
```

**A terminator with nothing to close**

```dudelang
SHUT THE FUCK UP DONNY
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Found 'SHUT THE FUCK UP DONNY' with no block to close)
```

**An else with no if**

```dudelang
ALL RIGHT, PLAN B
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Found 'ALL RIGHT, PLAN B' with no 'AM I WRONG THAT' waiting for it)
```

**A catch with no try**

```dudelang
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Found 'THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS' with no 'NOTHING IS FUCKED HERE' waiting for it)
```

**A try with no catch**

```dudelang
NOTHING IS FUCKED HERE
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1
SHUT THE FUCK UP DONNY
```

Error:

```error
3:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected 'THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS', but found 'SHUT THE FUCK UP DONNY')
```

**A block that never closes**

```dudelang
KEEP ROLLING WHILE FAR OUT
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1
```

Error:

```error
1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Missing SHUT THE FUCK UP DONNY for the block opened at line 1)
```

**Break outside a loop**

```dudelang
OVER THE LINE
```

Error:

```error
1:1: You're not even bowling, Dude. 'OVER THE LINE' only works inside a loop.
```

**Continue outside a loop**

```dudelang
NEXT FRAME
```

Error:

```error
1:1: You're not even bowling, Dude. 'NEXT FRAME' only works inside a loop.
```

**Return outside a function**

```dudelang
THROWING ROCKS TONIGHT 1
```

Error:

```error
1:1: This is a very complicated case, Maude. 'THROWING ROCKS TONIGHT' only works inside a function.
```

**Void return outside a function**

```dudelang
FUCK IT, LET'S GO BOWLING
```

Error:

```error
1:1: This is a very complicated case, Maude. 'FUCK IT, LET'S GO BOWLING' only works inside a function.
```

Three syntax errors have no snippet because their source is impractical to print here: a number literal larger than the largest finite number, about 1.8 × 10^308, such as `2` followed by 308 zeros (`Number is too large`), a non-breaking space in the source (`Unexpected character U+00A0`), and nesting past 256 levels, such as 257 opening parentheses in a row (`Nested deeper than 256 levels`). The test suite covers each of them.

### 13.4 Runtime errors

Runtime errors are `DudeRuntimeException` in C# and are catchable by a Dudelang `try`/`catch`.

| Problem | Message |
| --- | --- |
| Undefined name | `Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.` |
| Redeclaration in the same scope | `That's just, like, your opinion, man. '{name}' is already declared in this scope.` |
| Reassigning a constant | `Across this line you do not cross, Dude! '{name}' was drawn in the sand.` |
| Division or modulo by zero | `Mark it zero! Division by zero—you're entering a world of pain.` |
| Wrong type | `Obviously you're not a golfer. {detail}` (see below) |
| Index out of bounds | `Over the line, Smokey! Index {index} is out of bounds.` |
| Wrong argument count | `What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.` |
| Calling a variable that is not a function | `Forget it, Donny. You're out of your element—'{name}' is not callable.` |
| Calling a value that is not a plain name | `Forget it, Donny. You're out of your element—{value} is not callable.` |
| Failed assertion | `Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.` |
| Too many active calls | `Nothing is fucked?! Maximum recursion depth ({max}) exceeded.` |
| Value nested too deeply | `Nothing is fucked?! Maximum nesting depth ({max}) exceeded.` |
| String too long | `Nothing is fucked?! Maximum string length ({max}) exceeded.` |

`{name}` is the name as written, except that an argument-count error shows the name the function was **declared** with, even when it is called through another variable. A callee that is not a plain name, as in `5(1)` or `fns[0](1)`, is named by its type without quotes.

**Type mismatches** start with the general message `Obviously you're not a golfer. {detail}` and one of these details:

| Problem | Detail |
| --- | --- |
| `MINUS`, `TIMES`, `DIVIDED BY`, or `MODULO` without two numbers | `'{operator}' needs two numbers, but got {left} and {right}.` |
| `PLUS` with neither two numbers nor a string | `'PLUS' needs two numbers or at least one string, but got {left} and {right}.` |
| Comparison of anything but two numbers or two strings | `'{operator}' needs two numbers or two strings, but got {left} and {right}.` |
| Unary minus on a non-number | `'MINUS' needs a number, but got {value}.` |
| Index that is not a whole number | `An index must be a whole number, but got {value}.` |
| Indexing something that is not a list or string | `Only a list or a string can be indexed, but got {value}.` |
| Index assignment to something that is not a list | `Only a list's elements can be changed, but '{name}' is {value}.` |
| `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER` over something that is not a list or string | `Only a list or a string can be looped over, but got {value}.` |
| `SLIP` into something that is not a list | `Only a list can be appended to, but '{name}' is {value}.` |
| `STRANDS` of the wrong type | `'STRANDS' needs a list or a string, but got {value}.` |
| `BONES_OR_CLAMS` of the wrong type | `'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got {value}.` |
| `BONES_OR_CLAMS` of a string that is not a number | `'BONES_OR_CLAMS' can't read {text} as a number.` |
| `SOMETIMES_YOU_EAT_THE_BAR` bound that is not a whole number in range | `'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got {value}.` |
| `SOMETIMES_YOU_EAT_THE_BAR` with the lower bound last | `'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got {min} and {max}.` |
| `SHOMER_SHABBAS` time that is not a whole number in range | `'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got {value}.` |

`{left}`, `{right}`, and `{value}` name the type: `a number`, `a string`, `a Boolean`, `NOSSING`, `a list`, `a function`, or `a built-in`. Where the value is a number that is the problem (a fractional index or bound), the number itself is shown (`but got 1.5.`). `{operator}` is always the phrase, even if the symbol was typed. In `{text}` the string is quoted the way it displays inside a list (`"1e3"`).

**Where runtime errors point**

| Error | Located at |
| --- | --- |
| Wrong operand types, division or modulo by zero, and the nesting-depth guard from `PLUS`, `IS`, or `IS NOT` | The operator |
| Undefined name, redeclaration, reassigning a constant, and `SLIP` or index assignment to a variable that does not hold a list | The name |
| Index that is not a whole number or is out of bounds | The index |
| Value that cannot be indexed or looped over, and a value too deeply nested to print or throw | That value |
| Wrong argument count, calling a non-function, the call-depth guard, and `SOMETIMES_YOU_EAT_THE_BAR` with the bounds the wrong way round | The start of the call |
| Any other bad argument to a built-in, including the nesting-depth guard from `WHITE_RUSSIAN` | That argument |
| Failed assertion and `throw` | The start of the statement |
| The nesting-depth guard from the host-stack backstop ([section 16](#16-limits-and-responsible-execution)) | The statement or expression that was about to run |

An index or value that is itself an operation is located at its operator. Calls and indexing have no operator, so `x[0][1]` is located at its first token, `x`, when `x[0]` cannot be indexed.

**Examples**

Each example runs up to the failing line. Anything printed before it stays printed.

**An undefined name**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT missing
```

Error:

```error
1:41: Were you listening to the Dude's story, Donny? 'missing' has no frame of reference.
```

**A name declared twice in one scope**

```dudelang
THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 1
THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 2
```

Error:

```error
2:19: That's just, like, your opinion, man. 'x' is already declared in this scope.
```

**A constant that is reassigned**

```dudelang
DRAWING A LINE IN THE SAND FOR x AS 1
NEW SHIT HAS COME TO LIGHT FOR x IT'S 2
```

Error:

```error
2:32: Across this line you do not cross, Dude! 'x' was drawn in the sand.
```

**Division by zero**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 10 / 0
```

Error:

```error
1:44: Mark it zero! Division by zero—you're entering a world of pain.
```

**Remainder by zero**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 10 MODULO 0
```

Error:

```error
1:44: Mark it zero! Division by zero—you're entering a world of pain.
```

**Multiplication of the wrong types (the message names the phrase, `TIMES`, though the symbol was typed)**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "a" * 3
```

Error:

```error
1:45: Obviously you're not a golfer. 'TIMES' needs two numbers, but got a string and a number.
```

**Subtraction of the wrong types**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 MINUS BUMMER
```

Error:

```error
1:43: Obviously you're not a golfer. 'MINUS' needs two numbers, but got a number and a Boolean.
```

**Division of the wrong types**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 DIVIDED BY NOSSING
```

Error:

```error
1:43: Obviously you're not a golfer. 'DIVIDED BY' needs two numbers, but got a number and NOSSING.
```

**Remainder of the wrong types**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [1] MODULO 2
```

Error:

```error
1:45: Obviously you're not a golfer. 'MODULO' needs two numbers, but got a list and a number.
```

**Addition with neither two numbers nor a string**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT FAR OUT PLUS NOSSING
```

Error:

```error
1:49: Obviously you're not a golfer. 'PLUS' needs two numbers or at least one string, but got a Boolean and NOSSING.
```

**Comparing a number with a string**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 DRAWS LESS WATER THAN "a"
```

Error:

```error
1:43: Obviously you're not a golfer. 'DRAWS LESS WATER THAN' needs two numbers or two strings, but got a number and a string.
```

**Negating a non-number**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT -"a"
```

Error:

```error
1:41: Obviously you're not a golfer. 'MINUS' needs a number, but got a string.
```

**An index that is not a whole number**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [1, 2][1.5]
```

Error:

```error
1:48: Obviously you're not a golfer. An index must be a whole number, but got 1.5.
```

**Indexing something that is not a list or string**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 5[0]
```

Error:

```error
1:41: Obviously you're not a golfer. Only a list or a string can be indexed, but got a number.
```

**Index assignment to something that is not a list**

```dudelang
THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 5
NEW SHIT HAS COME TO LIGHT FOR n[0] IT'S 1
```

Error:

```error
2:32: Obviously you're not a golfer. Only a list's elements can be changed, but 'n' is a number.
```

**Looping over something that is not a list or string**

```dudelang
FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER x IN 5
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT x
SHUT THE FUCK UP DONNY
```

Error:

```error
1:47: Obviously you're not a golfer. Only a list or a string can be looped over, but got a number.
```

**Appending to something that is not a list**

```dudelang
THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 5
SLIP 1 UNDER MY DOOR n
```

Error:

```error
2:22: Obviously you're not a golfer. Only a list can be appended to, but 'n' is a number.
```

**STRANDS of the wrong type**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(5)
```

Error:

```error
1:49: Obviously you're not a golfer. 'STRANDS' needs a list or a string, but got a number.
```

**BONES_OR_CLAMS of the wrong type**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT BONES_OR_CLAMS([1])
```

Error:

```error
1:56: Obviously you're not a golfer. 'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got a list.
```

**BONES_OR_CLAMS of a string that is not a number**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT BONES_OR_CLAMS("1e3")
```

Error:

```error
1:56: Obviously you're not a golfer. 'BONES_OR_CLAMS' can't read "1e3" as a number.
```

**SOMETIMES_YOU_EAT_THE_BAR with a bound that is not a whole number**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT SOMETIMES_YOU_EAT_THE_BAR(1.5, 6)
```

Error:

```error
1:67: Obviously you're not a golfer. 'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got 1.5.
```

**SOMETIMES_YOU_EAT_THE_BAR with the bounds the wrong way round**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT SOMETIMES_YOU_EAT_THE_BAR(6, 1)
```

Error:

```error
1:41: Obviously you're not a golfer. 'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got 6 and 1.
```

**SHOMER_SHABBAS with a time out of range**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT SHOMER_SHABBAS(-1)
```

Error:

```error
1:56: Obviously you're not a golfer. 'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got -1.
```

**An index past the end**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [1, 2][2]
```

Error:

```error
1:48: Over the line, Smokey! Index 2 is out of bounds.
```

**A negative index**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT [1, 2][-1]
```

Error:

```error
1:48: Over the line, Smokey! Index -1 is out of bounds.
```

**The wrong number of arguments**

```dudelang
THIS IS WHAT HAPPENS WHEN YOU add(a, b)
    THROWING ROCKS TONIGHT a PLUS b
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT add(1)
```

Error:

```error
4:41: What in God's holy name are you blathering about? 'add' expects 2 arguments, got 1.
```

**Calling a variable that holds a non-function**

```dudelang
THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 5
I'LL TELL YOU WHAT I'M BLATHERING ABOUT n(1)
```

Error:

```error
2:41: Forget it, Donny. You're out of your element—'n' is not callable.
```

**Calling a value that has no name**

```dudelang
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 5(1)
```

Error:

```error
1:41: Forget it, Donny. You're out of your element—a number is not callable.
```

**A failed assert**

```dudelang
THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES BUMMER
```

Error:

```error
1:1: Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.
```

**A throw that nothing catches (the message is the thrown value's display string)**

```dudelang
YOU'RE ENTERING A WORLD OF PAIN "Boom"
```

Error:

```error
1:1: Boom
```

**Recursion that never ends**

```dudelang
THIS IS WHAT HAPPENS WHEN YOU forever(n)
    THROWING ROCKS TONIGHT forever(n PLUS 1)
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT forever(0)
```

Error:

```error
2:28: Nothing is fucked?! Maximum recursion depth (512) exceeded.
```

**A list nested too deeply to display**

```dudelang
THIS WAS A VALUED deep IT REALLY TIED THE ROOM TOGETHER AS []
THIS WAS A VALUED i IT REALLY TIED THE ROOM TOGETHER AS 0
KEEP ROLLING WHILE i < 130
    NEW SHIT HAS COME TO LIGHT FOR deep IT'S [deep]
    NEW SHIT HAS COME TO LIGHT FOR i IT'S i PLUS 1
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT deep
```

Error:

```error
7:41: Nothing is fucked?! Maximum nesting depth (128) exceeded.
```

**A string that keeps doubling (the error points at the `PLUS`)**

```dudelang
THIS WAS A VALUED s IT REALLY TIED THE ROOM TOGETHER AS "Dude"
KEEP ROLLING WHILE FAR OUT
    NEW SHIT HAS COME TO LIGHT FOR s IT'S s PLUS s
SHUT THE FUCK UP DONNY
```

Error:

```error
3:45: Nothing is fucked?! Maximum string length (1000000) exceeded.
```

### 13.5 Assertions

An assertion checks an expected condition at runtime. A truthy condition does nothing; a falsy one raises the assertion-failed runtime error, located at the start of the statement.

```dudelang
THIS WAS A VALUED roll IT REALLY TIED THE ROOM TOGETHER AS 7
THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES roll >= 0 AND ALSO DUDE roll <= 10
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Valid roll"
```

Output:

```output
Valid roll
```

A failing assertion stops the program (or is caught by a `try`/`catch`):

```dudelang
THIS WAS A VALUED roll IT REALLY TIED THE ROOM TOGETHER AS 11
THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES roll >= 0 AND ALSO DUDE roll <= 10
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Valid roll"
```

Error:

```error
2:1: Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.
```

### 13.6 Try, catch, and throw

```text
NOTHING IS FUCKED HERE
    <statements that might fail>
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <name>
    <statements that handle the failure>
SHUT THE FUCK UP DONNY

YOU'RE ENTERING A WORLD OF PAIN <value>
```

A `try` has exactly one catch clause, and one `SHUT THE FUCK UP DONNY` closes the whole thing. There is no `finally`.

![Flowchart: the try body runs. If a runtime error occurs, the catch body runs with the message bound to its name. Otherwise the catch body is skipped. Execution then continues after the terminator.](images/fig-4-try-and-catch.svg)

*Figure 4. How `try` and `catch` run. Only Dudelang's own runtime errors take the yes branch.*

- The try body runs until a runtime error is raised. The rest of the body is skipped, and completed side effects stay.
- The catch body then runs with `<name>` bound to a **string**: the themed message **without** its location for a runtime error, or the display string of the value for a `throw`. `<name>` is a fresh, mutable variable in the catch body's scope.
- If nothing fails, the catch body does not run.
- The try body and the catch body each have their own scope. A name declared in the try body is gone afterwards.
- `YOU'RE ENTERING A WORLD OF PAIN <value>` raises a runtime error whose message is the display string of `<value>` (strings have no quotes, other values display as `print` would). It travels up through function calls until a catch takes it. With no catch, the program ends with that message, located at the start of the `throw` statement.
- Only Dudelang's own runtime errors can be caught. Syntax errors stop a program before it starts, and an exception from the host (a failing output stream, say) is never caught by the program.
- `OVER THE LINE`, `NEXT FRAME`, and `THROWING ROCKS TONIGHT` may be used inside a try or catch body and work as they would outside it.

```dudelang
NOTHING IS FUCKED HERE
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "start"
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 / 0
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "never"
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "after"
```

Output:

```output
start
Mark it zero! Division by zero—you're entering a world of pain.
after
```

A thrown value reaches the catch as its display string, whatever it was:

```dudelang
NOTHING IS FUCKED HERE
    YOU'RE ENTERING A WORLD OF PAIN [1, "two"]
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(err)
SHUT THE FUCK UP DONNY
NOTHING IS FUCKED HERE
    YOU'RE ENTERING A WORLD OF PAIN 42
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT err PLUS 1
SHUT THE FUCK UP DONNY
```

Output:

```output
[1, "two"]
10
421
```

An error thrown deep inside a function reaches the nearest catch around the call:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU risky(n)
    AM I WRONG THAT n < 0
        YOU'RE ENTERING A WORLD OF PAIN "negative: " PLUS n
    SHUT THE FUCK UP DONNY
    THROWING ROCKS TONIGHT n
SHUT THE FUCK UP DONNY
NOTHING IS FUCKED HERE
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT risky(1)
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT risky(-5)
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS problem
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Caught: " PLUS problem
SHUT THE FUCK UP DONNY
```

Output:

```output
1
Caught: negative: -5
```

Try blocks nest. An error raised inside a catch body goes to the next catch out:

```dudelang
NOTHING IS FUCKED HERE
    NOTHING IS FUCKED HERE
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT missing
    THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS inner
        YOU'RE ENTERING A WORLD OF PAIN "again"
    SHUT THE FUCK UP DONNY
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS outer
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT outer
SHUT THE FUCK UP DONNY
```

Output:

```output
again
```

The catch variable and anything declared in the try body are local to their bodies:

```dudelang
NOTHING IS FUCKED HERE
    THIS WAS A VALUED inside IT REALLY TIED THE ROOM TOGETHER AS 1
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT inside
```

Error:

```error
6:41: Were you listening to the Dude's story, Donny? 'inside' has no frame of reference.
```

Errors from the call-depth guard can be caught, and the program keeps running afterwards, with every call available again:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU forever(n)
    THROWING ROCKS TONIGHT forever(n PLUS 1)
SHUT THE FUCK UP DONNY
NOTHING IS FUCKED HERE
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT forever(0)
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Still running"
```

Output:

```output
Nothing is fucked?! Maximum recursion depth (512) exceeded.
Still running
```

Loop control and returns pass straight through a try block:

```dudelang
THIS IS WHAT HAPPENS WHEN YOU first(values)
    FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER v IN values
        NOTHING IS FUCKED HERE
            THROWING ROCKS TONIGHT v
        THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
        SHUT THE FUCK UP DONNY
    SHUT THE FUCK UP DONNY
SHUT THE FUCK UP DONNY
KEEP ROLLING WHILE FAR OUT
    NOTHING IS FUCKED HERE
        OVER THE LINE
    THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
    SHUT THE FUCK UP DONNY
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT first([10, 20])
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Out of the loop"
```

Output:

```output
10
Out of the loop
```

## 14. Complete example programs

### 14.1 Bowling score summary

This example computes the sum and average of a list of practice-roll pin counts. It is a simple statistics program, not a complete ten-pin scoring implementation (no strike or spare bonuses).

```dudelang
THIS STORY I'M ABOUT TO UNFOLD

THIS IS WHAT HAPPENS WHEN YOU summarize(rolls)
    THIS WAS A VALUED total IT REALLY TIED THE ROOM TOGETHER AS 0
    FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER roll IN rolls
        THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES roll >= 0 AND ALSO DUDE roll <= 10
        NEW SHIT HAS COME TO LIGHT FOR total IT'S total PLUS roll
    SHUT THE FUCK UP DONNY

    AM I WRONG THAT STRANDS(rolls) IS 0
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "No rolls."
        FUCK IT, LET'S GO BOWLING
    SHUT THE FUCK UP DONNY

    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Rolls: " PLUS STRANDS(rolls)
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Total pins: " PLUS total
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Average: " PLUS (total / STRANDS(rolls))
SHUT THE FUCK UP DONNY

IT'S YOUR ROLL summarize([10, 7, 3, 8])

WELP, THAT ABOUT DOES HER
```

Expected output:

```output
Rolls: 4
Total pins: 28
Average: 7
```

### 14.2 Dudelang FizzBuzz

A loop combines multiple conditions and remainder arithmetic in this language adaptation of FizzBuzz.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU fizzbuzz(limit)
    THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 1

    KEEP ROLLING WHILE n <= limit
        AM I WRONG THAT n MODULO 15 IS 0
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT "THE DUDE ABIDES"
        HAS IT EVER OCCURRED TO YOU MAN THAT n MODULO 3 IS 0
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT "DUDE"
        HAS IT EVER OCCURRED TO YOU MAN THAT n MODULO 5 IS 0
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT "ABIDES"
        ALL RIGHT, PLAN B
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT n
        SHUT THE FUCK UP DONNY

        NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
    SHUT THE FUCK UP DONNY
SHUT THE FUCK UP DONNY

IT'S YOUR ROLL fizzbuzz(15)
```

Expected output:

```output
1
2
DUDE
4
ABIDES
DUDE
7
8
DUDE
ABIDES
11
DUDE
13
14
THE DUDE ABIDES
```

The order matters: check divisibility by 15 first, before checking by 3 or 5 individually.

### 14.3 Filter a list

Build a new list of values greater than or equal to a threshold without modifying the source.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU selectAtLeast(values, threshold)
    THIS WAS A VALUED selected IT REALLY TIED THE ROOM TOGETHER AS []
    FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER value IN values
        AM I WRONG THAT value >= threshold
            SLIP value UNDER MY DOOR selected
        SHUT THE FUCK UP DONNY
    SHUT THE FUCK UP DONNY
    THROWING ROCKS TONIGHT selected
SHUT THE FUCK UP DONNY

THIS WAS A VALUED scores IT REALLY TIED THE ROOM TOGETHER AS [2, 10, 5, 8]
THIS WAS A VALUED high IT REALLY TIED THE ROOM TOGETHER AS selectAtLeast(scores, 7)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT high
I'LL TELL YOU WHAT I'M BLATHERING ABOUT scores
```

Expected output:

```output
[10, 8]
[2, 10, 5, 8]
```

This is a shallow selection: if the selected elements are mutable nested lists, their references would be shared.

### 14.4 Find an element safely

A function returns the index of the first matching element, or `NOSSING` if no such element exists.

```dudelang
THIS IS WHAT HAPPENS WHEN YOU findIndex(values, target)
    THIS WAS A VALUED i IT REALLY TIED THE ROOM TOGETHER AS 0
    KEEP ROLLING WHILE i < STRANDS(values)
        AM I WRONG THAT values[i] IS target
            THROWING ROCKS TONIGHT i
        SHUT THE FUCK UP DONNY
        NEW SHIT HAS COME TO LIGHT FOR i IT'S i PLUS 1
    SHUT THE FUCK UP DONNY
    FUCK IT, LET'S GO BOWLING
SHUT THE FUCK UP DONNY

THIS WAS A VALUED names IT REALLY TIED THE ROOM TOGETHER AS ["Dude", "Maude", "Walter"]
THIS WAS A VALUED found IT REALLY TIED THE ROOM TOGETHER AS findIndex(names, "Dude")
AM I WRONG THAT found IS NOT NOSSING
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT names[found]
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT findIndex(names, "Donny")
```

Expected output:

```output
Dude
NOSSING
```

> [!TIP]
> Check explicitly against `NOSSING` rather than testing the truthiness of a returned index. Zero is a valid index but is falsy.

### 14.5 Exercises

1. Change the bowling summary to report the highest roll. Handle an empty list explicitly.
2. Write a function that counts the occurrences of a particular value in a list. Use structural equality.
3. Build a new list containing only the even numbers in an input list using `MODULO`.
4. Create two counters using a closure; verify incrementing one does not change the other.
5. Modify the FizzBuzz example to accept a starting number and an ending number.

Test one change at a time and compare actual output with your expected result.

### 14.6 The sample programs

The `examples/` folder holds four larger programs. The test suite runs each one and checks its exact output.

| Program | What it shows |
| --- | --- |
| `examples/hello.dude` | Constants, variables, concatenation, and the program bookends |
| `examples/fizzbuzz.dude` | Loops, remainders, and an if-chain |
| `examples/bowling_score.dude` | Functions, recursion, lists, `SLIP`, and asserts: scores ten-pin games with strikes and spares |
| `examples/nihilists_try_catch.dude` | `try`/`catch`, `throw`, and every kind of runtime error, including runaway recursion |

Run one with:

```sh
dotnet run --project src/Dudelang.Cli -- run examples/fizzbuzz.dude
```

## 15. Embedding and debugging Dudelang

This section is for developers who run Dudelang from C#. The command line ([section 17](#17-command-line-and-repl)) is itself a host built from these parts.

### 15.1 Run source from C#

`DudeRunner` is the way to run source. It parses the text and, if there are no syntax errors, runs it, on a thread with a 64 MB stack so that the call limit holds whatever thread the caller is on. Sources run by the same runner share one global scope, like the lines of a REPL session. Reference `src/Dudelang.Core/Dudelang.Core.csproj` from your project.

```csharp
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Runtime;

var runner = new DudeRunner(new InterpreterOptions
{
    Output = Console.Out,
    Input = Console.In,
});

try
{
    var parsed = runner.Run("I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 PLUS 3");
    if (!parsed.Succeeded)
    {
        // Nothing ran. Every syntax error is in parsed.Errors.
        foreach (var error in parsed.Errors)
        {
            Console.Error.WriteLine($"{error.Span?.Line}:{error.Span?.Column}: {error.Message}");
        }
    }
}
catch (DudeRuntimeException e)
{
    // The program failed while running. e.Error has the message and, usually, a location.
    Console.Error.WriteLine(e.Error.Message);
}
```

Running this prints `5`. A syntax error is never thrown: it comes back in `ParseResult.Errors`, and nothing runs. A runtime error that the program does not catch is thrown as `DudeRuntimeException`. Any other exception, such as a failing output stream, reaches the caller unchanged.

### 15.2 Public API overview

| API | Purpose |
| --- | --- |
| `new DudeRunner(InterpreterOptions)` | Creates a session that parses and runs source on a large-stack thread |
| `DudeRunner.Run(string)` | Parses and runs source; returns the `ParseResult` |
| `DudeRunner.OnLargeStack<T>(Func<T>)` | Runs other work, such as dumping tokens, on the same kind of thread |
| `Lexer.Tokenize(string)` | Tokens, lexical diagnostics, incomplete-input signal |
| `Parser.Parse(string)` or `Parser.Parse(LexResult)` | Produces a validated program or diagnostics. Each takes an optional maximum nesting depth, which defaults to 256 |
| `ParseResult.Succeeded` | True when `Program` is available |
| `ParseResult.Errors`, `IsIncomplete` | Diagnostic collection and unfinished-input classification |
| `AstPrinter.Print(DudeProgram)` | Canonical syntax-tree representation |
| `new Interpreter(InterpreterOptions)` and `Interpreter.Run(DudeProgram)` | Runs an already parsed program, on the caller's own thread |
| `DudeRuntimeException.Error` | Runtime message and optional source location |

`InterpreterOptions` requires `Output` (a `TextWriter`) and `Input` (a `TextReader`). Optional properties are `Random` (default `Random.Shared`), `Sleep` (default `Thread.Sleep`), `MaxCallDepth` (default 512), and `MaxParseDepth` (default 256). A reused runner or interpreter preserves its global scope and completed side effects across calls. Create a new one for independent programs.

For deterministic and nonblocking tests, supply a seeded random generator and a no-op or recording sleep callback. A `StringReader` provides test input and a `StringWriter` captures output. Set the writer's `NewLine` to `"\n"` for the same output on every platform.

### 15.3 Inspect tokens and syntax trees

A token contains its `Type`, original `Text`, `Span`, and an optional number or string value for literals. The token list always ends with an end-of-input token. Use lexing to inspect phrase recognition and parsing to inspect how expressions group. (The command line does both for you: `--tokens` and `--ast`, [section 17.4](#174-tokens-and-syntax-trees).)

```csharp
using Dudelang.Core.Lexing;
using Dudelang.Core.Parsing;

var source = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 PLUS 3 TIMES 4";
var lexed = Lexer.Tokenize(source);

foreach (var token in lexed.Tokens)
    Console.WriteLine($"{token.Type}: {token.Text}");

var parsed = Parser.Parse(lexed);
if (parsed.Succeeded)
    Console.WriteLine(AstPrinter.Print(parsed.Program));
```

The AST portion is:

```text
(program
  (print (+ 2 (* 3 4))))
```

The canonical AST uses symbols for operators, `#true`, `#false`, and `#null` for fixed values, and S-expression forms for statements and expressions. Bookends and redundant grouping parentheses disappear. The tree printer uses LF line endings and no trailing newline, independent of platform.

### 15.4 Troubleshooting execution through a host

1. Inspect `ParseResult.Errors` before assuming the program ran.
2. If syntax succeeded but output is missing, examine whether a condition skipped the statement or a function was declared but never called.
3. Catch `DudeRuntimeException` and display its error span; do not hide unexpected .NET failures.
4. Test with a fresh runner to exclude stale state.
5. Reduce the source to the smallest failing statement or function.
6. Inspect the AST to check precedence, function call syntax, and indexes.
7. Add reproducible regression tests in the repository if appropriate.

## 16. Limits and responsible execution

| Limit | Default | Scope and effect |
| --- | ---: | --- |
| `MaxCallDepth` | 512 | Active user-function and built-in calls; the next call fails (the host can change it with `InterpreterOptions.MaxCallDepth`) |
| `MaxParseDepth` | 256 | Nested groups, lists, arguments, indexes, prefix operators, and block bodies; excessive depth is a syntax error (the host can change it with `InterpreterOptions.MaxParseDepth`) |
| `MaxValueDepth` | 128 | List nesting when comparing or displaying; excessive depth raises runtime error |
| `MaxDisplayElements` | 10,000 | Total list elements emitted across nested lists in one display; excess is truncated with `...` |
| `MaxStringLength` | 1,000,000 | UTF-16 code units (what `STRANDS` counts) in a string made by `PLUS` or in the display string of a list; a longer one raises a runtime error |

The display limit does not alter stored lists. At exactly the limit a complete display is possible; when truncated, the output stops at the ellipsis without necessarily closing brackets. Shared nested lists and cycles have special handling to prevent excessive recursion. Display limits apply to printing, string concatenation, `WHITE_RUSSIAN`, and `throw`.

Left-associated chains of operators, calls, and indexes do not add parse nesting simply by their length. The parser, evaluator, and tree printer use iterative traversal for such chains.

Exactly 10,000 elements print in full. One more, and the text stops at 10,000 with `...`, though the list itself is untouched:

```dudelang
THIS WAS A VALUED big IT REALLY TIED THE ROOM TOGETHER AS []
THIS WAS A VALUED i IT REALLY TIED THE ROOM TOGETHER AS 0
KEEP ROLLING WHILE i DRAWS LESS WATER THAN 10000
    SLIP 0 UNDER MY DOOR big
    NEW SHIT HAS COME TO LIGHT FOR i IT'S i PLUS 1
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(WHITE_RUSSIAN(big))
SLIP 0 UNDER MY DOOR big
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(WHITE_RUSSIAN(big))
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(big)
```

Output:

```output
30000
30004
10001
```

A string can hold exactly 1,000,000 code units; making one longer with `PLUS`, or displaying a list whose text would be longer, raises `Nothing is fucked?! Maximum string length (1000000) exceeded.` The error points where the nesting-depth error would: at the `PLUS`, at the argument of `WHITE_RUSSIAN`, or at the value being printed or thrown. String literals in source are not limited. The string being built is left as it was, so a program can catch the error and carry on:

```dudelang
THIS WAS A VALUED s IT REALLY TIED THE ROOM TOGETHER AS "Dude"
NOTHING IS FUCKED HERE
    KEEP ROLLING WHILE FAR OUT
        NEW SHIT HAS COME TO LIGHT FOR s IT'S s PLUS s
    SHUT THE FUCK UP DONNY
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS e
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT e
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(s)
```

Output:

```output
Nothing is fucked?! Maximum string length (1000000) exceeded.
524288
```

Every other limit raises a themed error at its exact boundary, and the error can be caught. Exactly 512 active calls are allowed; the 513th fails. All counters return to their starting values after any error, so a `try`/`catch` or a REPL session can carry on.

> [!WARNING]
> Dudelang is not a security sandbox. There is no instruction count limit, execution timeout, maximum list size, or cancellation API in the current interpreter. `DudeRunner` and the command line run programs on a thread with a 64 MB stack, so the 512-call limit holds whatever thread the host is on. If the stack still runs low first, the program gets the nesting-depth error, which it can catch, instead of crashing the process. Do not treat the numeric limits as a guarantee of resource isolation.

When executing untrusted code, use an externally constrained process with appropriate memory, CPU, time and output limits. Restrict the host input and sleep behavior. A fresh interpreter is useful for independent sessions but is not a substitute for isolation.

## 17. Command line and REPL

The command line is the project `src/Dudelang.Cli`. There is no packaged executable yet, so from the repository root run it with `dotnet run --project src/Dudelang.Cli -- <arguments>`. This manual writes `dudelang` for that.

### 17.1 Commands

| Command | What it does |
| --- | --- |
| `dudelang run <file.dude>` | Run a program |
| `dudelang <file.dude>` | The same, without `run` |
| `dudelang --tokens <file.dude>` | Print the tokens of a file |
| `dudelang --ast <file.dude>` | Print the syntax tree of a file |
| `dudelang` | Start the interactive REPL |

A program's output goes to standard output and its input is read from standard input. On Windows, redirected input and output (a file or a pipe) are UTF-8, and a console window is written and read as Unicode, so the em-dash in some messages and any text a program prints show correctly whatever the console's code page. On macOS and Linux they use the terminal's encoding, which is normally UTF-8. Exactly one file must follow a command, and a file name may not start with `-`. Anything else prints the usage line to standard error:

```text
Usage: dudelang [run] <file.dude> | dudelang --tokens <file.dude> | dudelang --ast <file.dude> | dudelang
```

### 17.2 Exit codes

| Code | Meaning |
| --- | --- |
| `0` | The program ran, the dump succeeded, or the REPL session ended |
| `1` | A syntax error, or a runtime error that nothing caught (also `--tokens` on a file with lexical errors) |
| `2` | Wrong arguments, or a file that is missing or cannot be read |

### 17.3 Error output

Every diagnostic is written to standard error as `file:line:column: message`, or `file: message` when it has no location. A file with syntax errors reports all of them and runs nothing. A file that ends inside an unfinished block or comment is an error too. A runtime error ends the program, and whatever it printed before stays printed.

Given `bad.dude`:

```text
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "This will not print"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 IS 1 IS 1
```

`dudelang run bad.dude` prints nothing on standard output, writes this to standard error, and exits with 1:

```text
bad.dude:2:48: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Comparisons can't be chained)
```

A missing file prints `dudelang: can't find file 'nope.dude'` and exits with 2.

### 17.4 Tokens and syntax trees

`--tokens` prints one line per token: line, column, token type, and the text as written (with line breaks, carriage returns, and tabs shown as `\n`, `\r`, and `\t`). The last token is always `EndOfInput`. If the lexer found errors they follow on standard error. `--ast` prints the tree in the canonical form of [section 15.3](#153-inspect-tokens-and-syntax-trees), or the syntax errors.

For a file `small.dude` holding

```text
THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 2 PLUS 3
I'LL TELL YOU WHAT I'M BLATHERING ABOUT x
```

`dudelang --tokens small.dude` prints

```text
1:1  DeclareVariable  THIS WAS A VALUED
1:19  Identifier  x
1:21  VariableValue  IT REALLY TIED THE ROOM TOGETHER AS
1:57  NumberLiteral  2
1:59  Plus  PLUS
1:64  NumberLiteral  3
1:65  Newline  \n
2:1  Print  I'LL TELL YOU WHAT I'M BLATHERING ABOUT
2:41  Identifier  x
2:42  Newline  \n
3:1  EndOfInput  
```

and `dudelang --ast small.dude` prints

```text
(program
  (var x (+ 2 3))
  (print x))
```

### 17.5 The REPL

Running `dudelang` with no arguments starts a read-evaluate-print loop. It prompts with `> `, reads a line, and runs it as soon as it forms a complete program.

![Flowchart: show the prompt, read a line, then check in order for the quit phrase or .exit, for .cancel, and for a blank line with nothing pending. A remaining line joins the pending entry, which runs once it is complete. An incomplete entry waits for more lines.](images/fig-5-repl-flow.svg)

*Figure 5. How the REPL handles each line. Every path that does not end the session returns to the prompt.*

- **State persists.** Every entry shares one global scope and one input stream, so variables, constants, and functions carry over. Declaring a name from an earlier entry again is the usual redeclaration error.
- **Unfinished input waits.** An open block, bracket, or block comment is not an error yet: the prompt becomes `... > ` until the entry is complete. Keywords inside strings and comments do not count.
- **Errors do not end the session.** A syntax or runtime error is written to standard error as `<repl>:line:column: message`, the entry is dropped, and the prompt returns. Side effects that finished before a runtime error stay. A mistake made while a block, bracket, or block comment is still open is reported on its own, without an error for the missing `SHUT THE FUCK UP DONNY`, closing bracket, or `V.I. LENIN`, because you hadn't finished typing.
- **A program that reads input reads the next line you type.**
- **Blank lines** between entries are ignored.

| Input | Behavior |
| --- | --- |
| `.exit` | Ends the session |
| `WELP, THAT ABOUT DOES HER` | Ends the session, in any spelling the language accepts for the phrase (any case, with or without the comma, any spaces or tabs, a trailing comment), when nothing else is on the line. It also ends the session in the middle of an unfinished entry |
| `.cancel` | Discards an unfinished entry; existing state stays |
| End of input (Ctrl+D, or Ctrl+Z on Windows) | Ends the session. An entry still unfinished is reported as an error, as at the end of a file |

The session always exits with 0. A short session, as it appears in a terminal (each line after a prompt is what was typed):

```text
> THIS WAS A VALUED score IT REALLY TIED THE ROOM TOGETHER AS 7
> AM I WRONG THAT score IS 7
... >     I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Strike!"
... > SHUT THE FUCK UP DONNY
Strike!
> I'LL TELL YOU WHAT I'M BLATHERING ABOUT score TIMES 2
14
> I'LL TELL YOU WHAT I'M BLATHERING ABOUT missing
<repl>:1:41: Were you listening to the Dude's story, Donny? 'missing' has no frame of reference.
> AM I WRONG THAT FAR OUT
... > .cancel
> I'LL TELL YOU WHAT I'M BLATHERING ABOUT score
7
> .exit
```

Here the `AM I WRONG THAT FAR OUT` entry is thrown away by `.cancel`, so it never runs, and `score` is still 7 afterwards.

## 18. Language quick reference

Syntax templates use angle brackets for placeholders, which you must replace (do not type the angle brackets themselves). All block-opening phrases require a corresponding terminator.

| Purpose | Canonical syntax |
| --- | --- |
| Begin program | `THIS STORY I'M ABOUT TO UNFOLD` |
| End program | `WELP, THAT ABOUT DOES HER` |
| Line comment | `DONNY: <comment>` |
| Block comment | `I AM THE WALRUS ... V.I. LENIN` |
| Variable | `THIS WAS A VALUED <name> IT REALLY TIED THE ROOM TOGETHER AS <value>` |
| Constant | `DRAWING A LINE IN THE SAND FOR <name> AS <value>` |
| Reassign | `NEW SHIT HAS COME TO LIGHT FOR <name> IT'S <value>` |
| Replace list item | `NEW SHIT HAS COME TO LIGHT FOR <name>[<index>] IT'S <value>` |
| Append | `SLIP <value> UNDER MY DOOR <name>` |
| Print | `I'LL TELL YOU WHAT I'M BLATHERING ABOUT <value>` |
| Read line | `WHERE'S THE FUCKING MONEY LEBOWSKI` |
| If | `AM I WRONG THAT <condition>` |
| Else-if | `HAS IT EVER OCCURRED TO YOU MAN THAT <condition>` |
| Else | `ALL RIGHT, PLAN B` |
| While | `KEEP ROLLING WHILE <condition>` |
| For-each | `FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER <name> IN <collection>` |
| Break | `OVER THE LINE` |
| Continue | `NEXT FRAME` |
| Define function | `THIS IS WHAT HAPPENS WHEN YOU <name>(<parameters>)` |
| Call | `<callee>(<arguments>)` or `IT'S YOUR ROLL <callee>(<arguments>)` |
| Return value | `THROWING ROCKS TONIGHT <value>` |
| Return null | `FUCK IT, LET'S GO BOWLING` |
| Assert | `THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES <condition>` |
| End block | `SHUT THE FUCK UP DONNY` |
| True, false, null | `FAR OUT`, `BUMMER`, `NOSSING` |
| List | `[<values>]` or `OUR MOST MODESTLY PRICED RECEPTACLE [<values>]` |
| Try | `NOTHING IS FUCKED HERE` |
| Catch | `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <name>` |
| Throw | `YOU'RE ENTERING A WORLD OF PAIN <value>` |

The complete operator aliases and their precedence are in [section 6](#6-expressions-and-operators). The reserved single words are `AS`, `BUMMER`, `IN`, `IS`, `MINUS`, `MODULO`, `NOSSING`, `NOT`, `PLUS`, `SLIP`, and `TIMES` ([section 3.5](#35-reserved-words)). Multi-word phrases are recognized as units; individual component words are not reserved.

## 19. Syntax grammar

The following EBNF summarizes the implemented parser's accepted syntax. Quoted keyword phrases represent single tokens; their case, spaces, apostrophes and optional internal commas follow section 3. Braces in EBNF mean repetition, square brackets mean optionality, and terminals in quotes are literal characters or phrases. `NL` represents a statement-ending newline and `EOF` is the end of input. Blank lines/comments are processed by the lexer. An end-of-input may terminate the final statement without a newline.

```ebnf
program        = [ start, NL ], { statement, NL },
                 [ statement | end, [ NL ] ], EOF
               | start, EOF ;
start          = "THIS STORY I'M ABOUT TO UNFOLD" ;
end            = "WELP, THAT ABOUT DOES HER" ;
block          = NL, { statement, NL } ;
close          = "SHUT THE FUCK UP DONNY" ;

statement      = varDecl | constDecl | assignment | print
               | ifStmt | whileStmt | forEach | funcDecl
               | returnStmt | tryStmt | throwStmt | assertStmt
               | appendStmt | "OVER THE LINE" | "NEXT FRAME"
               | callStmt ;
varDecl        = "THIS WAS A VALUED", IDENT,
                 "IT REALLY TIED THE ROOM TOGETHER AS", expression ;
constDecl      = "DRAWING A LINE IN THE SAND FOR", IDENT, "AS", expression ;
assignment     = "NEW SHIT HAS COME TO LIGHT FOR", IDENT, [ index ],
                 ( "IT'S", expression | prefixedExpression ) ;
print          = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT", expression ;
ifStmt         = "AM I WRONG THAT", expression, block,
                 { "HAS IT EVER OCCURRED TO YOU MAN THAT", expression, block },
                 [ "ALL RIGHT, PLAN B", block ], close ;
whileStmt      = "KEEP ROLLING WHILE", expression, block, close ;
forEach        = "FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER",
                 IDENT, "IN", expression, block, close ;
funcDecl       = "THIS IS WHAT HAPPENS WHEN YOU", IDENT, parameters,
                 block, close ;
parameters     = "(", [ IDENT, { ",", IDENT }, [ "," ] ], ")" ;
returnStmt     = "THROWING ROCKS TONIGHT", expression
               | "FUCK IT, LET'S GO BOWLING" ;
tryStmt        = "NOTHING IS FUCKED HERE", block,
                 "THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS",
                 IDENT, block, close ;
throwStmt      = "YOU'RE ENTERING A WORLD OF PAIN", expression ;
assertStmt     = "THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES", expression ;
appendStmt     = "SLIP", expression, "UNDER MY DOOR", IDENT ;
callStmt       = postfix ;

expression     = logicalOr ;
logicalOr      = logicalAnd, { ( "OR MAYBE" | "||" ), logicalAnd } ;
logicalAnd     = logicalNot, { ( "AND ALSO DUDE" | "&&" ), logicalNot } ;
logicalNot     = ( "NOT" | "!" ), logicalNot | equality ;
equality       = comparison, [ ( "IS" | "==" | "IS NOT" | "!=" ), comparison ] ;
comparison     = additive, [ compareOp, additive ] ;
compareOp      = "DRAWS MORE WATER THAN" | ">"
               | "DRAWS LESS WATER THAN" | "<"
               | "AT LEAST DRAWS AS MUCH WATER AS" | ">="
               | "AT MOST DRAWS AS MUCH WATER AS" | "<=" ;
additive       = multiplicative, { ( "PLUS" | "+" | "MINUS" | "-" ), multiplicative } ;
multiplicative = unary, { ( "TIMES" | "*" | "DIVIDED BY" | "/"
                         | "MODULO" | "%" ), unary } ;
unary          = ( "MINUS" | "-" ), unary | postfix ;
postfix        = primary, { arguments | index } ;
arguments      = "(", [ expression, { ",", expression }, [ "," ] ], ")" ;
index          = "[", expression, "]" ;
primary        = NUMBER | STRING | IDENT | "FAR OUT" | "BUMMER" | "NOSSING"
               | "(", expression, ")" | list
               | "WHERE'S THE FUCKING MONEY LEBOWSKI" | prefixedCall ;
list           = [ "OUR MOST MODESTLY PRICED RECEPTACLE" ],
                 "[", [ expression, { ",", expression }, [ "," ] ], "]" ;
prefixedCall   = "IT'S YOUR ROLL", ( IDENT | "(", expression, ")" ), arguments ;
```

Additional grammar constraints:

- `prefixedExpression` is a full `expression` whose first token is `IT'S YOUR ROLL`; this models the merged reassignment separator. It can include further postfix and binary operators.
- Program bookends must occur on separate statement lines, at the beginning and end respectively; the start bookend may also be the entire program, and a final bookend may be followed by a newline.
- `callStmt` must have a call as its outermost AST node. Extra grouping parentheses are allowed.
- Break and continue must occur in a loop body belonging to the current function or top-level program; returns must occur within a function.
- Function parameters must have unique names.
- Only an identifier with at most one index may be assigned to; reads may have chained indexes.
- An equality or ordering level permits at most one comparison.
- Try requires exactly one catch clause.
- `IDENT`, `NUMBER`, and `STRING` are the lexical forms in sections 3 and 4.

For precise parser behavior and tests, consult `src/Dudelang.Core/Parsing/Parser.cs` and `src/Dudelang.Tests/ParserTests.cs`.

## 20. Troubleshooting and FAQ

| Symptom | Likely cause and remedy |
| --- | --- |
| `dudelang` with no arguments shows `> ` and waits | That is the REPL ([section 17](#17-command-line-and-repl)); type `.exit` to leave |
| A declaration cannot be parsed | Check the complete phrase and its initializer |
| A name apparently exists but is undefined | Verify exact capitalization and scope |
| `true` or `false` is undefined | Use `FAR OUT` or `BUMMER` |
| A numeric-looking string fails arithmetic | Convert with `BONES_OR_CLAMS` first |
| `1 + "2"` produces `12` | A string operand makes PLUS concatenate display strings |
| `list[-1]` fails | Negative indexing is not supported |
| A constant list changes | Constants protect bindings; list objects remain mutable |
| Loop keeps running forever | Update the condition or break; enforce host timeout externally |
| Appending during a for-each does not extend the loop | Iteration uses a shallow snapshot |
| Function is not callable | Check that the resolved name/index contains a callable value |
| A block is missing its closing phrase | Close the innermost incomplete block first |
| A string fails after pasting text | Check for unmatched quotes, unsupported escapes or actual source newlines |
| Emoji length is greater than expected | Length counts UTF-16 code units, not graphemes |
| A `try` block does not catch my error | Only Dudelang's own runtime errors are catchable; syntax errors stop the program before it runs |
| `Maximum string length (1000000) exceeded` | A string, or the display text of a list, grew past 1,000,000 code units, often by doubling in a loop ([section 16](#16-limits-and-responsible-execution)) |
| A repeated program reports redeclaration | Reusing a runner or interpreter preserves globals, as the REPL does; use a new one if desired |

### Is Dudelang statically typed?

No. Types belong to values at runtime, and mutable variables can hold different types over time.

### Can I use lowercase keywords?

Yes. Phrases are case-insensitive. Names (including built-ins) are case-sensitive.

### Does Dudelang have arrays, dictionaries, or objects?

It has mutable lists. Dictionaries, classes, user-defined object types, and array types distinct from lists are not available at this baseline.

### Can it run operating-system commands or import another script?

There are no built-in file, network, shell, or import operations. The host controls available input and output. The absence of these features does not make untrusted scripts safe to execute directly.

### How can I copy a list?

Create a new empty list and append each element of the original in a for-each loop. That produces a shallow copy; nested list elements remain shared. A deep copy requires a custom strategy that accounts for cycles and nesting.

### Can I use symbols instead of the themed phrases?

For operators, yes: `+`, `-`, `*`, `/`, `%`, `==`, `!=`, `<`, `>`, `<=`, `>=`, `!`, `&&`, `||`. Statements still require their Dudelang phrases.

### Will a runtime error roll back variables?

No. Statements, input consumption, output, and mutations completed before the error remain, including in a reused interpreter.

## 21. Sources and maintenance

This manual describes the repository after Step 10B of the implementation plan, the review that closed release 0.1.0.0. Paths below are relative to the repository root. Source implementation and tests take precedence when describing current behavior; the approved plan records the decisions behind it.

| Repository source | Coverage |
| --- | --- |
| `README.md`, `docs/CHANGELOG.md`, `docs/rn/rn0.1.0.0.md` | Version, build, implementation status, decisions |
| `docs/dev/Implementation-Plan-Updated.md` | Approved grammar, semantics, CLI and REPL design |
| `docs/dev/Implementation-Steps.md` | Implementation stages and outstanding work |
| `global.json`, `src/Directory.Build.props`, `.github/workflows/ci.yml` | SDK, compiler settings, CI platform matrix |
| `src/Dudelang.Core/Lexing/PhraseTable.cs`, `Lexer.cs` | Keywords, aliases, literals, comments and tokenization |
| `src/Dudelang.Core/Parsing/Parser.cs`, `Stmt.cs`, `Expr.cs`, `AstPrinter.cs` | Syntax, grammar, tree representation |
| `src/Dudelang.Core/Runtime/Interpreter.cs`, `DudeEnvironment.cs`, `DudeRunner.cs` | Execution, scope, calls, evaluations, the large-stack runner |
| `src/Dudelang.Core/Runtime/DudeValue.cs` | Value types, display, truthiness, equality |
| `src/Dudelang.Core/Runtime/BuiltIns.cs` | Standard library |
| `src/Dudelang.Core/Runtime/DudeLimits.cs`, `InterpreterOptions.cs` | Limits and host configuration |
| `src/Dudelang.Core/Diagnostics/Messages.cs`, `SourceSpan.cs`, `DudeException.cs` | Diagnostics |
| `src/Dudelang.Cli/CliApp.cs`, `Repl.cs`, `Program.cs` | Command line and REPL |
| `examples/*.dude` | The four sample programs |
| `docs/man/images/*.svg` | The five figures. They are drawings of the behavior described in the text, reviewed by hand rather than by tests |
| `docs/dev/Implementation-Plan-Updated.md` | Also the source for the grammar and the message templates |
| `src/Dudelang.Tests/` | Tested behavior and boundary cases |

### How this manual is kept honest

`src/Dudelang.Tests/LanguageReferenceTests.cs` reads this file and fails the build when it drifts from the language:

- Every `dudelang` code block runs. It must be followed by up to three blocks, in this order: `input` (the lines the program reads), `output` (what it prints), and `error` (the diagnostics, one `line:column: message` per line). At least one must follow. Anything printed before a runtime error belongs in `output`.
- Every message template in `Messages.cs` must appear here word for word.
- Every keyword phrase in the phrase table must appear here in its canonical spelling, and every token kind and every operator, in both its phrase and its symbol spelling, must be used by a runnable snippet.
- The reserved-words table in [section 3.5](#35-reserved-words) must list exactly the single-word keywords.
- The limits table, the usage line, the exit-code table, the REPL session, the `--tokens` and `--ast` output, and the AST example must match what the code produces.
- Every link to a heading in this file must point at a heading that exists.

### Maintenance checklist

- When the language changes, change the snippet and its `output` or `error` block in the same commit. Run `dotnet test src/Dudelang.slnx`; the failure message names the line of the block.
- Keep the grammar, keyword and operator tables, and prose consistent with the source and tests. The tests cover snippets and templates, not the prose around them.
- Update the baseline at the top when reviewing a new revision.
- Do not describe a planned feature as implemented until its code and behavior have been verified.

### Verification of this edition

Every runnable snippet in this manual was run through `DudeRunner` by `LanguageReferenceTests`, and its output and errors matched the text exactly. The full repository test suite passed with the build reporting no warnings.

## Appendix A: Glossary

Each term is defined as this book uses it. The last column points to the section that explains it in full.

| Term | Meaning | Section |
|:-----|:--------|:--------|
| Argument | A value passed to a function or built-in inside parentheses | [11.1](#111-declare-call-and-return) |
| Abstract syntax tree (AST) | The tree the parser builds from tokens. The `--ast` option prints it | [15.3](#153-inspect-tokens-and-syntax-trees) |
| Block | The statements between an opening phrase and `SHUT THE FUCK UP DONNY` | [3.1](#31-files-and-statements) |
| Bookend | The optional opening and closing phrases of a program | [3.1](#31-files-and-statements) |
| Built-in | One of the five standard functions the interpreter provides | [12](#12-built-in-standard-library) |
| Canonical spelling | The uppercase form of a keyword phrase, used in messages and in this book | [3.2](#32-case-identifiers-and-phrases) |
| Closure | A function that keeps the variables of the scope where it was declared | [11.4](#114-first-class-functions-and-lexical-closures) |
| Constant | A name declared with `DRAWING A LINE IN THE SAND`. Its binding cannot change | [5.2](#52-constants) |
| Diagnostic | A message with a location, reported for a syntax or runtime error | [13.2](#132-understanding-locations) |
| Display string | The text that printing shows for a value | [7.1](#71-print) |
| Expression | Code that produces a value | [6](#6-expressions-and-operators) |
| Global scope | The scope of top-level declarations | [5.3](#53-lexical-scope-and-shadowing) |
| Host | The program that runs the interpreter and supplies its output, input, random numbers, and sleep | [15](#15-embedding-and-debugging-dudelang) |
| Identifier | A name for a variable, constant, or function | [3.2](#32-case-identifiers-and-phrases) |
| Index | A position in a list or string, counted from zero | [8.1](#81-create-and-read-lists) |
| Keyword phrase | One or more words that the lexer reads as one token | [3.2](#32-case-identifiers-and-phrases) |
| Lexer | The stage that turns source text into tokens | [2](#how-programs-execute) |
| Limit | A fixed bound, such as the call depth or the string length | [16](#16-limits-and-responsible-execution) |
| List | An ordered, mutable collection that can hold any values | [8.1](#81-create-and-read-lists) |
| Parser | The stage that checks syntax and builds the tree | [2](#how-programs-execute) |
| Reserved word | A single-word keyword that cannot be used as a name | [3.5](#35-reserved-words) |
| REPL | The interactive read-evaluate-print loop | [17.5](#175-the-repl) |
| Runtime error | An error raised while a valid program runs | [13.4](#134-runtime-errors) |
| Scope | The set of names visible at a point in the program | [5.3](#53-lexical-scope-and-shadowing) |
| Shadowing | A declaration that hides an outer name of the same spelling | [5.3](#53-lexical-scope-and-shadowing) |
| Snapshot | The copy of a list's slots that a for-each loop walks | [10.2](#102-for-each) |
| Statement | An instruction that acts but does not produce a value | [3.1](#31-files-and-statements) |
| Syntax error | An error found before the program runs | [13.3](#133-syntax-errors) |
| Terminator | The phrase `SHUT THE FUCK UP DONNY` that closes a block | [3.1](#31-files-and-statements) |
| Thrown value | The value of a `YOU'RE ENTERING A WORLD OF PAIN` statement, which reaches a catch as text | [13.6](#136-try-catch-and-throw) |
| Token | A piece of source text that the lexer has classified | [15.3](#153-inspect-tokens-and-syntax-trees) |
| Truthiness | Whether a value counts as true or false in a condition | [4.3](#43-booleans-null-and-truthiness) |
| UTF-16 code unit | The unit in which string length and indexes are counted | [4.2](#42-strings) |

## Appendix B: Idioms and style

This appendix collects habits that make Dudelang programs easier to read and less likely to fail. None of them is required. Each one follows from behavior described earlier in the book.

### B.1 Layout

- Indent the body of each block by four spaces, as the examples do. Indentation has no meaning to the language, but it shows the structure to the next reader.
- Close every block with `SHUT THE FUCK UP DONNY` on a line of its own. A comment after the terminator needs a space before `DONNY:` ([section 3.3](#33-comments)).
- Keep one statement on each line. Split a long list or argument list across lines, with a trailing comma on the last item.

### B.2 Names

- Choose names that say what the value is, such as `pins` or `frameNumber`.
- Identifiers are case-sensitive, so `Score` and `score` are two different names. Avoid pairs like that, because they are easy to confuse.
- Do not name a variable after a built-in unless you mean to shadow it ([section 12](#12-built-in-standard-library)).

### B.3 Values and checks

- Compare with `NOSSING` directly when a value may be missing. Zero is a valid index and a falsy value ([section 14.4](#144-find-an-element-safely)).
- Use constants for values that should not be reassigned. A constant list can still change, so copy it before you rely on it ([section 5.2](#52-constants)).
- Convert text that comes from input with `BONES_OR_CLAMS` inside a `try`/`catch`, so a bad line does not stop the program ([section 7.2](#72-read-input)).

### B.4 Control flow

- Return early with `THROWING ROCKS TONIGHT` instead of nesting the rest of the function inside an else branch (example B.1).
- Use `FOR EVERY` when you need each element and nothing else. Use `KEEP ROLLING WHILE` with a counter when you need a position or a more complicated stop condition.
- Use parentheses to make precedence visible, even where the table would not require them ([section 6.4](#64-operator-precedence)).
- Give every `KEEP ROLLING WHILE` loop an exit condition that it can reach ([section 10](#10-loops-and-iteration)).

### B.5 Errors

- Catch only the errors you expect. A catch body that hides everything makes bugs hard to find.
- Use an assertion to state a rule once, close to where it matters ([section 13.5](#135-assertions)).

**Example B.1: an early return**

```dudelang
THIS IS WHAT HAPPENS WHEN YOU describe(n)
    AM I WRONG THAT n DRAWS LESS WATER THAN 0
        THROWING ROCKS TONIGHT "negative"
    SHUT THE FUCK UP DONNY
    THROWING ROCKS TONIGHT "zero or more"
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT describe(-3)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT describe(4)
```

Output:

```output
negative
zero or more
```

**Example B.2: a fallback value**

```dudelang
THIS IS WHAT HAPPENS WHEN YOU parseOr(text, fallback)
    NOTHING IS FUCKED HERE
        THROWING ROCKS TONIGHT BONES_OR_CLAMS(text)
    THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS problem
        THROWING ROCKS TONIGHT fallback
    SHUT THE FUCK UP DONNY
SHUT THE FUCK UP DONNY
I'LL TELL YOU WHAT I'M BLATHERING ABOUT parseOr("42", 0)
I'LL TELL YOU WHAT I'M BLATHERING ABOUT parseOr("forty-two", 0)
```

Output:

```output
42
0
```

