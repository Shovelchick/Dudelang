using System.Runtime.CompilerServices;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using Dudelang.Core.Parsing;

namespace Dudelang.Core.Runtime;

/// <summary>
/// Runs programs by walking their syntax tree. The global scope lives as long as the interpreter, so
/// programs run one after another see each other's names, and whatever finished before an error stays.
/// </summary>
/// <remarks>
/// Deep recursion needs more stack than most threads have, so use <see cref="DudeRunner"/> to run programs.
/// On a smaller stack they still can't crash the process, but they may fail before the call limit.
/// </remarks>
public sealed class Interpreter
{
    private readonly InterpreterOptions _options;
    private readonly DudeEnvironment _globals;

    // Active function calls. Every call restores it on the way out, so it is 0 between runs.
    private int _callDepth;

    /// <summary>Creates an interpreter with a new global scope.</summary>
    /// <param name="options">What running programs need from the host.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="options"/> is null.
    /// </exception>
    public Interpreter(InterpreterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _options = options;

        // Built-ins get a scope of their own around the global one, so programs can reuse their names.
        var root = new DudeEnvironment(parent: null);
        BuiltIns.DeclareIn(root, options);
        _globals = new DudeEnvironment(root);
    }

    /// <summary>Runs a program to the end in the global scope.</summary>
    /// <param name="program">A program that parsed without errors.</param>
    /// <exception cref="DudeRuntimeException">
    /// The program failed while running.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="program"/> is null.
    /// </exception>
    public void Run(DudeProgram program)
    {
        ArgumentNullException.ThrowIfNull(program);

        ExecuteAll(program.Statements, _globals);
    }

    // ---- Statements ----

    private ExecResult ExecuteBlock(IReadOnlyList<Stmt> body, DudeEnvironment outer) =>
        ExecuteAll(body, new DudeEnvironment(outer));

    private ExecResult ExecuteAll(IReadOnlyList<Stmt> statements, DudeEnvironment scope)
    {
        foreach (var statement in statements)
        {
            var result = Execute(statement, scope);
            if (result.Kind != ExecKind.Normal)
            {
                return result;
            }
        }

        return ExecResult.Normal;
    }

    private ExecResult Execute(Stmt statement, DudeEnvironment scope)
    {
        EnsureStack(statement.Span);

        switch (statement)
        {
            case VarDeclStmt s:
                scope.Declare(s.Name.Name, Evaluate(s.Value, scope), isConstant: false, s.Name.Span);
                return ExecResult.Normal;
            case ConstDeclStmt s:
                scope.Declare(s.Name.Name, Evaluate(s.Value, scope), isConstant: true, s.Name.Span);
                return ExecResult.Normal;
            case AssignStmt { Index: { } index } s:
                AssignElement(s.Target, index, s.Value, scope);
                return ExecResult.Normal;
            case AssignStmt s:
                scope.Assign(s.Target.Name, Evaluate(s.Value, scope), s.Target.Span);
                return ExecResult.Normal;
            case AppendStmt s:
                Append(s, scope);
                return ExecResult.Normal;
            case PrintStmt s:
                _options.Output.WriteLine(Display(Evaluate(s.Value, scope), s.Value.Span));
                return ExecResult.Normal;
            case AssertStmt s:
                return Evaluate(s.Condition, scope).IsTruthy()
                    ? ExecResult.Normal
                    : throw new DudeRuntimeException(Messages.AssertionFailed, s.Span);
            case IfStmt s:
                return ExecuteIf(s, scope);
            case WhileStmt s:
                return ExecuteWhile(s, scope);
            case ForEachStmt s:
                return ExecuteForEach(s, scope);
            case BreakStmt:
                return ExecResult.Break;
            case ContinueStmt:
                return ExecResult.Continue;
            case FunctionStmt s:
                scope.Declare(s.Name.Name, new DudeFunction(s, scope), isConstant: true, s.Name.Span);
                return ExecResult.Normal;
            case ReturnStmt s:
                return ExecResult.Return(s.Value is { } value ? Evaluate(value, scope) : DudeNull.Instance);
            case CallStmt s:
                Evaluate(s.Call, scope);
                return ExecResult.Normal;
            case TryStmt s:
                return ExecuteTry(s, scope);
            case ThrowStmt s:
                throw new DudeRuntimeException(Display(Evaluate(s.Value, scope), s.Value.Span), s.Span);
            default:
                throw new InvalidOperationException($"Unhandled statement type {statement.GetType().Name}.");
        }
    }

