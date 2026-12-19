# Dudelang Language Reference and User Manual

**Language version:** 0.1 (development release 0.1.0.0)  
**Implementation baseline:** Step 5B, repository commit `2108cf3`, December 19, 2026  
**Audience:** First-time programmers, experienced developers, and applications embedding Dudelang

> [!WARNING]
> Dudelang is pre-release software. Its core interpreter is functional, but the command-line runner, interactive console, and executable error-handling constructs are not yet implemented. This manual describes the inspected implementation, not a finished release.
>
> Dudelang intentionally uses strong language in its keywords and diagnostic messages.

## Contents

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
- [17. Planned CLI and REPL](#17-planned-cli-and-repl)
- [18. Language quick reference](#18-language-quick-reference)
- [19. Syntax grammar](#19-syntax-grammar)
- [20. Troubleshooting and FAQ](#20-troubleshooting-and-faq)
- [21. Sources and maintenance](#21-sources-and-maintenance)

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
| Try/catch, throw | Syntax supported; **execution not implemented** |
| Standalone `.dude` file execution, CLI flags, REPL | Planned |
| Imports, classes, static type checking, concurrency, bytecode VM | Outside the v0.1 scope |

> [!NOTE]
> Examples marked as Dudelang code are standalone, independently runnable **through the core interpreter** unless noted otherwise. Syntax templates and deliberately invalid examples use plain-text fences. Expected output excludes any host-generated diagnostic prefix.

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
| `src/Dudelang.Cli` | Future command-line interface; currently an empty entry point |
| `src/Dudelang.Tests` | xUnit v3 tests, including lexer, parser, value and interpreter tests |

> [!IMPORTANT]
> Running the current CLI does not execute a script: its entry point returns zero without processing arguments. Use the minimal C# host in [section 15](#15-embedding-and-debugging-dudelang) to execute the examples now.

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

The first and last phrases are optional program bookends; the comment is ignored. Each print evaluates its expression and writes one line. The host reads the text file and passes its contents to the parser, which validates the entire program before execution begins.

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

If lexing or parsing fails, the interpreter should not be called. If a runtime error occurs, execution stops at that point unless the host handles the exception. Completed side effects remain.

## 3. Source files and syntax

### 3.1 Files and statements

The planned file convention is `.dude`, encoded as UTF-8. A leading Unicode byte-order mark is ignored by the lexer. The core receives a .NET string, so decoding files is a responsibility of the host.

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

Examples of invalid names: `2player`, `player-score`, `café`, and a reserved single-word keyword such as `PLUS`.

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

Commas shown inside keyword phrases are optional. For instance, `ALL RIGHT, PLAN B`, `ALL RIGHT PLAN B`, and `ALL RIGHT,PLAN B` all match. Two commas at the same position are invalid. Commas separating arguments or list elements are **not** optional.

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

Equality works on any values without conversion. Different types are unequal; primitives compare by value, lists compare structurally (including nested contents), and functions/built-ins compare by reference. NaN is never equal, even to itself or within a list compared with itself. List equality handles cycles with a depth guard.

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

Expected output:

```output
Enter your name:
Enter your score:
Maude: 7
```

> [!CAUTION]
> The example checks for end of input but assumes the score is valid numeric text. `BONES_OR_CLAMS` raises an error for malformed input. In this implementation, a host must handle that error; Dudelang's own try/catch is not executable yet.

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

A call used as a standalone statement discards its return value. Parenthesizing an entire call does not change this rule. A bare expression such as `1 PLUS 2` or `f()[0]` is not allowed as a statement.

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

Writing the explicit separator followed by the prefixed call (`IT'S IT'S YOUR ROLL timesTen(1)`) also parses, but the merged form is more readable.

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

This example assumes a nonnegative whole-number input. Recursion must have a base case. The default maximum active call depth is 512, subject to the host's stack capacity.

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

## 12. Built-in standard library

All five built-ins are available from the start of an interpreter session. Their names are case-sensitive identifiers, so uppercase spelling matters. User code may shadow them in a nearer scope, but cannot reassign the original constant binding.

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
| Runtime error | While executing a valid tree | Stops execution; completed side effects remain |
| Host exception | Outside or underneath language evaluation | Host must handle appropriately; not a Dudelang language error |

The lexer and parser collect diagnostics rather than throwing for ordinary invalid source. The parser returns no program when there are syntax errors. It normally recovers at the next statement line and reports errors in source order; hard lexical errors take precedence over parser diagnostics. Nesting limits can stop parsing early.

An incomplete block, bracket, or block comment is distinguished from invalid input using `IsIncomplete` when no independent error exists. A missing closing quote is a syntax error, not a request for a multiline string.

### 13.2 Understanding locations

Dudelang diagnostics contain a message and, when available, a source span: line and column are one-based, length is a character count (UTF-16 units) that may be zero at end of input. The span tells you what to inspect even when it is not the precise source of the underlying logical mistake.

For example, this **invalid** program is intentionally provided for diagnosis:

```text
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "This will not print"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 IS 1 IS 1
```

Diagnostic message:

```text
Smokey, this is not 'Nam. This is Dudelang. There are rules. (Comparisons can't be chained)
```

The second `IS` is the reported token. Neither statement executes because parsing fails. In contrast, the next **runtime-error example** prints `First` before failing:

```text
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "First"
I'LL TELL YOU WHAT I'M BLATHERING ABOUT 10 / 0
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Never reached"
```

Runtime message:

```text
Mark it zero! Division by zero—you're entering a world of pain.
```

### 13.3 Syntax diagnostic reference

Most syntax errors use the general message `Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})`.

| Detail or problem | Location | Correction |
| --- | --- | --- |
| Unexpected character | Character | Remove unsupported punctuation or whitespace |
| Missing closing quote for this string | Opening quote | Close with an unescaped double quote on same line |
| Unknown escape | Backslash | Use one of the supported escapes |
| Missing V.I. LENIN | Comment opener | Close block comment |
| Missing closing bracket | Opening bracket | Supply matching bracket |
| Mismatched or unopened bracket | Closing bracket | Match bracket type and nesting |
| Number is too large | Literal | Use a finite representable number |
| Unexpected word right after a number | Word | Separate operands and phrases correctly |
| Expected value/name/statement/end of line | Found token | Check grammar and spelling |
| Comparisons can't be chained | Second same-level comparison | Combine separate comparisons with logical AND |
| Only a call can stand alone as a statement | First token | Print, assign, or otherwise consume an expression |
| Duplicate parameter | Repeated name | Give each parameter a unique name |
| Misplaced program bookend | Bookend | Move to first/last statement |
| Missing SHUT THE FUCK UP DONNY | Block opener | Close the block |
| Unexpected branch or closing phrase | Stray phrase | Supply a matching block opener |
| Nested deeper than 256 levels | Excessive nesting token | Break the expression or block into smaller parts |

Break/continue outside loops use the message beginning `You're not even bowling, Dude.`; a return outside a function begins `This is a very complicated case, Maude.`

Where multiple blocks remain open, the parser reports the innermost missing terminator at that point. Repair that block and parse again. Keyword phrases in diagnostics use their canonical spellings, regardless of capitalization or symbols actually written.

### 13.4 Runtime diagnostic reference

| Failure | Message opening | Location / suggested fix |
| --- | --- | --- |
| Undefined name | Were you listening to the Dude's story, Donny? | Name; declare it and match case |
| Duplicate declaration | That's just, like, your opinion, man. | Name; reassign existing variable or choose another name |
| Reassignment of constant | Across this line you do not cross, Dude! | Name; declare a mutable variable if replacement is needed |
| Division or modulo by zero | Mark it zero! | Operator; ensure nonzero divisor |
| Wrong operand or argument type | Obviously you're not a golfer. | Operator, argument, target or index; use correct types |
| Out-of-bounds index | Over the line, Smokey! | Index; use whole number between zero and length minus one |
| Wrong argument count | What in God's holy name are you blathering about? | Start of call; match function signature |
| Non-callable value | Forget it, Donny. You're out of your element | Start of call; check that value is a function or built-in |
| Failed assertion | Has the whole world gone crazy? | Statement start; repair condition or underlying data |
| Call depth guard | Nothing is fucked?! Maximum recursion depth | Start of call; add base case or reduce recursion |
| Value nesting guard | Nothing is fucked?! Maximum nesting depth | Operation or value; flatten nested lists |

A type mismatch provides a specific detail, for example:

```text
Obviously you're not a golfer. 'TIMES' needs two numbers, but got a string and a number.
Obviously you're not a golfer. An index must be a whole number, but got 1.5.
Obviously you're not a golfer. 'BONES_OR_CLAMS' can't read "1e3" as a number.
```

Type names in these diagnostics are `a number`, `a string`, `a Boolean`, `NOSSING`, `a list`, `a function`, or `a built-in`. Arithmetic and comparison errors name the themed operator even if a symbol was used. Calls and index expressions are located at their first token; a nested binary expression is typically located at its operator. Argument-count errors identify the function's declared name, even when called through an alias.

### 13.5 Assertions

Assertions are implemented and validate an expected condition at runtime. A truthy condition does nothing; a falsy one raises `DudeRuntimeException` with the assertion-failed message.

```dudelang
THIS WAS A VALUED roll IT REALLY TIED THE ROOM TOGETHER AS 7
THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES roll >= 0 AND ALSO DUDE roll <= 10
I'LL TELL YOU WHAT I'M BLATHERING ABOUT "Valid roll"
```

Expected output:

```output
Valid roll
```

To test failure, try the following deliberately failing statement:

```text
THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES BUMMER
```

Message:

```text
Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.
```

### 13.6 Try/catch and throw — planned runtime behavior

> [!WARNING]
> The following syntax parses, but executing a try or throw node at the documented baseline throws a .NET `NotSupportedException`. Do not wrap working code in a try block expecting it to execute. Step 5C is intended to implement these constructs.

Planned syntax (not runnable today):

```text
NOTHING IS FUCKED HERE
    YOU'RE ENTERING A WORLD OF PAIN "Invalid score"
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
SHUT THE FUCK UP DONNY
```

The approved plan specifies one required catch clause. The catch variable will be a string containing the error message without location, or the display string of an explicitly thrown value. A new scope will be created for each body. Only Dudelang runtime errors are intended to be catchable; syntax errors prevent execution altogether and unexpected .NET exceptions are not intended to be caught by the language. There is no planned `finally` clause in v0.1.

Until Step 5C, the C# embedding host can catch `DudeRuntimeException` itself.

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

## 15. Embedding and debugging Dudelang

This section is for developers familiar with C# who want to execute Dudelang before the CLI is available.

### 15.1 Create a minimal temporary host

The following is an illustrative host using public APIs from the current repository, not an official Dudelang CLI. From a terminal at the repository root (macOS/Linux shell), the commands create a temporary project outside the repository. Replace the working directory with your checkout before running them.

```sh
REPO="$(pwd)"
HOST="$(mktemp -d)"
dotnet new console --framework net11.0 --output "$HOST"
dotnet add "$HOST" reference "$REPO/src/Dudelang.Core/Dudelang.Core.csproj"
```

Replace the generated temporary `Program.cs` with:

```csharp
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: host <file.dude>");
    return 2;
}

var file = args[0];
if (!File.Exists(file))
{
    Console.Error.WriteLine($"File not found: {file}");
    return 2;
}

var parsed = Parser.Parse(File.ReadAllText(file));
if (!parsed.Succeeded)
{
    foreach (var error in parsed.Errors)
        Report(error);

    return 1;
}

var interpreter = new Interpreter(new InterpreterOptions
{
    Input = Console.In,
    Output = Console.Out,
});

try
{
    interpreter.Run(parsed.Program);
    return 0;
}
catch (DudeRuntimeException error)
{
    Report(error.Error);
    return 1;
}
catch (NotSupportedException error)
{
    Console.Error.WriteLine($"Feature not implemented: {error.Message}");
    return 1;
}

void Report(DudeError error)
{
    var prefix = error.Span is { } span
        ? $"{file}:{span.Line}:{span.Column}"
        : file;
    Console.Error.WriteLine($"{prefix}: {error.Message}");
}
```

Save the first example from section 2 to `hello.dude` in your temporary host directory. From the same shell, run:

```sh
dotnet run --project "$HOST" -- "$HOST/hello.dude"
```

You should see `Hello, world!` and `5` on separate lines. This host uses its own exit codes and diagnostic formatting. It deliberately does not implement a REPL, package scripts, sandbox, advanced stack management, or all planned CLI options. Unexpected I/O and host exceptions are not handled by this minimal example.

On Windows, create a temporary console project targeting `net11.0`, reference the same Core project using its absolute path, and run `dotnet run --project <host-directory> -- <file.dude>` using your shell's path syntax.

### 15.2 Public API overview

| API | Purpose |
| --- | --- |
| `Lexer.Tokenize(string)` | Tokens, lexical diagnostics, incomplete-input signal |
| `Parser.Parse(string)` or `Parser.Parse(LexResult)` | Produces a validated program or diagnostics |
| `ParseResult.Succeeded` | True when `Program` is available |
| `ParseResult.Errors`, `IsIncomplete` | Diagnostic collection and unfinished-input classification |
| `AstPrinter.Print(DudeProgram)` | Canonical syntax-tree representation |
| `new Interpreter(InterpreterOptions)` | Creates an execution session |
| `Interpreter.Run(DudeProgram)` | Runs a parsed program in the session |
| `DudeRuntimeException.Error` | Runtime message and optional source location |

`InterpreterOptions` requires `Output` (a `TextWriter`) and `Input` (a `TextReader`); optional properties are `Random` (default `Random.Shared`), `Sleep` (default `Thread.Sleep`) and `MaxCallDepth` (default 512). A reused interpreter preserves its global scope and completed side effects across calls. Create a new interpreter for independent programs.

For deterministic and nonblocking tests, supply a seeded random generator and a no-op or recording sleep callback. A `StringReader` provides test input and a `StringWriter` captures output.

### 15.3 Inspect tokens and syntax trees

A token contains its `Type`, original `Text`, `Span`, and an optional number or string value for literals. The token list always ends with an end-of-input token. Use lexing to inspect phrase recognition and parsing to inspect how expressions group.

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

1. Inspect `ParseResult.Errors` before calling the interpreter.
2. If syntax succeeded but output is missing, examine whether a condition skipped the statement or a function was declared but never called.
3. Catch `DudeRuntimeException` and display its error span; do not hide unexpected .NET failures.
4. Test with a fresh interpreter to exclude stale state.
5. Reduce the source to the smallest failing statement or function.
6. Inspect the AST to check precedence, function call syntax, and indexes.
7. Add reproducible regression tests in the repository if appropriate.

## 16. Limits and responsible execution

| Limit | Default | Scope and effect |
| --- | ---: | --- |
| `MaxCallDepth` | 512 | Active user-function and built-in calls; the next call fails |
| `MaxParseDepth` | 256 | Nested groups, lists, arguments, indexes, prefix operators, and block bodies; excessive depth is a syntax error |
| `MaxValueDepth` | 128 | List nesting when comparing or displaying; excessive depth raises runtime error |
| `MaxDisplayElements` | 10,000 | Total list elements emitted across nested lists in one display; excess is truncated with `...` |

The display limit does not alter stored lists. At exactly the limit a complete display is possible; when truncated, the output stops at the ellipsis without necessarily closing brackets. Shared nested lists and cycles have special handling to prevent excessive recursion. Display limits apply to printing, string concatenation, and `WHITE_RUSSIAN`.

Left-associated chains of operators, calls, and indexes do not add parse nesting simply by their length. The parser, evaluator, and tree printer use iterative traversal for such chains.

> [!WARNING]
> Dudelang is not a security sandbox. There is no instruction count limit, execution timeout, maximum list size, or cancellation API in the current interpreter. Stack availability may trigger host-stack checks before the nominal limits; Step 5C's dedicated runner and runtime stack normalization are not yet present. Do not treat the numeric limits as a guarantee of resource isolation.

When executing untrusted code, use an externally constrained process with appropriate memory, CPU, time and output limits. Restrict the host input and sleep behavior. A fresh interpreter is useful for independent sessions but is not a substitute for isolation.

## 17. Planned CLI and REPL

> [!NOTE]
> This section is a preview of the approved design, not instructions for the current CLI. Commands, options, prompts and exit codes are subject to implementation and verification in later steps.

| Planned invocation | Purpose |
| --- | --- |
| `dudelang run example.dude` | Execute a file |
| `dudelang example.dude` | Shorthand for file execution |
| `--tokens` | Dump lexer tokens |
| `--ast` | Dump syntax tree |
| `dudelang` (no arguments) | Start interactive REPL |

The planned CLI will print diagnostics to stderr in `file:line:column: message` format and use exit codes 0 (success), 1 (Dudelang error), and 2 (usage or missing-file error).

The REPL (read-evaluate-print loop) will maintain one interpreter environment across submissions, use the parser's incomplete-input result to collect multiline blocks, and report invalid input without losing previously declared global names. Planned session commands include:

| Input | Planned behavior |
| --- | --- |
| `.exit` | Exit session |
| `WELP, THAT ABOUT DOES HER` | Exit session when entered as a whole command line |
| `.cancel` | Discard pending submission without clearing existing state |
| EOF (Ctrl+D / Ctrl+Z as appropriate) | Report incomplete pending source, then exit |

A leading continuation prompt `... > ` is planned for unfinished input. The current API already supports persistent interpreters and incomplete parsing, but the interactive UI does not exist yet.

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
| Try (parser only) | `NOTHING IS FUCKED HERE` |
| Catch (parser only) | `THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS <name>` |
| Throw (parser only) | `YOU'RE ENTERING A WORLD OF PAIN <value>` |

The complete operator aliases and their precedence are in [section 6](#6-expressions-and-operators). Reserved single-word keywords include `AS`, `IT'S`, `IN`, `SLIP`, `BUMMER`, `NOSSING`, `NOT`, `IS`, `PLUS`, `MINUS`, `TIMES`, and `MODULO`. Multi-word phrases are recognized as units; individual component words are not automatically reserved. Avoid naming variables with single-word keywords in any case.

## 19. Syntax grammar

The following EBNF summarizes the implemented parser's accepted syntax, including the parse-only exception constructs. Quoted keyword phrases represent single tokens; their case, spaces, apostrophes and optional internal commas follow section 3. Braces in EBNF mean repetition, square brackets mean optionality, and terminals in quotes are literal characters or phrases. `NL` represents a statement-ending newline and `EOF` is the end of input. Blank lines/comments are processed by the lexer. An end-of-input may terminate the final statement without a newline.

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
- Try requires exactly one catch clause and has no executable semantics at this baseline.
- `IDENT`, `NUMBER`, and `STRING` are the lexical forms in sections 3 and 4.

For precise parser behavior and tests, consult `src/Dudelang.Core/Parsing/Parser.cs` and `src/Dudelang.Tests/ParserTests.cs`.

## 20. Troubleshooting and FAQ

| Symptom | Likely cause and remedy |
| --- | --- |
| Running the current CLI exits with no output | It is a placeholder; use a core host instead |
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
| Try/catch produces NotSupportedException | Wait for Step 5C; catch errors in the host today |
| A repeated program reports redeclaration | Reusing an interpreter preserves globals; use a new session if desired |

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

This manual is grounded in the repository at commit `2108cf3` (Step 5B). Paths below are relative to the repository root. Source implementation and tests take precedence when describing current behavior; the approved plan describes future functionality.

| Repository source | Coverage |
| --- | --- |
| `README.md`, `docs/CHANGELOG.md`, `docs/rn/rn0.1.0.0.md` | Version, build, implementation status, decisions |
| `docs/dev/Implementation-Plan-Updated.md` | Approved grammar, semantics, intended CLI and REPL |
| `docs/dev/Implementation-Steps.md` | Implementation stages and outstanding work |
| `global.json`, `src/Directory.Build.props`, `.github/workflows/ci.yml` | SDK, compiler settings, CI platform matrix |
| `src/Dudelang.Core/Lexing/PhraseTable.cs`, `Lexer.cs` | Keywords, aliases, literals, comments and tokenization |
| `src/Dudelang.Core/Parsing/Parser.cs`, `Stmt.cs`, `Expr.cs`, `AstPrinter.cs` | Syntax, grammar, tree representation |
| `src/Dudelang.Core/Runtime/Interpreter.cs`, `DudeEnvironment.cs` | Execution, scope, calls, evaluations |
| `src/Dudelang.Core/Runtime/DudeValue.cs` | Value types, display, truthiness, equality |
| `src/Dudelang.Core/Runtime/BuiltIns.cs` | Standard library |
| `src/Dudelang.Core/Runtime/DudeLimits.cs`, `InterpreterOptions.cs` | Limits and host configuration |
| `src/Dudelang.Core/Diagnostics/Messages.cs`, `SourceSpan.cs`, `DudeException.cs` | Diagnostics |
| `src/Dudelang.Cli/Program.cs` | Current placeholder entry point |
| `src/Dudelang.Tests/LexerTests.cs`, `ParserTests.cs`, `PhraseTableTests.cs`, `ValueTests.cs`, `InterpreterTests*.cs`, `MessagesTests.cs`, `DiagnosticsTests.cs` | Tested behavior and boundary cases |

### Maintenance checklist

- Update the baseline commit and release version when reviewing a new revision.
- Revalidate runnable examples and diagnostic messages against actual execution.
- After Step 5C, verify try/catch, throw, host-stack behavior and the dedicated runner before marking them available.
- After CLI and REPL implementation, replace the preview with verified commands, options and session behavior.
- Keep the grammar, keyword/operator tables, examples, and error messages consistent with source and tests.
- Do not treat a planned feature as implemented until its code and behavior have been verified.

### Verification of this edition

All 43 standalone runnable Dudelang examples were parsed and executed using a fresh build of the inspected core library with .NET SDK 11.0.101. Their output matched the documented expected output exactly; the input example used the specified two lines, and the test host injected a seeded random generator and a no-op sleep callback. Planned constructs and intentionally invalid snippets are not presented as passing runnable examples. The full repository test suite was not rerun for this documentation-only task.

**Suggested repository location:** `docs/man/LANGUAGE-REFERENCE.md`.

