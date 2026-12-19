# Dudelang v0.1 implementation review

**Independent second opinion · December 19, 2026 · Pre-implementation**

**Recommendation — Proceed after a focused specification pass.** Keep the language's distinctive phrasing, the tree-walking interpreter and the existing project boundaries. Resolve the globalization conflict and the limits of the stack protection before relying on the proposed tests. Settle observable language behavior before separate development sessions make incompatible choices.

This review covers the [step-by-step build guide](Implementation-Steps.md) and the [approved implementation plan](Implementation-Plan-Updated.md), particularly sections 2–8. The approved plan remains authoritative. The recommendations, sample limits, grammar fragment and future milestones below are proposals for owner review.

## Contents

1. [Overall assessment](#overall-assessment)
2. [What to keep](#what-to-keep)
3. [Decisions before implementation](#decisions-before-implementation)
4. [Language semantics](#language-semantics)
5. [Lexer and parser edge cases](#lexer-and-parser-edge-cases)
6. [Splitting Step 5](#splitting-step-5)
7. [Interactive sessions](#interactive-sessions)
8. [Additional testing](#additional-testing)
9. [AI-assisted development](#ai-assisted-development)
10. [Recommended implementation sequence](#recommended-implementation-sequence)
11. [Possible future releases](#possible-future-releases)
12. [Final priorities and review scope](#final-priorities-and-review-scope)

## Overall assessment

These scores reflect engineering judgment about the proposal. They do not measure a running implementation.

| Category | Rating | Assessment |
| --- | ---: | --- |
| Language concept | 9.5/10 | Distinctive, entertaining and consistent with its theme |
| Language specification | 8/10 | Detailed, with several unresolved edge cases |
| Software architecture | 9/10 | Appropriate for the intended scope |
| Implementation sequence | 9/10 | Logical dependencies and incremental development |
| Testing strategy | 9/10 | Particularly strong for a first release |
| Error handling | 8.5/10 | Creative, with a clear presentation model |
| Maintainability | 8/10 | Good separation of responsibilities, with some process overhead |
| AI-assisted workflow | 8/10 | Disciplined, though overly prescriptive in places |
| Scope management | 8.5/10 | Ambitious but achievable |
| **Overall** | **8.6/10** | **Proceed with revisions** |

## What to keep

### Language identity

The vocabulary makes Dudelang memorable. Functions, closures, mutable lists, iteration and error handling give people enough expressive power to write actual programs. Keep the signature phrases long. Invest in predictable tokenization and precise diagnostics so users can recover from mistakes.

This shortened adaptation of the reference FizzBuzz loop shows how the repeated phrasing helps readers recognize the control flow. It assumes that `n` and `limit` are already defined and omits the separate cases for multiples of three and five.

```dude
KEEP ROLLING WHILE n AT MOST DRAWS AS MUCH WATER AS limit
    AM I WRONG THAT (n MODULO 15) IS 0
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "THE DUDE ABIDES"
    ALL RIGHT, PLAN B
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT n
    SHUT THE FUCK UP DONNY

    NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
SHUT THE FUCK UP DONNY
```

### Architecture

The proposed pipeline gives each stage a clear responsibility. The AST printer and interpreter consume the same parsed representation, so developers can inspect the parser's decisions without executing a program.

```text
.dude source
     |
   Lexer
     |
   Tokens
     |
   Parser
     |
Immutable abstract syntax tree (AST)
     |
     +---- AstPrinter ---- canonical S-expression
     |
     +---- Tree-walking interpreter
                  |
                  +---- Lexical environments and closures
                  +---- Built-in functions
```

C# and .NET 10 LTS suit this design. I support the handwritten lexer, recursive-descent parser, explicit runtime values and separate Dudelang.Core, Dudelang.Cli and Dudelang.Tests projects. Keeping Core and Cli on the .NET base class library simplifies distribution. Explicit control-flow results also make it easier to keep function returns and loop exits separate from catchable errors.

### Verification and scope

Keep tests for every phrase and operator alias, canonical AST output, cycle-safe values, culture-independent formatting, injected randomness and sleep, and simulated console sessions. Independent review sessions can uncover assumptions shared by the implementation and its tests.

Executable documentation is especially valuable. Run examples from the manual itself, including examples expected to fail. Assert the expected output or diagnostic so a change in behavior forces a deliberate documentation decision.

Defer bytecode, native compilation or transpilation, static type checking, classes and structures, multi-file imports, asynchronous execution and IDE integration. The proposed first release already has enough work to establish a complete language.

## Decisions before implementation

### 1. Resolve the globalization conflict

**Critical · Steps 1, 2 and 10 · Plan sections 2, 6 and 7**

The shared project settings enable invariant globalization.

```xml
<InvariantGlobalization>true</InvariantGlobalization>
```

The verification matrix also requires a test under German culture. Under the default invariant configuration, creating `de-DE` can throw `CultureNotFoundException`. Allowing named cultures in invariant mode would still leave them with invariant formatting behavior. A passing test could therefore provide little evidence about locale independence.

My preference is to remove the shared invariant mode setting with owner approval. Use `CultureInfo.InvariantCulture` explicitly for numeric parsing and display, and `StringComparison.OrdinalIgnoreCase` for keyword matching. Preserve case-sensitive identifier lookup. If the CLI needs invariant mode, enable it there and run the culture tests in a globalization-enabled host.

| Test culture | Expected Dudelang display |
| --- | --- |
| en-US | `3.14` |
| de-DE | `3.14` |
| fr-FR | `3.14` |
| tr-TR | `3.14` |
| Invariant | `3.14` |

First verify that ordinary host formatting under German culture produces `3,14`. Then verify that Dudelang still parses and displays `3.14`. Turkish casing also helps expose accidental culture-sensitive comparisons of keywords such as `IS`.

### 2. Protect the host beyond function recursion

**Critical · Steps 4 and 5 · Plan section 4, detail 4**

The plan combines a 512-call limit with a dedicated thread requesting a 64 MB stack. The call counter covers Dudelang function calls. The parser can exhaust the host stack before the first function runs. These small inputs illustrate shapes that can be extended to stress recursive code.

```dude
((((((((((((((((((((42))))))))))))))))))))
[[[[[[[[[[[[[[[[[[[[42]]]]]]]]]]]]]]]]]]]]
NOT NOT NOT NOT NOT NOT NOT NOT NOT NOT FAR OUT
```

Use these as expression fragments in a print statement for end-to-end tests. Also stress nested blocks, long binary expressions, AST printing, evaluation, list display and structural equality. Cycle detection alone cannot protect a deeply nested acyclic list. A host stack overflow can terminate the process.

| Proposed option | Initial value | What it bounds |
| --- | ---: | --- |
| MaxCallDepth | 512 | Active Dudelang function calls |
| MaxParseDepth | 256 | Nested source constructs |
| MaxEvaluationDepth | 512 | Recursive evaluation of an expression |
| MaxDisplayDepth | 128 | Nested value formatting |
| MaxComparisonDepth | 128 | Nested structural comparisons |

These are starting values for stress tests. Define precisely what increments each counter. An evaluation counter shared across recursive function bodies could reject ordinary recursion before the intended call limit. Preserve tests for 500 and 513 calls, add the exact boundary at 512 and verify counters recover after errors. Exercise the AST printer independently through `--ast`.

Use iterative traversal where it simplifies safety. Run potentially process-ending probes in a child process. Retain the dedicated thread if measurements on supported platforms demonstrate a need. Its stack size alone cannot establish a portable safety guarantee.

### 3. Give redeclaration one predictable error phase

**High · Steps 4 and 5 · Plan section 3, required error messages**

The plan defines same-scope redeclaration as a catchable runtime error while asking the parser to report it whenever detectable. Consider this program.

```dude
NOTHING IS FUCKED HERE
    THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 1
    THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 2
THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err
    I'LL TELL YOU WHAT I'M BLATHERING ABOUT err
SHUT THE FUCK UP DONNY
```

A parser rejection prevents the catch block from running. A runtime check enters it. The REPL adds another complication because a binding from an earlier submission may be invisible to the current parser.

I recommend checking same-scope variable and constant redeclarations at runtime. Under that rule, the example prints the themed redeclaration message without a location. Keep duplicate parameter names as syntax errors. Test same-submission duplicates, separate REPL submissions, shadowing in a child block and an unreachable duplicate declaration.

### 4. Add a formal grammar

**High · Steps 0, 3 and 4 · Plan section 3**

Add an authoritative EBNF grammar before parser implementation. The existing tables explain the vocabulary well. A grammar would make operator grouping and legal statement forms easier to verify across sessions.

This illustrative fragment captures the proposed relationship between logical negation and equality. It leaves lower-level productions and the prefixed call form for the full grammar.

```ebnf
expression     = logicalOr ;

logicalOr      = logicalAnd,
                 { ("OR MAYBE" | "||"), logicalAnd } ;

logicalAnd     = logicalNot,
                 { ("AND ALSO DUDE" | "&&"), logicalNot } ;

logicalNot     = ("NOT" | "!"), logicalNot
               | equality ;

equality       = comparison,
                 [ ("IS" | "IS NOT" | "==" | "!="),
                   comparison ] ;

primary        = number | string | boolean | null
               | identifier | list | "(", expression, ")"
               | input | prefixedCall ;
```

Specify valid callees, chained calls, combinations of calls and indexing, mixed equality and comparison, trailing argument commas, nested assignment and statement newlines. Give each production accepted and rejected examples with expected ASTs or diagnostics. Include `NOT n IS 0`, `NOT NOT x`, `a IS b IS c` and `a < b IS FAR OUT`.

## Language semantics

The following proposals clarify observable behavior. Record decisions in the approved specification before turning them into conformance tests.

| Question | Example or condition | Recommendation |
| --- | --- | --- |
| Constant list mutation | `SLIP 42 UNDER MY DOOR x` for constant x | Prevent rebinding while allowing mutation of list contents. |
| Logical results | `42 AND ALSO DUDE "Hello"` | Return a Boolean and preserve short-circuit evaluation. |
| Evaluation order | `f() PLUS g()` | Guarantee left-to-right evaluation, including argument expressions. |
| Function fall-through | Execution reaches the closing statement | Return `NOSSING`. |
| Negative zero | Display of `-0.0` | Choose explicitly between `0` and `-0`. |
| Numeric overflow | Very large numeric literal | Define whether to accept infinity or issue a diagnostic. |
| Numeric conversion | `BONES_OR_CLAMS("1e3")` | Decide whether string conversion permits exponents even though literals exclude them. |
| Random bounds | Very large integral arguments | Specify supported limits and test the inclusive maximum without overflow. |
| Sleep duration | `SHOMER_SHABBAS(9999999999)` | Define a maximum duration and the error for exceeding it. |
| Empty function | Immediate block terminator | Allow an empty body and return `NOSSING`. |
| Unicode | `STRANDS("😀")` | Choose UTF-16 units, Unicode scalar values or grapheme clusters. Keep indexing, iteration and length consistent. |
| Iteration snapshot | A loop mutates a nested list | Specify a shallow snapshot that preserves references to nested lists. |
| Failed REPL submission | An assignment succeeds before a later error | Preserve completed mutations unless transactional behavior is deliberately introduced. |

### Reserved-word omission

Plan section 7 lists `IS`, `IN`, `AS`, `NOT`, `PLUS`, `MINUS`, `TIMES`, `MODULO`, `NOSSING` and `BUMMER`. It omits **SLIP**, which begins the list append statement. Include it in the reserved single-word list. Generate the reference list from the phrase table or add a test comparing the two.

## Lexer and parser edge cases

Phrase recognition is the most unusual part of Dudelang. Treat the following as independent test cases. Some outcomes are proposed decisions where the current wording leaves room for interpretation.

### Optional commas

```dude
ALL RIGHT, PLAN B
ALL RIGHT PLAN B
ALL RIGHT , PLAN B
ALL RIGHT,PLAN B
ALL RIGHT,, PLAN B
```

Accept the first two forms. Decide whether a space before the comma or no space after it is acceptable. Reject doubled commas. Apply the same punctuation policy to every phrase with optional commas.

### Mixed quote delimiters

```dude
"Hello World”
“Hello World"
“Hello World”
```

I would accept all three combinations. Preserve literal content, escaped quotes and source positions. Include tests where curly punctuation occurs inside a string.

### Comments within phrases

```dude
KEEP ROLLING I AM THE WALRUS comment V.I. LENIN WHILE FAR OUT
```

I recommend that a comment interrupt a phrase. The lexer should never join the words on opposite sides into a single loop keyword.

### Reassignment and prefixed calls

```dude
NEW SHIT HAS COME TO LIGHT FOR x IT'S YOUR ROLL f(1)
NEW SHIT HAS COME TO LIGHT FOR x IT'S YOUR ROLL f(1) PLUS 2
NEW SHIT HAS COME TO LIGHT FOR x IT'S YOUR ROLL f(1)[0]
```

The plan already handles the merged separator and call prefix. Extend the tests to prove that `ParseAssignmentValue()` consumes the rest of the expression. The second case adds two to the result and the third indexes the result. Compare each AST with its explicit `IT'S IT'S YOUR ROLL` equivalent. Repeat with an indexed assignment target.

### Automated phrase collision checks

For every new phrase, check duplicate entries, prefix relationships, optional punctuation, casing, quote normalization, reserved identifiers and adjacent valid tokens. Report the shortest conflicting input. Keep deliberate overlaps such as `IS` and `IS NOT` covered by explicit longest-match tests.

## Splitting Step 5

Step 5 combines most runtime behavior with thread management. Smaller changes make it easier to isolate defects and review each contract independently.

| Step | Responsibility | Evidence for review |
| --- | --- | --- |
| 5A | Environments, bindings, variable resolution and scoping | Shadowing, nearest binding, constants and same-scope duplicates |
| 5B | Expressions, arithmetic, comparisons, lists and indexing | Evaluation order, aliasing, short-circuiting and index errors |
| 5C | Statements, branches, loops and control flow | Nested break, continue and return propagation |
| 5D | Functions, closures, recursion and built-ins | Per-iteration captures, argument checks, injected random and sleep behavior |
| 5E | Error handling, execution limits and DudeRunner | Catch boundaries, exact messages, stress tests and host exception propagation |

Give each step its own tests and independent review. Introduce the needed exception types in Step 2 and use them throughout. Defer full runner integration to 5E.

## Interactive sessions

Reusing the lexer prevents keywords in strings and comments from changing block depth. Counting openers alone cannot distinguish every malformed submission from an unfinished one.

```dude
AM I WRONG THAT
```

A condition is missing. Under the current newline rules, another line cannot supply it. A continuation prompt would leave the user typing into an already invalid statement.

```dude
[1, 2)
```

The closing delimiter has the wrong type even though a simple numeric depth counter could return to zero. Track delimiter types and opener locations. Let the parser help classify buffered input.

| Result | REPL action |
| --- | --- |
| Complete | Execute the submission in the persistent environment. |
| Incomplete | Display the continuation prompt and retain the buffer. |
| Invalid | Print the diagnostic, clear the buffer and preserve the session. |

An unfinished block comment can request continuation interactively while producing a syntax error at the end of a file. Define how end-of-input and quit commands behave during continuation.

| Command | Purpose | Status |
| --- | --- | --- |
| `.help` | Display available commands | Optional |
| `.exit` | End the session | Already planned alongside the themed quit phrase |
| `.reset` | Clear user-defined bindings | Optional |
| `.clear` | Clear the console | Optional |
| `.vars` | Display user-defined variables | Optional |
| `.cancel` | Discard the pending submission without destroying session state | Recommended for v0.1 |

## Additional testing

### Property-based checks

Start with deterministic randomized tests using the .NET base class library. Record the seed and failing source so failures can be reproduced.

- Vary keyword capitalization while preserving identifiers and string contents. Expect an equivalent AST.
- Replace straight apostrophes in phrases with curly ones. Expect equivalent tokens.
- Vary permitted horizontal whitespace. Expect unchanged behavior.
- Substitute equivalent symbolic and phrase operators. Compare results and precedence.

### Stress tests

Exercise deeply nested expressions, thousands of statements, large lists, long strings, large files, long binary chains, mutual recursion and cyclic or deeply nested values. Check that resource limits generate controlled diagnostics. Include a valid follow-up submission to verify REPL recovery.

### Cross-platform verification

| Platform | Priority |
| --- | --- |
| macOS ARM64 | High |
| Windows x64 | High |
| Linux x64 | High |
| macOS x64 | Optional |

Check line endings, terminal behavior, Unicode, UTF-8 files with and without a BOM, and stack limits. Test the real CLI in addition to injected readers and writers.

### Regression policy

Every confirmed language defect should receive an automated regression test demonstrating the failure before the fix is considered complete. Keep expected outputs independent of the implementation under test, particularly for exact message templates.

## AI-assisted development

Keep implementation and review in separate sessions. A fresh reviewer should use the specification and concrete examples to evaluate a change. This reduces the chance that both sessions accept the same mistaken assumption.

### Separate model routing from engineering requirements

Model versions, availability and effort settings change frequently. Put those recommendations in one replaceable document. The following is a possible future arrangement. The existing approved plan remains in place unless the owner chooses to reorganize it.

```text
docs/dev/
├── Implementation-Plan.md
├── Implementation-Steps.md
├── Language-Specification.md
├── Grammar.ebnf
├── Verification-Matrix.md
└── AI-Model-Routing.md
```

Give each requirement one authoritative home and link to it from the other files. Keep prompts portable across Claude Code, ChatGPT, Codex, Copilot and future tools.

### Handle specification ambiguities consistently

The build prompts currently allow a session to choose a reasonable interpretation and record it in the pull request. That can lead to inconsistent public behavior. I recommend this replacement instruction.

> Resolve internal implementation ambiguities using established project conventions. If an ambiguity affects observable language behavior, syntax, runtime semantics, diagnostics or compatibility, document the alternatives and obtain a specification decision before implementing the affected behavior. Continue independent work where possible.

### Automate quality gates

Introduce continuous integration in Step 1. On every pull request, restore dependencies, compile, run analyzers, verify formatting and run the available unit and integration tests. Expand platform coverage as runners become available. Retain the zero-warning gate and require resolution of high-severity findings. Reviewers can then focus on semantic correctness and missing cases.

## Recommended implementation sequence

| Step | Deliverable |
| --- | --- |
| 0A | Resolve specification ambiguities and record owner decisions |
| 0B | Formal grammar, small sample programs and expected conformance results |
| 1 | Solution scaffold and continuous integration |
| 2 | Diagnostics and runtime value model |
| 3 | Lexer and phrase table |
| 4 | AST, printer and parser |
| 5A | Environments and scoping |
| 5B | Expression evaluation |
| 5C | Statements and control flow |
| 5D | Functions, closures and built-ins |
| 5E | Runtime errors, execution limits and runner |
| 6 | CLI and interactive REPL |
| 7 | Complete examples and end-to-end tests |
| 8 | Executable language reference |
| 9 | XML documentation and formatting |
| 10A | Stress, randomized and cross-platform tests |
| 10B | Independent whole-project review |
| 11 | Release notes and release tag |

Write a few representative programs during 0B so later stages share acceptance criteria. For example, record the tokens, AST and output of the merged call followed by addition. Include an invalid program and its expected diagnostic. Keep the full example suite in Step 7.

## Possible future releases

This roadmap is exploratory. Keep these features outside the v0.1 acceptance criteria.

| Version | Potential focus |
| --- | --- |
| v0.1 | Reliable tree-walking interpreter |
| v0.2 | Enhanced REPL, diagnostics and standard library |
| v0.3 | Dictionaries, collection operations and string functions |
| v0.4 | Modules, imports and file handling |
| v0.5 | Syntax highlighting, formatter and VS Code extension |
| v0.6 | Embeddable interpreter and host-provided functions |
| v0.7 | Debugger, breakpoints and execution tracing |
| v0.8 | Performance improvements and possible bytecode experiments |
| v0.9 | Compatibility stabilization and conformance testing |
| v1.0 | Stable language specification and public release |

The separation between Core and Cli also leaves room for a future game engine to host Dudelang scripts for dialogue, quests, events or dungeon interactions. That use case would benefit from explicit execution budgets and narrowly defined host functions.

## Final priorities and review scope

| Priority | Recommended change |
| --- | --- |
| Critical | Resolve the globalization configuration conflict. |
| Critical | Protect parsing, evaluation, printing and comparisons beyond function recursion. |
| High | Choose one error phase for redeclarations. |
| High | Add a formal grammar with conformance examples. |
| High | Define outstanding language behavior and lexical edge cases. |
| High | Split Step 5 into independently reviewable parts. |
| Medium | Improve REPL completeness detection and recovery. |
| Medium | Add continuous integration and stress testing. |
| Low | Separate model routing from engineering documentation. |

**Verdict — Greenlight the project after one specification iteration.** The architecture fits the language, and the proposed testing discipline gives it a strong foundation. The largest avoidable risk is that separate implementation sessions will make incompatible decisions about the same source program. A grammar and a small set of agreed examples will make those decisions visible early.

The original review inspected the build guide, the approved plan and the local SDK inventory. .NET SDK `10.0.402` was installed. The repository's `src/` directory contained only `.gitkeep`. No interpreter build, program execution, test run or stack benchmark was possible at that stage. Runtime concerns are design findings and proposed test cases. This review leaves the approved plan, toolchain and implementation unchanged.