    // Both expressions run before the target is looked up, as everywhere a statement changes a name.
    private void AssignElement(Identifier target, Expr indexExpression, Expr valueExpression, DudeEnvironment scope)
    {
        var index = Evaluate(indexExpression, scope);
        var value = Evaluate(valueExpression, scope);

        var current = scope.Get(target.Name, target.Span);
        if (current is not DudeList list)
        {
            throw TypeMismatch(Messages.NotChangeableDetail(target.Name, current.TypeDescription), target.Span);
        }

        list.Items[ToPosition(index, list.Items.Count, indexExpression.Span)] = value;
    }

    private void Append(AppendStmt statement, DudeEnvironment scope)
    {
        var value = Evaluate(statement.Value, scope);

        var current = scope.Get(statement.Target.Name, statement.Target.Span);
        if (current is not DudeList list)
        {
            throw TypeMismatch(
                Messages.NotAppendableDetail(statement.Target.Name, current.TypeDescription),
                statement.Target.Span);
        }

        list.Items.Add(value);
    }

    private ExecResult ExecuteIf(IfStmt statement, DudeEnvironment scope)
    {
        foreach (var branch in statement.Branches)
        {
            if (Evaluate(branch.Condition, scope).IsTruthy())
            {
                return ExecuteBlock(branch.Body, scope);
            }
        }

        return statement.Else is { } fallback ? ExecuteBlock(fallback, scope) : ExecResult.Normal;
    }

    private ExecResult ExecuteWhile(WhileStmt statement, DudeEnvironment scope)
    {
        while (Evaluate(statement.Condition, scope).IsTruthy())
        {
            var result = ExecuteBlock(statement.Body, scope);
            if (EndsLoop(ref result))
            {
                return result;
            }
        }

        return ExecResult.Normal;
    }

    private ExecResult ExecuteForEach(ForEachStmt statement, DudeEnvironment scope)
    {
        var source = Evaluate(statement.Source, scope);
        IEnumerable<DudeValue> elements = source switch
        {
            // A copy, so the body can change the list without affecting the loop.
            DudeList list => list.Items.ToArray(),
            DudeString text => text.Value.Select(CodeUnit),
            _ => throw TypeMismatch(Messages.NotIterableDetail(source.TypeDescription), statement.Source.Span),
        };

        foreach (var element in elements)
        {
            // The variable shares the body's scope, which is new each time around, so a closure keeps the
            // value of its own iteration.
            var iteration = new DudeEnvironment(scope);
            iteration.Declare(statement.Variable.Name, element, isConstant: false, statement.Variable.Span);

            var result = ExecuteAll(statement.Body, iteration);
            if (EndsLoop(ref result))
            {
                return result;
            }
        }

        return ExecResult.Normal;
    }

    // Catches only Dudelang's own errors. Anything else is a host bug and goes straight through.
    private ExecResult ExecuteTry(TryStmt statement, DudeEnvironment scope)
    {
        string message;
        try
        {
            return ExecuteBlock(statement.Body, scope);
        }
        catch (DudeRuntimeException e)
        {
            message = e.Message;
        }

        // Outside the C# catch block, so the stack the failed body used is free again.
        // The variable shares the body's scope, like a for-each variable.
        var handler = new DudeEnvironment(scope);
        handler.Declare(statement.ErrorName.Name, new DudeString(message), isConstant: false, statement.ErrorName.Span);
        return ExecuteAll(statement.CatchBody, handler);
    }

