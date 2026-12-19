using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Runtime;

/// <summary>One scope: its own names, and the scope around it.</summary>
internal sealed class DudeEnvironment
{
    private readonly DudeEnvironment? _parent;

    // Created on the first declaration, because most blocks declare nothing.
    private Dictionary<string, Binding>? _bindings;

    /// <param name="parent">The enclosing scope, or null for the root.</param>
    public DudeEnvironment(DudeEnvironment? parent)
    {
        _parent = parent;
    }

    /// <summary>Adds a name to this scope, hiding any outer one. Fails if this scope already has it.</summary>
    public void Declare(string name, DudeValue value, bool isConstant, SourceSpan span)
    {
        _bindings ??= new Dictionary<string, Binding>(StringComparer.Ordinal);
        if (!_bindings.TryAdd(name, new Binding(value, isConstant)))
        {
            throw new DudeRuntimeException(Messages.Redeclaration(name), span);
        }
    }

    /// <summary>The value of the nearest binding. Fails if there is none.</summary>
    public DudeValue Get(string name, SourceSpan span) => Find(name, span).Value;

    /// <summary>Changes the nearest binding. Fails if there is none, or if it is a constant.</summary>
    public void Assign(string name, DudeValue value, SourceSpan span)
    {
        var binding = Find(name, span);
        if (binding.IsConstant)
        {
            throw new DudeRuntimeException(Messages.ConstantReassignment(name), span);
        }

        binding.Value = value;
    }

    private Binding Find(string name, SourceSpan span)
    {
        for (var scope = this; scope is not null; scope = scope._parent)
        {
            if (scope._bindings is not null && scope._bindings.TryGetValue(name, out var binding))
            {
                return binding;
            }
        }

        throw new DudeRuntimeException(Messages.UndefinedVariable(name), span);
    }

    private sealed class Binding(DudeValue value, bool isConstant)
    {
        public DudeValue Value { get; set; } = value;

        public bool IsConstant { get; } = isConstant;
    }
}
