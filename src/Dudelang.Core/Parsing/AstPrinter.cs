using System.Runtime.CompilerServices;
using System.Text;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Runtime;

namespace Dudelang.Core.Parsing;

/// <summary>
/// Writes a program as S-expressions, one statement per line with bodies indented. Two programs print the
/// same text exactly when they have the same structure: which spelling an operator used, extra parentheses,
/// and source positions don't show.
/// </summary>
/// <remarks>
/// Names print bare, so everything else that could look like one is marked: strings are quoted, and the
/// fixed values print as <c>#true</c>, <c>#false</c>, and <c>#null</c>.
/// </remarks>
public sealed class AstPrinter
{
    private readonly StringBuilder _output = new();
    private int _indent;

    private AstPrinter()
    {
    }

    /// <summary>Writes a program as S-expressions.</summary>
    /// <param name="program">The program to print.</param>
    /// <returns>The text, with <c>\n</c> line breaks on every platform and none at the end.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="program"/> is null.
    /// </exception>
    /// <exception cref="DudeSyntaxException">
    /// The tree is too deep for the stack this is running on.
    /// </exception>
    public static string Print(DudeProgram program)
    {
        ArgumentNullException.ThrowIfNull(program);

        var printer = new AstPrinter();
        try
        {
            printer._output.Append("(program");
            printer.WriteBody(program.Statements);
            printer._output.Append(')');
        }
        catch (InsufficientExecutionStackException)
        {
            throw new DudeSyntaxException(Messages.NestedTooDeeply());
        }

        return printer._output.ToString();
    }

    private void WriteBody(IReadOnlyList<Stmt> statements)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        _indent++;
        foreach (var statement in statements)
        {
            StartLine();
            WriteStatement(statement);
        }