    /// <summary>
    /// Consumes a break or continue from a loop body. True when the loop is over, and
    /// <paramref name="result"/> is then what the loop itself reports.
    /// </summary>
    private static bool EndsLoop(ref ExecResult result)
    {
        switch (result.Kind)
        {
            case ExecKind.Normal or ExecKind.Continue:
                return false;
            case ExecKind.Break:
                result = ExecResult.Normal;
                return true;
            default:
                return true;
        }
    }

    // ---- Expressions ----

    // Chains such as 1 PLUS 2 PLUS 3 nest to the left without limit, so the left side is followed with a
    // loop: go down to the first operand, then apply each operation from the inside out.
    private DudeValue Evaluate(Expr expression, DudeEnvironment scope)
    {
        EnsureStack(expression.Span);

        if (expression.LeftSide is null)
        {
            return EvaluateLeaf(expression, scope);
        }

        var pending = new Stack<Expr>();
        var current = expression;
        while (current.LeftSide is { } left)
        {
            pending.Push(current);
            current = left;
        }

        var value = EvaluateLeaf(current, scope);
        while (pending.TryPop(out var operation))
        {
            value = operation switch
            {
                BinaryExpr e => Apply(e, value, Evaluate(e.Right, scope)),
                LogicalExpr e => DudeBool.From(
                    value.IsTruthy() == (e.Operator == LogicalOperator.Or)
                        ? value.IsTruthy()
                        : Evaluate(e.Right, scope).IsTruthy()),
                IndexExpr e => ReadElement(e, value, Evaluate(e.Index, scope)),
                CallExpr e => Call(e, value, EvaluateAll(e.Arguments, scope)),
                _ => throw new InvalidOperationException($"Unhandled expression type {operation.GetType().Name}."),
            };
        }

        return value;
    }

    private DudeValue EvaluateLeaf(Expr expression, DudeEnvironment scope) => expression switch
    {
        NumberExpr e => new DudeNumber(e.Value),
        StringExpr e => new DudeString(e.Value),
        BoolExpr e => DudeBool.From(e.Value),
        NullExpr => DudeNull.Instance,
        NameExpr e => scope.Get(e.Name, e.Span),
        ListExpr e => new DudeList(EvaluateAll(e.Items, scope)),
        ReadLineExpr => _options.Input.ReadLine() is { } line ? new DudeString(line) : DudeNull.Instance,
        UnaryExpr { Operator: UnaryOperator.Not } e => DudeBool.From(!Evaluate(e.Operand, scope).IsTruthy()),
        UnaryExpr { Operator: UnaryOperator.Negate } e => Negate(e, Evaluate(e.Operand, scope)),
        _ => throw new InvalidOperationException($"Unhandled expression type {expression.GetType().Name}."),
    };

    private DudeValue[] EvaluateAll(IReadOnlyList<Expr> expressions, DudeEnvironment scope)
    {
        var values = new DudeValue[expressions.Count];
        for (var i = 0; i < values.Length; i++)
        {
            values[i] = Evaluate(expressions[i], scope);
        }

        return values;
    }

    private DudeValue Call(CallExpr call, DudeValue callee, DudeValue[] arguments)
    {
        var (name, parameterCount) = callee switch
        {
            DudeFunction f => (f.Name, f.Declaration.Parameters.Count),
            DudeBuiltIn b => (b.Name, b.ParameterCount),
            _ => throw new DudeRuntimeException(
                call.Callee is NameExpr variable
                    ? Messages.NotCallable(variable.Name)
                    : Messages.NotCallableValue(callee.TypeDescription),
                call.Span),
        };

        if (arguments.Length != parameterCount)
        {
            throw new DudeRuntimeException(Messages.WrongArgumentCount(name, parameterCount, arguments.Length), call.Span);
        }

        if (_callDepth >= _options.MaxCallDepth)
        {
            throw new DudeRuntimeException(Messages.StackOverflowGuard(_options.MaxCallDepth), call.Span);
        }

        _callDepth++;
        try
        {
            return callee is DudeFunction function
                ? RunFunction(function, arguments)
                : ((DudeBuiltIn)callee).Body(arguments, call);
        }
        finally
        {
            _callDepth--;
        }
    }

