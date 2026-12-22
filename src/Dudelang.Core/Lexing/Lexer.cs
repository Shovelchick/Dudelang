using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Lexing;

/// <summary>
/// Turns source text into tokens. It never throws for bad source: problems are collected in
/// <see cref="LexResult.Errors"/> and lexing carries on after each one.
/// </summary>
public sealed class Lexer
{
    private readonly string _source;

    // The source with curly apostrophes straightened, for matching phrases only. Positions are the same
    // in both, and everything the user sees (strings, token text, errors) comes from _source.
    private readonly string _phraseText;

    private readonly List<Token> _tokens = [];
    private readonly List<DudeError> _errors = [];

    // The opening brackets still waiting for their closers, innermost on top.
    private readonly Stack<Token> _openBrackets = new();

    // How many of them are parentheses; the rest are square brackets. Saves searching the stack.
    private int _openParens;

    private int _position;
    private int _line = 1;
    private int _lineStart;

    // An unterminated string or a misplaced comment takes the rest of its line, closing brackets included.
    private bool _bracketsLost;

    private Lexer(string source)
    {
        _source = source;
        _phraseText = PhraseTable.NormalizeApostrophes(source);
    }

    /// <summary>Splits source into tokens.</summary>
    /// <param name="source">The source text.</param>
    /// <returns>The tokens and any errors.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/> is null.
    /// </exception>
    public static LexResult Tokenize(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new Lexer(source).Run();
    }

    private LexResult Run()
    {
        if (_source.StartsWith('\uFEFF'))
        {
            // A byte order mark takes up no column.
            _position = 1;
            _lineStart = 1;
        }

        while (_position < _source.Length)
        {
            LexNext();
        }

        // Must be decided before the open bracket itself is recorded as an error.
        var isIncomplete = _errors.Count == 0 && _openBrackets.Count > 0;

        if (_openBrackets.TryPeek(out var opener) && !_bracketsLost)
        {
            AddError(Messages.UnclosedBracket(opener.Text, CloserFor(opener), opener.Span.Line), opener.Span);
        }

        _tokens.Add(new Token(TokenType.EndOfInput, "", SpanFrom(_position)));

        DudeError[] errors = [.. _errors.OrderBy(error => error.Span?.Line).ThenBy(error => error.Span?.Column)];
        return new LexResult(_tokens, errors, isIncomplete);
    }

    /// <summary>Handles whatever is at the current position.</summary>
    private void LexNext()
    {
        var c = _source[_position];

        if (c is ' ' or '\t')
        {
            _position++;
        }
        else if (IsLineBreak(c))
        {
            LexLineBreak();
        }
        else if (PhraseTable.LineComment.TryMatch(_phraseText, _position, out var markerLength))
        {
            LexComment(markerLength);
        }
        else if (TryStatementPrefix(out var prefixLength))
        {
            _position += prefixLength;
        }
        else if (IsIdentifierStart(c))
        {
            // Words are always consumed whole, so this is always the start of one.
            LexWord();
        }
        else if (char.IsAsciiDigit(c))
        {
            LexNumber();
        }
        else if (IsDoubleQuote(c))
        {
            LexString();
        }
        else if (!TryLexSymbol())
        {
            LexUnexpectedCharacter();
        }
    }

    private void LexLineBreak()
    {
        var start = _position;
        var span = new SourceSpan(_line, ColumnOf(start), LineBreakLength(start));
        SkipLineBreak();

        // Line breaks inside brackets are plain whitespace, and blank lines don't count.
        if (_openBrackets.Count == 0 && _tokens is [.., { Type: not TokenType.Newline }])
        {
            _tokens.Add(new Token(TokenType.Newline, _source[start.._position], span));
        }
    }

    // "DUDE," may open a line and means nothing. It needs its comma, so DUDE stays usable as a name, and it
    // needs something after it. Inside brackets a line doesn't start a statement, so there it is a name.
    private bool TryStatementPrefix(out int length)
    {
        length = 0;
        var word = PhraseTable.StatementPrefix;
        if (_openBrackets.Count > 0
            || !IsAtLineStart()
            || string.Compare(_source, _position, word, 0, word.Length, StringComparison.OrdinalIgnoreCase) != 0)
        {
            return false;
        }

        var comma = SkipSpacesAndTabs(_position + word.Length);
        if (comma >= _source.Length || _source[comma] != ',')
        {
            return false;
        }

        var next = SkipSpacesAndTabs(comma + 1);
        if (next >= _source.Length || IsLineBreak(_source[next]))
        {
            return false;
        }

        length = comma + 1 - _position;
        return true;
    }

    private int SkipSpacesAndTabs(int position)
    {
        while (position < _source.Length && _source[position] is ' ' or '\t')
        {
            position++;
        }

        return position;
    }