        _indent--;
    }

    private void StartLine() => _output.Append('\n').Append(' ', _indent * 2);

    private void WriteStatement(Stmt statement)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        switch (statement)
        {
            case VarDeclStmt s:
                WriteNode($"var {s.Name.Name}", s.Value);
                break;
            case ConstDeclStmt s:
                WriteNode($"const {s.Name.Name}", s.Value);
                break;
            case AssignStmt { Index: { } index } s:
                WriteNode($"assign-index {s.Target.Name}", index, s.Value);
                break;
            case AssignStmt s:
                WriteNode($"assign {s.Target.Name}", s.Value);
                break;
            case PrintStmt s:
                WriteNode("print", s.Value);
                break;
            case IfStmt s:
                WriteIf(s);
                break;
            case WhileStmt s:
                WriteBlock("while", s.Condition, s.Body);
                break;
            case ForEachStmt s:
                WriteBlock($"for-each {s.Variable.Name}", s.Source, s.Body);
                break;
            case BreakStmt:
                WriteNode("break");
                break;
            case ContinueStmt:
                WriteNode("continue");
                break;
            case FunctionStmt s:
                WriteBlock($"function {s.Name.Name} ({string.Join(' ', s.Parameters.Select(p => p.Name))})", null, s.Body);
                break;
            case ReturnStmt { Value: { } value }:
                WriteNode("return", value);
                break;
            case ReturnStmt:
                WriteNode("return");
                break;
            case TryStmt s:
                WriteTry(s);
                break;
            case ThrowStmt s:
                WriteNode("throw", s.Value);
                break;
            case AssertStmt s:
                WriteNode("assert", s.Condition);
                break;
            case AppendStmt s:
                _output.Append("(append ");
                WriteExpression(s.Value);
                _output.Append(' ').Append(s.Target.Name).Append(')');
                break;
            case CallStmt s:
                WriteExpression(s.Call);
                break;
            default:
                throw new InvalidOperationException($"Unhandled statement type {statement.GetType().Name}.");
        }
    }

    private void WriteIf(IfStmt statement)
    {
        _output.Append("(if");
        _indent++;
        foreach (var branch in statement.Branches)
        {
            StartLine();
            WriteBlock("when", branch.Condition, branch.Body);
        }

        if (statement.Else is { } fallback)
        {
            StartLine();
            WriteBlock("else", null, fallback);
        }

        _indent--;
        _output.Append(')');
    }

    private void WriteTry(TryStmt statement)
    {
        _output.Append("(try");
        _indent++;
        StartLine();
        WriteBlock("do", null, statement.Body);
        StartLine();
        WriteBlock($"catch {statement.ErrorName.Name}", null, statement.CatchBody);
        _indent--;
        _output.Append(')');
    }

    private void WriteBlock(string head, Expr? header, IReadOnlyList<Stmt> body)
    {
        _output.Append('(').Append(head);
        if (header is not null)
        {
            _output.Append(' ');
            WriteExpression(header);
        }

        WriteBody(body);
        _output.Append(')');
    }

    private void WriteNode(string head, params ReadOnlySpan<Expr> operands)
    {
        _output.Append('(').Append(head);
        foreach (var operand in operands)
        {
            _output.Append(' ');
            WriteExpression(operand);
        }

        _output.Append(')');
    }

    // Chains such as 1 PLUS 2 PLUS 3 nest to the left without limit, so the left side is followed with a
    // loop: open every node on the way down, then finish them from the inside out.
    private void WriteExpression(Expr expression)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var open = new Stack<Expr>();
        var current = expression;
        while (current.LeftSide is { } left)
        {
            _output.Append('(').Append(Head(current)).Append(' ');
            open.Push(current);
            current = left;
        }

        WriteLeaf(current);

        while (open.TryPop(out var node))
        {
            switch (node)
            {
                case BinaryExpr e:
                    WriteOperand(e.Right);
                    break;
                case LogicalExpr e:
                    WriteOperand(e.Right);
                    break;
                case IndexExpr e:
                    WriteOperand(e.Index);
                    break;
                case CallExpr e:
                    foreach (var argument in e.Arguments)
                    {
                        WriteOperand(argument);
                    }

                    break;
            }

            _output.Append(')');
        }
    }

    private void WriteOperand(Expr operand)
    {
        _output.Append(' ');
        WriteExpression(operand);
    }

    private static string Head(Expr expression) => expression switch
    {
        BinaryExpr e => Symbol(e.Operator),
        LogicalExpr e => e.Operator == LogicalOperator.Or ? "||" : "&&",
        IndexExpr => "index",
        _ => "call",
    };

    private void WriteLeaf(Expr expression)
    {
        switch (expression)
        {
            case NumberExpr e:
                _output.Append(DudeNumber.Format(e.Value));
                break;
            case StringExpr e:
                _output.Append(DudeString.Quote(e.Value));
                break;
            case BoolExpr e:
                _output.Append(e.Value ? "#true" : "#false");
                break;
            case NullExpr:
                _output.Append("#null");
                break;
            case NameExpr e:
                _output.Append(e.Name);
                break;
            case ReadLineExpr:
                WriteNode("read-line");
                break;
            case ListExpr e:
                WriteNode("list", [.. e.Items]);
                break;
            case UnaryExpr e:
                WriteNode(e.Operator == UnaryOperator.Not ? "!" : "-", e.Operand);
                break;
            default:
                throw new InvalidOperationException($"Unhandled expression type {expression.GetType().Name}.");
        }
    }

    private static string Symbol(BinaryOperator op) => op switch
    {
        BinaryOperator.Equal => "==",
        BinaryOperator.NotEqual => "!=",
        BinaryOperator.Greater => ">",
        BinaryOperator.Less => "<",
        BinaryOperator.GreaterOrEqual => ">=",
        BinaryOperator.LessOrEqual => "<=",
        BinaryOperator.Add => "+",
        BinaryOperator.Subtract => "-",
        BinaryOperator.Multiply => "*",
        BinaryOperator.Divide => "/",
        BinaryOperator.Modulo => "%",
        _ => throw new InvalidOperationException($"Unhandled operator {op}."),
    };
}