    private DudeValue RunFunction(DudeFunction function, DudeValue[] arguments)
    {
        // The parameters share the body's scope, like a for-each variable.
        var scope = new DudeEnvironment(function.Closure);
        for (var i = 0; i < arguments.Length; i++)
        {
            var parameter = function.Declaration.Parameters[i];
            scope.Declare(parameter.Name, arguments[i], isConstant: false, parameter.Span);
        }

        // The parser keeps break and continue inside loops, so only a return can stop the body early.
        return ExecuteAll(function.Declaration.Body, scope).Value ?? DudeNull.Instance;
    }

    private static DudeNumber Negate(UnaryExpr expression, DudeValue operand) => operand is DudeNumber number
        ? new DudeNumber(-number.Value)
        : throw TypeMismatch(Messages.NegateDetail(operand.TypeDescription), expression.Span);

    private static DudeValue ReadElement(IndexExpr expression, DudeValue target, DudeValue index) => target switch
    {
        DudeList list => list.Items[ToPosition(index, list.Items.Count, expression.Index.Span)],
        DudeString text => CodeUnit(text.Value[ToPosition(index, text.Value.Length, expression.Index.Span)]),
        _ => throw TypeMismatch(Messages.NotIndexableDetail(target.TypeDescription), expression.Target.Span),
    };

    private static int ToPosition(DudeValue index, int length, SourceSpan span)
    {
        if (index is not DudeNumber { Value: var position })
        {
            throw TypeMismatch(Messages.IndexNotWholeDetail(index.TypeDescription), span);
        }

        // False for NaN and the infinities too.
        if (!double.IsInteger(position))
        {
            throw TypeMismatch(Messages.IndexNotWholeDetail(DudeNumber.Format(position)), span);
        }

        return position >= 0 && position < length
            ? (int)position
            : throw new DudeRuntimeException(Messages.IndexOutOfBounds(DudeNumber.Format(position)), span);
    }

    private static DudeValue Apply(BinaryExpr expression, DudeValue left, DudeValue right)
    {
        switch (expression.Operator)
        {
            case BinaryOperator.Equal:
                return DudeBool.From(AreEqual(left, right, expression.Span));
            case BinaryOperator.NotEqual:
                return DudeBool.From(!AreEqual(left, right, expression.Span));
            case BinaryOperator.Greater or BinaryOperator.Less or BinaryOperator.GreaterOrEqual or BinaryOperator.LessOrEqual:
                return DudeBool.From(Compare(expression, left, right));
            case BinaryOperator.Add when left is DudeString || right is DudeString:
                return Join(Display(left, expression.Span), Display(right, expression.Span), expression.Span);
            default:
                return new DudeNumber(Calculate(expression, left, right));
        }
    }

    private static bool Compare(BinaryExpr expression, DudeValue left, DudeValue right) => (left, right) switch
    {
        // Not CompareTo, which would order NaN; here every comparison with NaN is false.
        (DudeNumber { Value: var a }, DudeNumber { Value: var b }) => expression.Operator switch
        {
            BinaryOperator.Greater => a > b,
            BinaryOperator.Less => a < b,
            BinaryOperator.GreaterOrEqual => a >= b,
            _ => a <= b,
        },
        (DudeString a, DudeString b) => expression.Operator switch
        {
            BinaryOperator.Greater => string.CompareOrdinal(a.Value, b.Value) > 0,
            BinaryOperator.Less => string.CompareOrdinal(a.Value, b.Value) < 0,
            BinaryOperator.GreaterOrEqual => string.CompareOrdinal(a.Value, b.Value) >= 0,
            _ => string.CompareOrdinal(a.Value, b.Value) <= 0,
        },
        _ => throw TypeMismatch(
            Messages.CompareDetail(Spelling(expression.Operator), left.TypeDescription, right.TypeDescription),
            expression.Span),
    };