    // Only spaces and tabs may come before a comment or a statement prefix on its line.
    private bool IsAtLineStart() => _source.AsSpan(_lineStart, _position - _lineStart).IndexOfAnyExcept(' ', '\t') < 0;

    // A REM after code is not a comment. The rest of the line is skipped so that one mistake gives one error.
    private void LexComment(int markerLength)
    {
        if (!IsAtLineStart())
        {
            AddError(Messages.CommentNotAtLineStart(), SpanFrom(_position, markerLength));
            _bracketsLost |= _openBrackets.Count > 0;
        }

        SkipToEndOfLine();
    }

    private void LexWord()
    {
        foreach (var keyword in PhraseTable.Keywords)
        {
            if (keyword.Phrase.TryMatch(_phraseText, _position, out var length))
            {
                AddToken(keyword.Type, length);
                return;
            }
        }

        AddToken(TokenType.Identifier, WordLengthAt(_position));
    }

    private void LexNumber()
    {
        var start = _position;
        var end = SkipDigits(start);

        // The point belongs to the number only with a digit after it.
        if (end + 1 < _source.Length && _source[end] == '.' && char.IsAsciiDigit(_source[end + 1]))
        {
            end = SkipDigits(end + 1);
        }

        var value = double.Parse(_source.AsSpan(start, end - start), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
        var token = AddToken(TokenType.NumberLiteral, end - start, number: value);
        if (!double.IsFinite(value))
        {
            AddError(Messages.NumberTooLarge(), token.Span);
        }

        // 5PLUS and 1e3: a keyword can't start in the middle of a word, so this can never be valid.
        var suffixLength = WordLengthAt(_position);
        if (suffixLength > 0)
        {
            AddError(Messages.WordAfterNumber(_source.Substring(_position, suffixLength)), SpanFrom(_position, suffixLength));
            _position += suffixLength;
        }
    }

    private void LexString()
    {
        var start = _position;
        var current = start + 1;
        var value = new StringBuilder();

        while (current < _source.Length && !IsLineBreak(_source[current]))
        {
            var c = _source[current];
            if (IsDoubleQuote(c))
            {
                AddToken(TokenType.StringLiteral, current + 1 - start, text: value.ToString());
                return;
            }

            if (c != '\\')
            {
                value.Append(c);
                current++;
                continue;
            }

            if (current + 1 == _source.Length || IsLineBreak(_source[current + 1]))
            {
                // A backslash can't continue the line, so the string is simply unterminated.
                current++;
                break;
            }

            if (TryDecodeEscape(_source[current + 1], out var decoded))
            {
                value.Append(decoded);
                current += 2;
                continue;
            }

            var characterLength = CharacterLengthAt(current + 1);
            AddError(Messages.UnknownEscape(DescribeCharacterAt(current + 1, out _)), SpanFrom(current, 1 + characterLength));
            current += 1 + characterLength;
        }

        var token = AddToken(TokenType.StringLiteral, current - start, text: value.ToString());
        AddError(Messages.UnterminatedString(), token.Span);
        _bracketsLost |= _openBrackets.Count > 0;
    }

    private bool TryLexSymbol()
    {
        var next = _position + 1 < _source.Length ? _source[_position + 1] : '\0';
        (TokenType Type, int Length)? symbol = (_source[_position], next) switch
        {
            ('|', '|') => (TokenType.Or, 2),
            ('&', '&') => (TokenType.And, 2),
            ('=', '=') => (TokenType.Equal, 2),
            ('!', '=') => (TokenType.NotEqual, 2),
            ('>', '=') => (TokenType.GreaterOrEqual, 2),
            ('<', '=') => (TokenType.LessOrEqual, 2),
            ('!', _) => (TokenType.Not, 1),
            ('>', _) => (TokenType.Greater, 1),
            ('<', _) => (TokenType.Less, 1),
            ('+', _) => (TokenType.Plus, 1),
            ('-', _) => (TokenType.Minus, 1),
            ('*', _) => (TokenType.Times, 1),
            ('/', _) => (TokenType.Divide, 1),
            ('%', _) => (TokenType.Modulo, 1),
            (',', _) => (TokenType.Comma, 1),
            ('(', _) => (TokenType.LeftParen, 1),
            (')', _) => (TokenType.RightParen, 1),
            ('[', _) => (TokenType.LeftBracket, 1),
            (']', _) => (TokenType.RightBracket, 1),
            _ => null,
        };

        if (symbol is not { } found)
        {
            return false;
        }

        var token = AddToken(found.Type, found.Length);
        if (token.Type is TokenType.LeftParen or TokenType.LeftBracket)
        {
            _openBrackets.Push(token);
            _openParens += token.Type == TokenType.LeftParen ? 1 : 0;
        }
        else if (token.Type is TokenType.RightParen or TokenType.RightBracket)
        {
            CloseBracket(token);
        }

        return true;
    }

    private void CloseBracket(Token closer)
    {
        if (_openBrackets.Count == 0)
        {
            AddError(Messages.UnopenedBracket(closer.Text, closer.Type == TokenType.RightParen ? "(" : "["), closer.Span);
            return;
        }

        var opener = PopBracket();
        if (CloserFor(opener) == closer.Text)
        {
            return;
        }

        AddError(Messages.MismatchedBracket(opener.Text, CloserFor(opener), opener.Span.Line, closer.Text), closer.Span);

        // Keep later errors meaningful. If this closer belongs to a bracket further out, the ones inside
        // it were never closed: f([1, 2) closes the call. Otherwise it's a typo for the innermost one,
        // which is already popped: [1, 2) closes the list.
        var candidates = closer.Type == TokenType.RightParen ? _openParens : _openBrackets.Count - _openParens;
        if (candidates > 0)
        {
            while (CloserFor(PopBracket()) != closer.Text)
            {
            }
        }
    }

    private Token PopBracket()
    {
        var opener = _openBrackets.Pop();
        _openParens -= opener.Type == TokenType.LeftParen ? 1 : 0;
        return opener;
    }

    private void LexUnexpectedCharacter()
    {
        var length = CharacterLengthAt(_position);
        var character = DescribeCharacterAt(_position, out var isVisible);
        AddError(Messages.UnexpectedCharacter(isVisible ? $"'{character}'" : character), SpanFrom(_position, length));
        _position += length;
    }

    // ---- Helpers ----

    private Token AddToken(TokenType type, int length, double? number = null, string? text = null)
    {
        var token = new Token(type, _source.Substring(_position, length), SpanFrom(_position, length))
        {
            NumberValue = number,
            StringValue = text,
        };
        _tokens.Add(token);
        _position += length;
        return token;
    }

    private void AddError(string message, SourceSpan span) => _errors.Add(new DudeError(message, span));

    private SourceSpan SpanFrom(int start, int length = 0) => new(_line, ColumnOf(start), length);

    private int ColumnOf(int position) => position - _lineStart + 1;

    private void SkipLineBreak()
    {
        _position += LineBreakLength(_position);
        _line++;
        _lineStart = _position;
    }

    private int LineBreakLength(int position) =>
        _source[position] == '\r' && position + 1 < _source.Length && _source[position + 1] == '\n' ? 2 : 1;

    private void SkipToEndOfLine()
    {
        while (_position < _source.Length && !IsLineBreak(_source[_position]))
        {
            _position++;
        }
    }

    private int SkipDigits(int position)
    {
        while (position < _source.Length && char.IsAsciiDigit(_source[position]))
        {
            position++;
        }

        return position;
    }

    private int WordLengthAt(int position)
    {
        var end = position;
        while (end < _source.Length && PhraseTable.IsWordCharacter(_source[end]))
        {
            end++;
        }

        return end - position;
    }

    private int CharacterLengthAt(int position) =>
        Rune.TryGetRuneAt(_source, position, out var rune) ? rune.Utf16SequenceLength : 1;

    // The character itself, or its code point when printing it would show nothing useful.
    private string DescribeCharacterAt(int position, out bool isVisible)
    {
        isVisible = false;
        if (!Rune.TryGetRuneAt(_source, position, out var rune))
        {
            return CodePoint(_source[position]);
        }

        isVisible = Rune.GetUnicodeCategory(rune) is not (
            UnicodeCategory.Control or
            UnicodeCategory.Format or
            UnicodeCategory.SpaceSeparator or
            UnicodeCategory.LineSeparator or
            UnicodeCategory.ParagraphSeparator or
            UnicodeCategory.PrivateUse or
            UnicodeCategory.OtherNotAssigned);
        return isVisible ? rune.ToString() : CodePoint(rune.Value);
    }

    private static string CodePoint(int value) => "U+" + value.ToString("X4", CultureInfo.InvariantCulture);

    private static string CloserFor(Token opener) => opener.Type == TokenType.LeftParen ? ")" : "]";

    private static bool TryDecodeEscape(char c, [NotNullWhen(true)] out char? decoded)
    {
        decoded = c switch
        {
            'n' => '\n',
            'r' => '\r',
            't' => '\t',
            '\\' => '\\',
            _ when IsDoubleQuote(c) => c,
            _ => null,
        };
        return decoded is not null;
    }

    private static bool IsLineBreak(char c) => c is '\n' or '\r';

    private static bool IsDoubleQuote(char c) => c is '"' or '\u201C' or '\u201D';

    private static bool IsIdentifierStart(char c) => char.IsAsciiLetter(c) || c == '_';
}