    private static double Calculate(BinaryExpr expression, DudeValue left, DudeValue right)
    {
        if (left is not DudeNumber { Value: var a } || right is not DudeNumber { Value: var b })
        {
            var detail = expression.Operator == BinaryOperator.Add
                ? Messages.AddDetail(left.TypeDescription, right.TypeDescription)
                : Messages.ArithmeticDetail(Spelling(expression.Operator), left.TypeDescription, right.TypeDescription);
            throw TypeMismatch(detail, expression.Span);
        }

        if (b == 0 && expression.Operator is BinaryOperator.Divide or BinaryOperator.Modulo)
        {
            throw new DudeRuntimeException(Messages.DivisionByZero, expression.Span);
        }

        return expression.Operator switch
        {
            BinaryOperator.Add => a + b,
            BinaryOperator.Subtract => a - b,
            BinaryOperator.Multiply => a * b,
            BinaryOperator.Divide => a / b,
            BinaryOperator.Modulo => a % b,
            _ => throw new InvalidOperationException($"Unhandled operator {expression.Operator}."),
        };
    }

    // ---- Helpers ----

    private static DudeString CodeUnit(char c) => new(c.ToString());

    // Checked before joining, so a string that keeps doubling fails here instead of overflowing the host.
    private static DudeString Join(string left, string right, SourceSpan span) =>
        (long)left.Length + right.Length <= DudeLimits.MaxStringLength
            ? new DudeString(left + right)
            : throw new DudeRuntimeException(Messages.StringLengthGuard(DudeLimits.MaxStringLength), span);

    // Display and equality don't know where they were used, so their depth and length errors get a location here.
    internal static string Display(DudeValue value, SourceSpan span)
    {
        try
        {
            return value.ToDisplayString();
        }
        catch (DudeRuntimeException e) when (e.Span is null)
        {
            throw new DudeRuntimeException(e.Message, span);
        }
    }

    private static bool AreEqual(DudeValue left, DudeValue right, SourceSpan span)
    {
        try
        {
            return DudeValue.ValueEquals(left, right);
        }
        catch (DudeRuntimeException e) when (e.Span is null)
        {
            throw new DudeRuntimeException(e.Message, span);
        }
    }

    internal static DudeRuntimeException TypeMismatch(string detail, SourceSpan span) =>
        new(Messages.TypeMismatch(detail), span);

    // The host backstop (plan §3 Limits): if the real stack runs low before any limit is reached, the program
    // gets an error it can catch instead of a stack overflow, which would end the process.
    private static void EnsureStack(SourceSpan span)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new DudeRuntimeException(Messages.NestingDepthGuard(DudeLimits.MaxValueDepth), span);
        }
    }

    // The tree doesn't record whether the phrase or the symbol was typed, so errors always use the phrase.
    private static string Spelling(BinaryOperator op) => PhraseTable.SpellingOf(op switch
    {
        BinaryOperator.Greater => TokenType.Greater,
        BinaryOperator.Less => TokenType.Less,
        BinaryOperator.GreaterOrEqual => TokenType.GreaterOrEqual,
        BinaryOperator.LessOrEqual => TokenType.LessOrEqual,
        BinaryOperator.Subtract => TokenType.Minus,
        BinaryOperator.Multiply => TokenType.Times,
        BinaryOperator.Divide => TokenType.Divide,
        BinaryOperator.Modulo => TokenType.Modulo,
        _ => throw new InvalidOperationException($"Unhandled operator {op}."),
    });
}
